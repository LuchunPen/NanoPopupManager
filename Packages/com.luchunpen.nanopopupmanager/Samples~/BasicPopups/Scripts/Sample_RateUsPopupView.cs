using UnityEngine;
using UnityEngine.UI;

namespace Nano3.UI.PopupSample
{
    /// <summary>
    /// Example popup showing the intended shape of a concrete <see cref="PopupView"/>:
    /// subscribe buttons in OnPresent, unsubscribe in OnDismiss, call Close() to dismiss.
    /// </summary>
    public class Sample_RateUsPopupView : PopupView
    {
        [SerializeField] private Button _rateButton;
        [SerializeField] private Button _laterButton;

        protected override void OnPresent()
        {
            _rateButton.onClick.AddListener(OnRate);
            _laterButton.onClick.AddListener(Close);
        }

        protected override void OnDismiss()
        {
            _rateButton.onClick.RemoveListener(OnRate);
            _laterButton.onClick.RemoveListener(Close);
        }

        private void OnRate()
        {
            // Application.OpenURL("<store link>");
            Close();
        }
    }
}

