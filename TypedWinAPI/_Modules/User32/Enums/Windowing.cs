namespace TypedWinAPI.User32;

/// <summary>
/// Specifies the window class styles.
/// </summary>
[Flags]
public enum ClassStyles : uint
{
    None = 0x0000,
    VRedraw = 0x0001,
    HRedraw = 0x0002,
    DoubleClicks = 0x0008,
    OwnDC = 0x0020,
    ClassDC = 0x0040,
    ParentDC = 0x0080,
    NoClose = 0x0200,
    SaveBits = 0x0800,
    ByteAlignClient = 0x1000, // CS_BYTEALIGNCLIENT
    ByteAlignWindow = 0x2000, // CS_BYTEALIGNWINDOW
    GlobalClass = 0x4000,
    Ime = 0x00010000,         // CS_IME
    DropShadow = 0x00020000,  // CS_DROPSHADOW

    Standard = VRedraw | HRedraw
}

[Flags]
public enum UpdateLayeredWindowFlags : uint
{
    ColorKey = 0x00000001, // ULW_COLORKEY
    Alpha = 0x00000002, // ULW_ALPHA
    Opaque = 0x00000004, // ULW_OPAQUE
    ExAlpha = 0x00000008  // ULW_EXALPHA
}

[Flags]
public enum LayeredWindowFlags : uint
{
    /// <summary> Use crKey as the transparency color. </summary>
    ColorKey = 0x00000001,
    /// <summary> Use bAlpha to determine the opacity of the layered window. </summary>
    Alpha = 0x00000002
}

public enum GetWindowCommand : uint
{
    First = 0,
    Last = 1,
    Next = 2,
    Prev = 3,
    Owner = 4,
    Child = 5,
    EnabledPopup = 6
}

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

/// <summary>
/// Specifies how the window is to be shown.
/// </summary>
public enum ShowWindowCommand : int
{
    /// <summary> Hides the window and activates another window. </summary>
    Hide = 0,
    /// <summary> Activates and displays a window. If the window is minimized or maximized, the system restores it to its original size and position. </summary>
    Normal = 1,
    /// <summary> Activates the window and displays it as a minimized window. </summary>
    ShowMinimized = 2,
    /// <summary> Activates the window and displays it as a maximized window. </summary>
    Maximize = 3,
    /// <summary> Displays a window in its most recent size and position. This value is similar to <see cref="Normal"/>, except that the window is not activated. </summary>
    ShowNoActivate = 4,
    /// <summary> Activates the window and displays it in its current size and position. </summary>
    Show = 5,
    /// <summary> Minimizes the specified window and activates the next top-level window in the Z order. </summary>
    Minimize = 6,
    /// <summary> Displays the window as a minimized window. This value is similar to <see cref="ShowMinimized"/>, except the window is not activated. </summary>
    ShowMinNoActive = 7,
    /// <summary> Displays the window in its current size and position. This value is similar to <see cref="Show"/>, except the window is not activated. </summary>
    ShowNA = 8,
    /// <summary> Activates and displays the window. If the window is minimized or maximized, the system restores it to its original size and position. </summary>
    Restore = 9,
    /// <summary> Sets the show state based on the SW_ value specified in the STARTUPINFO structure passed to the CreateProcess function. </summary>
    ShowDefault = 10,
    /// <summary> Minimizes a window, even if the thread that owns the window is not responding. </summary>
    ForceMinimize = 11
}

/// <summary>
/// Specifies the window sizing and positioning flags.
/// </summary>
[Flags]
public enum SetWindowPosFlags : uint
{
    /// <summary> Retains the current size (ignores the cx and cy parameters). </summary>
    NoSize = 0x0001,
    /// <summary> Retains the current position (ignores X and Y parameters). </summary>
    NoMove = 0x0002,
    /// <summary> Retains the current Z order (ignores the hWndInsertAfter parameter). </summary>
    NoZOrder = 0x0004,
    /// <summary> Does not redraw changes. </summary>
    NoRedraw = 0x0008,
    /// <summary> Does not activate the window. </summary>
    NoActivate = 0x0010,
    /// <summary> Applies new frame styles set using the SetWindowLong function. Sends WM_NCCALCSIZE. </summary>
    FrameChanged = 0x0020,
    /// <summary> Displays the window. </summary>
    ShowWindow = 0x0040,
    /// <summary> Hides the window. </summary>
    HideWindow = 0x0080,
    /// <summary> Discards the entire contents of the client area. </summary>
    NoCopyBits = 0x0100,
    /// <summary> Does not change the owner window's position in the Z order. </summary>
    NoOwnerZOrder = 0x0200,
    /// <summary> Prevents the window from receiving the WM_WINDOWPOSCHANGING message. </summary>
    NoSendChanging = 0x0400,
    /// <summary> Same as the <see cref="NoRedraw"/> flag. </summary>
    DeferErase = 0x2000,
    /// <summary> If the calling thread does not own the window, the system posts the request to the thread that owns the window. </summary>
    AsyncWindowPos = 0x4000
}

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

