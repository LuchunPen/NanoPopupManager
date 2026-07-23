namespace Nano3.UI
{
    /// <summary>Higher value is shown first; equal priority keeps FIFO. Any int in between is valid too.</summary>
    public enum PopupPriority
    {
        Low = 0,
        Normal = 100,
        High = 200,
        Critical = 300,
    }
}
