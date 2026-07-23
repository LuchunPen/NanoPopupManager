using System;

namespace Nano3.UI
{
    /// <summary>No-op <see cref="PopupAnimator"/> — shows/hides instantly. Same effect as assigning no animator.</summary>
    public class InstantPopupAnimator : PopupAnimator
    {
        public override void PlayShow(Action onComplete) => onComplete?.Invoke();
        public override void PlayHide(Action onComplete) => onComplete?.Invoke();
    }
}
