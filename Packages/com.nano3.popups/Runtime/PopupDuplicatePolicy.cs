namespace Nano3.UI
{
    /// <summary>
    /// How the service treats a <see cref="PopupService.Show(PopupRequest)"/> for a
    /// popup that is already in the system. Set per popup in the <see cref="PopupCatalog"/>.
    /// </summary>
    public enum PopupDuplicatePolicy
    {
        /// <summary>Every call enqueues a new instance (e.g. rewards with different payloads).</summary>
        Allow = 0,

        /// <summary>
        /// The call is ignored while an instance of this popup is already queued or currently
        /// showing (e.g. no-internet, loader). Its callbacks do not fire in that case.
        /// </summary>
        Unique = 1,
    }
}
