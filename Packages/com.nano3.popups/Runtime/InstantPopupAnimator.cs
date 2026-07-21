using System;

namespace Nano3.UI
{
    /// <summary>
    /// No-op <see cref="PopupAnimator"/>: shows and hides instantly, invoking the
    /// completion callback on the same frame. Attach it to a popup and assign it as the
    /// popup's animator when you want an explicit "no animation" placeholder that a real
    /// animation module can later replace. (A popup with no animator assigned behaves the
    /// same way — this component just makes the choice visible.)
    /// </summary>
    public class InstantPopupAnimator : PopupAnimator
    {
        public override void PlayShow(Action onComplete) => onComplete?.Invoke();
        public override void PlayHide(Action onComplete) => onComplete?.Invoke();
    }
}
