namespace TypedWinAPI.User32;

/// <summary>
/// Specifies the system metric or configuration setting to retrieve (WinAPI: SM_*).
/// </summary>
public enum SystemMetricIndex : int
{
    CxScreen = 0, CyScreen = 1, CxVScroll = 2, CyHScroll = 3, CyCaption = 4, CxBorder = 5, CyBorder = 6,
    CxDlgFrame = 7, CyDlgFrame = 8, CyVThumb = 9, CxHThumb = 10, CxIcon = 11, CyIcon = 12, CxCursor = 13, CyCursor = 14,
    CyMenu = 15, CxFullScreen = 16, CyFullScreen = 17, CyKanjiWindow = 18, MousePresent = 19, CyVScroll = 20, CxHScroll = 21,
    Debug = 22, SwapButton = 23, CxMin = 28, CyMin = 29, CxSize = 30, CySize = 31, CxSizeFrame = 32, CySizeFrame = 33,
    CxMinTrack = 34, CyMinTrack = 35, CxDoubleClk = 36, CyDoubleClk = 37, CxIconSpacing = 38, CyIconSpacing = 39,
    MenuDropAlignment = 40, PenWindows = 41, DbcsEnabled = 42, CMouseButtons = 43, Secure = 44, CxEdge = 45, CyEdge = 46,
    CxMinSpacing = 47, CyMinSpacing = 48, CxSmIcon = 49, CySmIcon = 50, CySmCaption = 51,
    Arrange = 56, CxMinimized = 57, CyMinimized = 58, CxMaxTrack = 59, CyMaxTrack = 60, CxMaximized = 61, CyMaximized = 62,
    Network = 63, CleanBoot = 67, CxDrag = 68, CyDrag = 69, ShowSounds = 70, CxMenuCheck = 71, CyMenuCheck = 72,
    SlowMachine = 73, MidEastEnabled = 74, MouseWheelPresent = 75,
    XVirtualScreen = 76, YVirtualScreen = 77, CxVirtualScreen = 78, CyVirtualScreen = 79, CMonitors = 80,
    SameDisplayFormat = 81, ImmEnabled = 82, CxFocusBorder = 83, CyFocusBorder = 84,
    TabletPc = 86, MediaCenter = 87, Starter = 88, ServerR2 = 89, MouseHorizontalWheelPresent = 91,
    CxPaddedBorder = 92, Digitizer = 94, MaximumTouches = 95,
    RemoteSession = 0x1000, ShuttingDown = 0x2000, RemoteControl = 0x2001, ConvertibleSlateMode = 0x2003, SystemDocked = 0x2004
}

/// <summary>
/// Style flags for MessageBoxW / MessageBoxIndirectW (WinAPI: MB_*).
/// </summary>
[Flags]
public enum MessageBoxStyles : uint
{
    // Buttons
    Ok = 0x00000000,
    OkCancel = 0x00000001,
    AbortRetryIgnore = 0x00000002,
    YesNoCancel = 0x00000003,
    YesNo = 0x00000004,
    RetryCancel = 0x00000005,
    CancelTryContinue = 0x00000006,

    // Icons
    IconHand = 0x00000010,
    IconQuestion = 0x00000020,
    IconExclamation = 0x00000030,
    IconAsterisk = 0x00000040,
    IconError = IconHand,
    IconStop = IconHand,
    IconWarning = IconExclamation,
    IconInformation = IconAsterisk,

    // Default Button
    DefButton1 = 0x00000000,
    DefButton2 = 0x00000100,
    DefButton3 = 0x00000200,
    DefButton4 = 0x00000300,

    // Modality
    AppModal = 0x00000000,
    SystemModal = 0x00001000,
    TaskModal = 0x00002000,

    // Options
    Help = 0x00004000,
    NoFocus = 0x00008000,
    SetForeground = 0x00010000,
    DefaultDesktopOnly = 0x00020000,
    TopMost = 0x00040000,
    Right = 0x00080000,
    RtlReading = 0x00100000,
    ServiceNotification = 0x00200000
}

/// <summary>
/// Return values of MessageBoxW / MessageBoxIndirectW (WinAPI: ID*).
/// </summary>
public enum MessageBoxResult : int
{
    Ok = 1,
    Cancel = 2,
    Abort = 3,
    Retry = 4,
    Ignore = 5,
    Yes = 6,
    No = 7,
    Close = 8,
    Help = 9,
    TryAgain = 10,
    Continue = 11,
    Timeout = 32000
}

/// <summary>
/// Standard system cursor resource IDs (WinAPI: IDC_*).
/// </summary>
public enum SystemCursor : int
{
    Arrow = 32512,
    IBeam = 32513,
    Wait = 32514,
    Cross = 32515,
    UpArrow = 32516,
    Size = 32640,
    Icon = 32641,
    SizeNwse = 32642,
    SizeNesw = 32643,
    SizeWe = 32644,
    SizeNs = 32645,
    SizeAll = 32646,
    No = 32648,
    Hand = 32649,
    AppStarting = 32650,
    Help = 32651,
    Pin = 32671,
    Person = 32672
}

/// <summary>
/// Predefined DPI awareness context pseudo-handles (WinAPI: DPI_AWARENESS_CONTEXT_*).
/// </summary>
public enum DpiAwarenessContext : long
{
    Unaware = -1,
    SystemAware = -2,
    PerMonitorAware = -3,
    PerMonitorAwareV2 = -4,
    UnawareGdiScaled = -5
}