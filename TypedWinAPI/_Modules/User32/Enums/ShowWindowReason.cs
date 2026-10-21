namespace TypedWinAPI.User32;

/// <summary>
/// Specifies the reason why the WM_SHOWWINDOW message was sent.
/// </summary>
public enum ShowWindowReason : int
{
    DirectCall = 0,
    ParentClosing = 1,
    OtherZoom = 2, // SW_OTHERZOOM
    ParentOpening = 3,
    OtherUnzoom = 4 // SW_OTHERUNZOOM
}