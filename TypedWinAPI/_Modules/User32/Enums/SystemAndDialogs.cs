namespace TypedWinAPI.User32;

/// <summary>
/// Specifies the system metric or configuration setting to retrieve.
/// </summary>
public enum SystemMetricIndex : uint
{
    CXSCREEN = 0, CYSCREEN = 1, CXVSCROLL = 2, CYHSCROLL = 3, CYCAPTION = 4, CXBORDER = 5, CYBORDER = 6, CXDLGFRAME = 7, CYDLGFRAME = 8, CYVTHUMB = 9, CXHTHUMB = 10, CXICON = 11, CYICON = 12, CXCURSOR = 13, CYCURSOR = 14, CYMENU = 15, CXFULLSCREEN = 16, CYFULLSCREEN = 17, CYKANJIWINDOW = 18, MOUSEPRESENT = 19, CYVSCROLL = 20, CXHSCROLL = 21, DEBUG = 22, SWAPBUTTON = 23,
    CXMIN = 28, CYMIN = 29, CXSIZE = 30, CYSIZE = 31, CXSIZEFRAME = 32, CYSIZEFRAME = 33, CXMINTRACK = 34, CYMINTRACK = 35, CXDOUBLECLK = 36, CYDOUBLECLK = 37, CXICONSPACING = 38, CYICONSPACING = 39, MENUDROPALIGNMENT = 40, PENWINDOWS = 41, DBCSENABLED = 42, CMMOUSEBUTTONS = 43, SECURE = 44, CXEDGE = 45, CYEDGE = 46, CXMINSPACING = 47, CYMINSPACING = 48, CXSMICON = 49, CYSMICON = 50, CYSMCAPTION = 51,
    CXMESSELBOX = 52, CYMESSELBOX = 53, MIDEASTENABLED = 74,
    NETWORK = 63, CLEANBOOT = 67, CXDRAG = 68, CYDRAG = 69, SHOWSOUNDS = 70, CXMENUCHECK = 71, CYMENUCHECK = 72, SLOWMACHINE = 73, MOUSEWHEELPRESENT = 75,
    XVIRTUALSCREEN = 76, YVIRTUALSCREEN = 77, CXVIRTUALSCREEN = 78, CYVIRTUALSCREEN = 79, CMONITORS = 80, SAMEDISPLAYFORMAT = 81, IMMENABLED = 82, CXFOCUSBORDER = 83, CYFOCUSBORDER = 84, TABLETPC = 86, MEDIACENTER = 87, STARTER = 88, SERVERR2 = 89, MOUSEHORIZONTALWHEELPRESENT = 91, CXPADDEDBORDER = 92, DIGITIZER = 94, MAXIMUMTOUCHES = 95
}

[Flags]
public enum MessageBoxStyle : uint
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
    Help = 0x00004000, // MB_HELP
    SetForeground = 0x00010000, // MB_SETFOREGROUND
    DefaultDesktopOnly = 0x00020000, // MB_DEFAULT_DESKTOP_ONLY
    TopMost = 0x00040000, // MB_TOPMOST
    Right = 0x00080000, // MB_RIGHT
    RtlReading = 0x00100000, // MB_RTLREADING
    ServiceNotification = 0x00200000 // MB_SERVICE_NOTIFICATION
}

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
    Timeout = 32000 // IDTIMEOUT
}

/// <summary>
/// Standard system cursor identifiers. 
/// To use, cast the integer value to (char*) and pass to <see cref="User32.LoadCursorW(Kernel32.InstanceHandle, char*)"/>.
/// </summary>
public enum DefaultCursors : int
{
    /// <summary> Standard arrow cursor. </summary>
    Arrow = 32512,
    /// <summary> I-beam cursor (text selection). </summary>
    IBeam = 32513,
    /// <summary> Wait cursor (hourglass). </summary>
    Wait = 32514,
    /// <summary> Crosshair cursor. </summary>
    Cross = 32515,
    /// <summary> Vertical arrow cursor. </summary>
    UpArrow = 32516,
    /// <summary> Double-pointed arrow pointing northwest and southeast (Obsolete). </summary>
    Size = 32640,
    /// <summary> Empty icon (Obsolete). </summary>
    Icon = 32641,
    /// <summary> Double-pointed arrow pointing northwest and southeast. </summary>
    SizeNWSE = 32642,
    /// <summary> Double-pointed arrow pointing northeast and southwest. </summary>
    SizeNESW = 32643,
    /// <summary> Double-pointed arrow pointing left and right. </summary>
    SizeWE = 32644,
    /// <summary> Double-pointed arrow pointing up and down. </summary>
    SizeNS = 32645,
    /// <summary> Four-pointed arrow pointing north, south, east, and west. </summary>
    SizeAll = 32646,
    /// <summary> Slashed circle cursor. </summary>
    No = 32648,
    /// <summary> Hand cursor. </summary>
    Hand = 32649,
    /// <summary> Standard arrow and small hourglass cursor. </summary>
    AppStarting = 32650,
    /// <summary> Arrow and question mark cursor. </summary>
    Help = 32651
}

public enum DPI_AWARENESS_CONTEXT : long
{
    Unaware = -1,
    SystemAware = -2,
    PerMonitorAware = -3,
    PerMonitorAwareV2 = -4,
    UnawareGdiScaled = -5
}