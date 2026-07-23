using System;

namespace Nano3.UI
{
    /// <summary>One request to show a popup — the unit stored in the queue.</summary>
    public class PopupRequest
    {
        public PopupId Id;
        public int Priority; // taken from the catalog default unless overridden per call
        public object Payload;
        public Action OnShowed; // fires after the show animation completes
        public Action OnClosed; // fires after the popup is closed and its hide animation finishes

        // Set by the queue on enqueue; breaks ties between equal priorities to keep FIFO.
        internal long Sequence;
    }
}