/// <summary>
/// Specifies the extended window styles.
/// </summary>
[Flags]
public enum WindowExStyles : uint
{
    None = 0x00000000,
    DlgModalFrame = 0x00000001,
    NoParentNotify = 0x00000004,
    TopMost = 0x00000008,
    AcceptFiles = 0x00000010,
    Transparent = 0x00000020,
    MdiChild = 0x00000040,
    ToolWindow = 0x00000080,
    WindowEdge = 0x00000100,
    ClientEdge = 0x00000200,
    ContextHelp = 0x00000400,
    Right = 0x00001000,
    Left = 0x00000000,
    RtlReading = 0x00002000,
    LtrReading = 0x00000000,
    LeftScrollbar = 0x00004000,
    RightScrollbar = 0x00000000,
    ControlParent = 0x00010000,
    StaticEdge = 0x00020000,
    AppWindow = 0x00040000,
    Layered = 0x00080000,
    NoInheritLayout = 0x00100000,
    NoRedirectionBitmap = 0x00200000, // WS_EX_NOREDIRECTIONBITMAP
    LayoutRtl = 0x00400000,
    Composited = 0x02000000,
    NoActivate = 0x08000000,

    OverlappedWindow = WindowEdge | ClientEdge,
    PaletteWindow = WindowEdge | ToolWindow | TopMost
}

/// <summary>
/// Specifies the standard styles of a window.
/// </summary>
[Flags]
public enum WindowStyles : uint
{
    /// <summary> The window is an overlapped window. An overlapped window has a title bar and a border. </summary>
    Overlapped = 0x00000000,
    /// <summary> The window is a pop-up window. This style cannot be used with the Child style. </summary>
    Popup = 0x80000000,
    /// <summary> The window is a child window. </summary>
    Child = 0x40000000,
    /// <summary> The window is initially minimized. </summary>
    Minimize = 0x20000000,
    /// <summary> The window is initially visible. </summary>
    Visible = 0x10000000,
    /// <summary> The window is initially disabled. </summary>
    Disabled = 0x08000000,
    /// <summary> Clips child windows relative to each other. </summary>
    ClipSiblings = 0x04000000,
    /// <summary> Clips child windows when drawing occurs within the parent window. </summary>
    ClipChildren = 0x02000000,
    /// <summary> The window is initially maximized. </summary>
    Maximize = 0x01000000,
    /// <summary> The window has a thin-line border. </summary>
    Border = 0x00800000,
    /// <summary> The window has a border of a style typically used with dialog boxes. </summary>
    DlgFrame = 0x00400000,
    /// <summary> The window has a vertical scroll bar. </summary>
    VScroll = 0x00200000,
    /// <summary> The window has a horizontal scroll bar. </summary>
    HScroll = 0x00100000,
    /// <summary> The window has a window menu on its title bar. </summary>
    SysMenu = 0x00080000,
    /// <summary> The window has a sizing border (same as SizeBox). </summary>
    ThickFrame = 0x00040000,
    /// <summary> The window is the first control of a group of controls. </summary>
    Group = 0x00020000,
    /// <summary> The window can receive the keyboard focus when the user presses the TAB key. </summary>
    Tabstop = 0x00010000,

    /// <summary> The window has a minimize button. Must be used with SysMenu. </summary>
    MinimizeBox = 0x00020000,
    /// <summary> The window has a maximize button. Must be used with SysMenu. </summary>
    MaximizeBox = 0x00010000,

    /// <summary> Alias for Overlapped. </summary>
    Tiled = Overlapped,
    /// <summary> Alias for Minimize. </summary>
    Iconic = Minimize,
    /// <summary> Alias for ThickFrame. </summary>
    SizeBox = ThickFrame,

    /// <summary> The window has a title bar (includes the Border style). </summary>
    Caption = Border | DlgFrame,
    /// <summary> Standard overlapped window style. </summary>
    OverlappedWindow = Overlapped | Caption | SysMenu | ThickFrame | MinimizeBox | MaximizeBox,
    /// <summary> Alias for OverlappedWindow. </summary>
    TiledWindow = OverlappedWindow,
    /// <summary> Standard popup window style. </summary>
    PopupWindow = Popup | Border | SysMenu,
    /// <summary> Alias for Child. </summary>
    ChildWindow = Child
}