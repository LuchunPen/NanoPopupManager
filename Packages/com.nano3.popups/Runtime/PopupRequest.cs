using System;

namespace Nano3.UI
{
    /// <summary>
    /// One request to show a popup — the unit stored in the service's queue.
    /// Bundles everything the dispatcher needs: what to show, how important it is,
    /// the data for this particular showing, and the analytics/result callbacks.
    /// Fields are init-only: a request is immutable once created, so a queued request
    /// can't be mutated out from under the queue's ordering.
    /// </summary>
    public class PopupRequest
    {
        /// <summary>Which popup to open. Must exist in the <see cref="PopupCatalog"/>.</summary>
        public PopupId Id { get; init; }

        /// <summary>
        /// Importance used for sorted insertion into the queue. Usually taken from
        /// the catalog's default, optionally overridden per call.
        /// </summary>
        public int Priority { get; init; }

        /// <summary>Data for this showing (title, reward amount, text, …). Optional.</summary>
        public object Payload { get; init; }

        /// <summary>Fired after the show animation has completed (popup is on screen). Useful for analytics.</summary>
        public Action OnShowed { get; init; }

        /// <summary>Fired after the popup has been closed and its hide animation finished.</summary>
        public Action OnClosed { get; init; }

        /// <summary>
        /// Set by the queue on enqueue. Breaks ties between equal priorities so the
        /// queue stays FIFO and deterministic. Not meant to be set by callers.
        /// </summary>
        internal long Sequence;
    }
}
