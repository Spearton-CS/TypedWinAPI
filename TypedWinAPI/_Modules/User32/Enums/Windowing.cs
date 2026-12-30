namespace TypedWinAPI.User32;

/// <summary>
/// Window class styles (WinAPI: CS_*).
/// </summary>
[Flags]
public enum ClassStyles : uint
{
    None = 0x0000,
    VRedraw = 0x0001,
    HRedraw = 0x0002,
    DoubleClicks = 0x0008,
    OwnDc = 0x0020,
    ClassDc = 0x0040,
    ParentDc = 0x0080,
    NoClose = 0x0200,
    SaveBits = 0x0800,
    ByteAlignClient = 0x1000,
    ByteAlignWindow = 0x2000,
    GlobalClass = 0x4000,
    Ime = 0x00010000,
    DropShadow = 0x00020000,

    Standard = VRedraw | HRedraw
}

/// <summary>
/// Flags for UpdateLayeredWindow (WinAPI: ULW_*).
/// </summary>
[Flags]
public enum UpdateLayeredWindowFlags : uint
{
    None = 0x00000000,
    ColorKey = 0x00000001,
    Alpha = 0x00000002,
    Opaque = 0x00000004,
    /// <summary> WinAPI: ULW_EX_NORESIZE </summary>
    ExNoResize = 0x00000008
}

/// <summary>
/// Flags for SetLayeredWindowAttributes (WinAPI: LWA_*).
/// </summary>
[Flags]
public enum LayeredWindowFlags : uint
{
    None = 0x00000000,
    ColorKey = 0x00000001,
    Alpha = 0x00000002
}

/// <summary>
/// Relationship flags for GetWindow (WinAPI: GW_*).
/// </summary>
public enum GetWindowCommand : uint
{
    First = 0,
    Last = 1,
    Next = 2,
    Previous = 3,
    Owner = 4,
    Child = 5,
    EnabledPopup = 6
}

/// <summary>
/// Reason why WM_SHOWWINDOW was sent (WinAPI: SW_*).
/// </summary>
public enum ShowWindowReason : int
{
    DirectCall = 0,
    ParentClosing = 1,
    OtherZoom = 2,
    ParentOpening = 3,
    OtherUnzoom = 4
}

/// <summary>
/// Controls how a window is to be shown (WinAPI: SW_*).
/// </summary>
public enum ShowWindowCommand : int
{
    Hide = 0,
    Normal = 1,
    ShowMinimized = 2,
    Maximize = 3,
    ShowNoActivate = 4,
    Show = 5,
    Minimize = 6,
    ShowMinimizedNoActivate = 7,
    ShowNa = 8,
    Restore = 9,
    ShowDefault = 10,
    ForceMinimize = 11
}

/// <summary>
/// Window sizing and positioning flags for SetWindowPos (WinAPI: SWP_*).
/// </summary>
[Flags]
public enum SetWindowPosFlags : uint
{
    None = 0x0000,
    NoSize = 0x0001,
    NoMove = 0x0002,
    NoZOrder = 0x0004,
    NoRedraw = 0x0008,
    NoActivate = 0x0010,
    FrameChanged = 0x0020,
    DrawFrame = 0x0020,
    ShowWindow = 0x0040,
    HideWindow = 0x0080,
    NoCopyBits = 0x0100,
    NoOwnerZOrder = 0x0200,
    NoReposition = 0x0200,
    NoSendChanging = 0x0400,
    DeferErase = 0x2000,
    AsyncWindowPos = 0x4000
}

/// <summary>
/// Offsets for GetWindowLongPtrW / SetWindowLongPtrW on x64/ARM64 (WinAPI: GWLP_* / GWL_* / DWLP_*).
/// </summary>
public enum WindowLongIndex : int
{
    WndProc = -4,
    Instance = -6,
    ParentWindow = -8,
    Id = -12,
    Style = -16,
    ExStyle = -20,
    UserData = -21,

    // Dialog-specific (64-bit offsets)
    MsgResult = 0,  // DWLP_MSGRESULT
    DlgProc = 8,    // DWLP_DLGPROC (sizeof(LRESULT) = 8)
    User = 16       // DWLP_USER (8 + sizeof(DLGPROC) = 16)
}

/// <summary>
/// Extended window styles (WinAPI: WS_EX_*).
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
    NoRedirectionBitmap = 0x00200000,
    LayoutRtl = 0x00400000,
    Composited = 0x02000000,
    NoActivate = 0x08000000,

    OverlappedWindow = WindowEdge | ClientEdge,
    PaletteWindow = WindowEdge | ToolWindow | TopMost
}

/// <summary>
/// Standard window styles (WinAPI: WS_*).
/// </summary>
[Flags]
public enum WindowStyles : uint
{
    Overlapped = 0x00000000,
    Popup = 0x80000000,
    Child = 0x40000000,
    Minimize = 0x20000000,
    Visible = 0x10000000,
    Disabled = 0x08000000,
    ClipSiblings = 0x04000000,
    ClipChildren = 0x02000000,
    Maximize = 0x01000000,
    Border = 0x00800000,
    DlgFrame = 0x00400000,
    VScroll = 0x00200000,
    HScroll = 0x00100000,
    SysMenu = 0x00080000,
    ThickFrame = 0x00040000,
    Group = 0x00020000,
    TabStop = 0x00010000,

    MinimizeBox = 0x00020000,
    MaximizeBox = 0x00010000,

    Tiled = Overlapped,
    Iconic = Minimize,
    SizeBox = ThickFrame,

    Caption = Border | DlgFrame,
    OverlappedWindow = Overlapped | Caption | SysMenu | ThickFrame | MinimizeBox | MaximizeBox,
    TiledWindow = OverlappedWindow,
    PopupWindow = Popup | Border | SysMenu,
    ChildWindow = Child
}