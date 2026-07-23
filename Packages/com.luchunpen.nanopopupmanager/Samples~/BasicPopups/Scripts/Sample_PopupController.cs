using System;
using Nano3.UI;
using UnityEngine;

namespace Nano3.UI.PopupSample
{
    public class Sample_PopupController : MonoBehaviour
    {
        [SerializeField] private PopupService _popupService;

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                _popupService.Show(PopupId.RateUs);
            }
            if (Input.GetKeyDown(KeyCode.W))
            {
                _popupService.Show(PopupId.LevelComplete);
            }
        }
    }
}
