using System;

namespace Nano3.UI
{
    /// <summary>
    /// One request to show a popup — the unit stored in the service's queue.
    /// Bundles everything the dispatcher needs: what to show, how important it is,
    /// the data for this particular showing, and the analytics/result callbacks.
    /// </summary>
    public class PopupRequest
    {
        /// <summary>Which popup to open. Must exist in the <see cref="PopupCatalog"/>.</summary>
        public PopupId Id;

        /// <summary>
        /// Importance used for sorted insertion into the queue. Usually taken from
        /// the catalog's default, optionally overridden per call.
        /// </summary>
        public int Priority;

        /// <summary>Data for this showing (title, reward amount, text, …). Optional.</summary>
        public object Payload;

        /// <summary>Fired after the show animation has completed (popup is on screen). Useful for analytics.</summary>
        public Action OnShowed;

        /// <summary>Fired after the popup has been closed and its hide animation finished.</summary>
        public Action OnClosed;

        /// <summary>
        /// Set by the service on enqueue. Breaks ties between equal priorities so the
        /// queue stays FIFO and deterministic. Not meant to be set by callers.
        /// </summary>
        internal long Sequence;
    }
}
