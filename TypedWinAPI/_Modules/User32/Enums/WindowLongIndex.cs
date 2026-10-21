namespace TypedWinAPI.User32;

/// <summary>
/// Specifies the zero-based offset to the value to be retrieved/set in a window's extra memory.
/// </summary>
public enum WindowLongIndex : int
{
    WndProc = -4,
    Instance = -6,
    HwndParent = -8,
    Id = -12,
    Style = -16,
    ExStyle = -20,
    UserData = -21,

    // Dialog specific
    MsgResult = 0, // DWLP_MSGRESULT
    DlgProc = 4,   // DWLP_DLGPROC
    User = 8       // DWLP_USER
}