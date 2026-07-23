using System.Collections.Generic;

namespace Nano3.UI
{
    /// <summary>
    /// The Unity-independent core of the popup system: a priority queue of
    /// <see cref="PopupRequest"/> with stable FIFO ordering among equal priorities.
    /// Kept free of MonoBehaviour/Instantiate so the ordering and de-dup logic can be
    /// covered by fast EditMode tests without a scene. <see cref="PopupService"/> owns
    /// one of these and wraps it with the Unity presentation layer.
    /// </summary>
    public class PopupQueue
    {
        private readonly List<PopupRequest> _items = new();
        private long _seq;

        /// <summary>Number of requests waiting in the queue.</summary>
        public int Count => _items.Count;

        /// <summary>
        /// A fresh snapshot of the queued requests, head-first (next to dequeue is index 0).
        /// A copy, so the caller can iterate it safely even if the queue is modified meanwhile.
        /// </summary>
        public IReadOnlyList<PopupRequest> Snapshot() => _items.ToArray();

        /// <summary>Inserts a request in priority order (higher first, equal priority keeps FIFO).</summary>
        public void Enqueue(PopupRequest request)
        {
            request.Sequence = _seq++;
            InsertSorted(request);
        }

        /// <summary>Removes and returns the head of the queue. Caller must check <see cref="Count"/> first.</summary>
        public PopupRequest Dequeue()
        {
            PopupRequest head = _items[0];
            _items.RemoveAt(0);
            return head;
        }

        /// <summary>True if a request with this id is currently waiting in the queue.</summary>
        public bool Contains(PopupId id)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == id) { return true; }
            }
            return false;
        }

        /// <summary>The first queued request with this id (head-first), or false if none is queued.</summary>
        public bool TryGet(PopupId id, out PopupRequest request)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == id)
                {
                    request = _items[i];
                    return true;
                }
            }
            request = null;
            return false;
        }

        /// <summary>Removes every queued request with this id. Returns how many were removed.</summary>
        public int Remove(PopupId id)
        {
            int removed = 0;
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                if (_items[i].Id == id)
                {
                    _items.RemoveAt(i);
                    removed++;
                }
            }
            return removed;
        }

        /// <summary>Drops every queued request. Does not reset the sequence counter.</summary>
        public void Clear()
        {
            _items.Clear();
        }

        private void InsertSorted(PopupRequest request)
        {
            // Higher priority sits closer to the head. Among equal priorities the one
            // with the smaller Sequence (enqueued earlier) stays ahead => stable FIFO.
            int i = 0;
            while (i < _items.Count &&
                   (_items[i].Priority > request.Priority ||
                    (_items[i].Priority == request.Priority && _items[i].Sequence < request.Sequence)))
            {
                i++;
            }
            _items.Insert(i, request);
        }
    }
}
