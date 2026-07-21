using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nano3.UI
{
    /// <summary>
    /// The Unity presentation layer over a <see cref="PopupQueue"/>: resolves prefabs,
    /// instantiates popups, drives their lifecycle and dispatches showing. Requests never
    /// open a popup synchronously — <see cref="Show(PopupRequest)"/> enqueues (sorted by
    /// priority) and a single dispatcher in <see cref="LateUpdate"/> opens the head of the
    /// queue. Invariant: strictly one active popup at a time — the rest wait in the queue.
    /// </summary>
    public class PopupService : MonoBehaviour
    {
        [Tooltip("The single source of truth for which popups exist and their prefabs.")]
        [SerializeField] private PopupCatalog _catalog;

        [Tooltip("Root canvas that hosts popups. Set its sortingOrder on the Canvas itself.")]
        [SerializeField] private Transform _root;

        private readonly PopupQueue _queue = new();
        private readonly Dictionary<PopupId, PopupCatalog.Entry> _lookup = new();

        private PopupView _current;
        private bool _lookupBuilt;

        // --- public state -----------------------------------------------

        /// <summary>The popup currently on screen, or null if none.</summary>
        public PopupView Current => _current;

        /// <summary>True while a popup is currently on screen.</summary>
        public bool IsShowing => _current != null;

        /// <summary>Number of popups waiting in the queue (does not include the one currently showing).</summary>
        public int QueuedCount => _queue.Count;

        /// <summary>Read-only view of the queued requests, head-first (the next to show is index 0).</summary>
        public IReadOnlyList<PopupRequest> QueuedRequests => _queue.Items;

        /// <summary>True if any popup is currently showing OR waiting in the queue.</summary>
        public bool IsAnyPopupActive => _current != null || _queue.Count > 0;

        private void Awake()
        {
            BuildLookup();
            if (_root == null)
            {
                Debug.LogWarning($"{nameof(PopupService)} on '{name}': no popup root (_root) assigned — " +
                                 "popups will be instantiated without a parent and may render in the wrong order.", this);
            }
        }

        private void OnDestroy()
        {
            // Tear down cleanly: drop the queue and destroy the active popup so a survivor
            // (e.g. a popup parented under a canvas that outlives this service) can't dangle.
            _queue.Clear();
            if (_current != null)
            {
                Destroy(_current.gameObject);
                _current = null;
            }
        }

        private void LateUpdate()
        {
            // Show in LateUpdate, after all Update() Show() calls of this frame have landed in
            // the sorted queue. Polling _current (rather than a dirty flag) makes the queue
            // self-heal: it advances next frame regardless of what happened in a callback.
            // TryShowNext is self-guarding, so an unconditional call costs nothing when idle.
            TryShowNext();
        }

        // --- public API -------------------------------------------------

        /// <summary>
        /// Enqueues a fully-formed request. Actual showing happens in the next LateUpdate.
        /// Throws if the id is not registered in the catalog (missing entry or unassigned prefab).
        /// </summary>
        public void Show(PopupRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            PopupCatalog.Entry entry = Resolve(request.Id);
            if (entry.DuplicatePolicy == PopupDuplicatePolicy.Unique && IsPendingOrShowing(request.Id))
            {
                return; // an instance is already queued or showing — drop this duplicate
            }

            _queue.Enqueue(request);
        }

        /// <summary>Convenience overload — builds the request from the catalog defaults.</summary>
        public void Show(PopupId id, object payload = null,
                         Action onShowed = null, Action onClosed = null, int? priority = null)
        {
            PopupCatalog.Entry entry = Resolve(id);
            Show(new PopupRequest
            {
                Id = id,
                Priority = priority ?? (int)entry.DefaultPriority,
                Payload = payload,
                OnShowed = onShowed,
                OnClosed = onClosed,
            });
        }

        /// <summary>
        /// Closes the popup currently on screen (as if its own close button was pressed):
        /// plays the hide transition, fires its OnClosed, then lets the queue advance.
        /// No-op if nothing is showing.
        /// </summary>
        public void CloseCurrent()
        {
            if (_current != null)
            {
                _current.Close();
            }
        }

        /// <summary>
        /// Drops every pending request from the queue without touching the popup currently
        /// on screen. Cleared requests are discarded silently — their callbacks do not fire.
        /// Use on scene changes / returning to menu so a stale tail of popups can't surface later.
        /// </summary>
        public void ClearQueue()
        {
            _queue.Clear();
        }

        // --- dispatch ---------------------------------------------------

        private void TryShowNext()
        {
            if (_current != null) { return; }  // strictly one active popup
            if (_queue.Count == 0) { return; }

            Open(_queue.Dequeue());
        }

        private void Open(PopupRequest request)
        {
            PopupCatalog.Entry entry = Resolve(request.Id);

            PopupView view = Instantiate(entry.Prefab, _root, false); // keep the prefab's local transform
            _current = view; // set BEFORE any synchronous callback (instant animator, self-close) can observe it
            view.Bind(request);
            view.CloseRequested += OnCloseRequested;
            view.Present(() => SafeInvoke(request.OnShowed));

            // Local handler captures this request so it can fire OnClosed for the right showing.
            void OnCloseRequested(PopupView v)
            {
                v.CloseRequested -= OnCloseRequested;
                v.Dismiss(() =>
                {
                    Destroy(v.gameObject);
                    if (_current == v) { _current = null; }
                    SafeInvoke(request.OnClosed); // next LateUpdate pulls the next popup
                });
            }
        }

        // --- helpers ----------------------------------------------------

        private bool IsPendingOrShowing(PopupId id)
        {
            return (_current != null && _current.Id == id) || _queue.Contains(id);
        }

        private void BuildLookup()
        {
            if (_lookupBuilt) { return; }
            _lookupBuilt = true;

            if (_catalog == null)
            {
                Debug.LogError($"{nameof(PopupService)} on '{name}': no PopupCatalog assigned — no popup can be shown.", this);
                return;
            }

            foreach (PopupCatalog.Entry entry in _catalog.Entries)
            {
                if (entry.Prefab == null)
                {
                    Debug.LogError($"{nameof(PopupCatalog)}: entry '{entry.Id}' has no prefab — skipped.", this);
                    continue;
                }
                if (!_lookup.TryAdd(entry.Id, entry))
                {
                    Debug.LogError($"{nameof(PopupCatalog)}: duplicate PopupId '{entry.Id}' — ignoring the extra entry.", this);
                }
            }
        }

        private PopupCatalog.Entry Resolve(PopupId id)
        {
            BuildLookup(); // idempotent — also covers Show() called before Awake()
            if (_lookup.TryGetValue(id, out PopupCatalog.Entry entry))
            {
                return entry;
            }
            throw new InvalidOperationException(
                $"Popup '{id}' is not registered in the catalog (missing entry, unassigned prefab, or no catalog assigned).");
        }

        // User callbacks must never break the dispatcher — log and swallow instead.
        private static void SafeInvoke(Action callback)
        {
            if (callback == null) { return; }
            try
            {
                callback();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
    }
}
