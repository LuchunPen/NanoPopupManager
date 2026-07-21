using System;
using UnityEngine;

namespace Nano3.UI
{
    /// <summary>
    /// Base component for the external animation module. A <see cref="PopupView"/>
    /// delegates its show/hide transitions to the <see cref="PopupAnimator"/> assigned
    /// to it in the inspector. If none is assigned, the popup shows/hides instantly.
    /// Implementations invoke <c>onComplete</c> when the transition finishes; how
    /// overlapping or interrupted transitions behave is up to the implementation.
    /// </summary>
    public abstract class PopupAnimator : MonoBehaviour
    {
        public abstract void PlayShow(Action onComplete);
        public abstract void PlayHide(Action onComplete);
    }
}
