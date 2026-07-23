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
    /// A small state machine guards the transitions so closing mid-show can't fire a
    /// stale <c>OnShowed</c> and Present/Dismiss can't run twice.
    /// Concrete popups override the OnXxx hooks; they never talk to the service directly.
    /// </summary>
    public abstract class PopupView : MonoBehaviour
    {
        private enum State { Idle, Presenting, Shown, Dismissing, Closed }

        /// <summary>Raised when the popup asks to be closed (e.g. a Close/OK button). The service listens.</summary>
        public event Action<PopupView> CloseRequested;

        [Tooltip("Optional animation module for THIS popup. Assign by hand so nested " +
                 "sub-popups keep their own animators. Leave empty for instant show/hide.")]
        [SerializeField] private PopupAnimator _animator;

        private State _state = State.Idle;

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
            if (_state != State.Idle) { return; } // guard against a second Present
            _state = State.Presenting;

            gameObject.SetActive(true);
            OnPresent();

            if (_animator != null)
            {
                _animator.PlayShow(OnShowComplete);
            }
            else
            {
                OnShowComplete(); // no animation module -> instant
            }

            void OnShowComplete()
            {
                // Swallow a late show-complete if the popup was already asked to close mid-animation,
                // so OnShowed never fires for a popup that is already dismissing.
                if (_state != State.Presenting) { return; }
                _state = State.Shown;
                onShown?.Invoke();
            }
        }

        /// <summary>Plays the hide transition; <paramref name="onHidden"/> fires after it completes.</summary>
        internal void Dismiss(Action onHidden)
        {
            if (_state == State.Dismissing || _state == State.Closed) { return; } // guard against a second Dismiss
            _state = State.Dismissing;

            OnDismiss();

            if (_animator != null)
            {
                _animator.PlayHide(OnHideComplete);
            }
            else
            {
                OnHideComplete();
            }

            void OnHideComplete()
            {
                _state = State.Closed;
                onHidden?.Invoke();
            }
        }

        // --- API for concrete popups ------------------------------------

        /// <summary>Wire your Close/OK/Cancel buttons to this. Requests the service to dismiss the popup.</summary>
        public void Close()
        {
            if (_state == State.Dismissing || _state == State.Closed) { return; } // already closing/closed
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
