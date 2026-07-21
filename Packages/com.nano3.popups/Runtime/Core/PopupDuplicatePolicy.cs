namespace Nano3.UI
{
    /// <summary>What Show() does when this popup is already queued or showing. Set per popup in the catalog.</summary>
    public enum PopupDuplicatePolicy
    {
        Allow = 0,
        Unique = 1, // the call is ignored (its callbacks won't fire) while an instance is queued or showing
    }
}
