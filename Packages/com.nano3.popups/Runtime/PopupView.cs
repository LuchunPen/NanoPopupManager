using System;
using UnityEngine;

namespace Nano3.UI
{
    /// <summary>
    /// Base class for every popup. Lives on the popup prefab and delegates its
    /// show/hide transitions to an optional <see cref="PopupAnimator"/> module.
    ///
    /// A popup is expected to have its own <see cref="Canvas"/> so it renders and
    /// rebuilds independently — but the Canvas may sit on this GameObject or on a
    /// child, so it is not enforced here.
    ///
    /// The <see cref="PopupService"/> drives the lifecycle:
    /// Bind → Present → (user interacts) → Close → Dismiss → destroy.
    /// Concrete popups override the OnXxx hooks; they never talk to the service directly.
    /// </summary>
    public abstract class PopupView : MonoBehaviour
    {
        /// <summary>Raised when the popup asks to be closed (e.g. a Close/OK button). The service listens.</summary>
        public event Action<PopupView> CloseRequested;

        [Tooltip("Optional animation module for THIS popup. Assign by hand so nested " +
                 "sub-popups keep their own animators. Leave empty for instant show/hide.")]
        [SerializeField] private PopupAnimator _animator;

        private bool _closing;

        public PopupId Id { get; private set; }
        public object Payload { get; private set; }

        // --- lifecycle, called by the service ---------------------------

        /// <summary>Injects the request context right after instantiation, before presenting.</summary>
        internal void Bind(PopupRequest request)
        {
            transform.localScale = Vector3.one; // neutral baseline; a scale-in animator overrides it in PlayShow

            Id = request.Id;
            Payload = request.Payload;
            OnBind(request.Payload);
        }

        /// <summary>Activates and plays the show transition; <paramref name="onShown"/> fires after it completes.</summary>
        internal void Present(Action onShown)
        {
            gameObject.SetActive(true);
            OnPresent();
            if (_animator != null)
            {
                _animator.PlayShow(onShown);
            }
            else
            {
                onShown?.Invoke(); // no animation module -> instant
            }
        }

        /// <summary>Plays the hide transition; <paramref name="onHidden"/> fires after it completes.</summary>
        internal void Dismiss(Action onHidden)
        {
            OnDismiss();
            if (_animator != null)
            {
                _animator.PlayHide(onHidden);
            }
            else
            {
                onHidden?.Invoke();
            }
        }

        // --- API for concrete popups ------------------------------------

        /// <summary>Wire your Close/OK/Cancel buttons to this. Requests the service to dismiss the popup.</summary>
        public void Close()
        {
            if (_closing) { return; } // guard against double-close during the hide transition
            _closing = true;
            CloseRequested?.Invoke(this);
        }

        // --- override points --------------------------------------------

        /// <summary>Populate the popup from <paramref name="payload"/>. Called once, before presenting.</summary>
        protected virtual void OnBind(object payload) { }

        /// <summary>Called just before the show transition — subscribe buttons, refresh visuals.</summary>
        protected virtual void OnPresent() { }

        /// <summary>Called just before the hide transition — unsubscribe buttons, stop timers.</summary>
        protected virtual void OnDismiss() { }
    }
}
