namespace Nano3.UI
{
    /// <summary>
    /// Named priority levels for readability. The queue stores priority as a plain
    /// int, so any custom value in between these is valid too — a higher number is
    /// dequeued first; equal priorities keep their arrival order (FIFO).
    /// </summary>
    public enum PopupPriority
    {
        Low = 0,        // promo, rate-us, soft nudges
        Normal = 100,   // level complete, rewards
        High = 200,     // confirmations, blocking dialogs
        Critical = 300, // no internet, session expired, errors
    }
}
