namespace Nano3.UI
{
    /// <summary>
    /// Stable identifier of a popup. Every popup the game can open must have an
    /// entry here and a matching row in the <see cref="PopupCatalog"/>.
    /// </summary>
    public enum PopupId
    {
        None = 0,

        // Add your popups below.
        RateUs = 1,
        LevelComplete = 2,
    }
}
