namespace TypedWinAPI.User32;

/// <summary>
/// Specifies standard virtual-key codes used by the Windows operating system for keyboard input.
/// </summary>
/// <remarks>
/// These constants represent the physical or logical keys on the keyboard and are passed via 
/// <c>WM_KEYDOWN</c>, <c>WM_KEYUP</c>, and related messages.
/// </remarks>
public enum VirtualKey : int
{
    LButton = 0x01, RButton = 0x02, Cancel = 0x03, MButton = 0x04, XButton1 = 0x05, XButton2 = 0x06,
    Back = 0x08, Tab = 0x09, Clear = 0x0C, Return = 0x0D,
    Shift = 0x10, Control = 0x11, Menu = 0x12, Pause = 0x13, Capital = 0x14, Kana = 0x15, Junja = 0x17, Final = 0x18, Hanja = 0x19, Kanji = 0x19,
    Escape = 0x1B, Convert = 0x1C, NonConvert = 0x1D, Accept = 0x1E, ModeChange = 0x1F,
    Space = 0x20, Prior = 0x21, Next = 0x22, End = 0x23, Home = 0x24, Left = 0x25, Up = 0x26, Right = 0x27, Down = 0x28, Select = 0x29, Print = 0x2A, Execute = 0x2B, Snapshot = 0x2C, Insert = 0x2D, Delete = 0x2E, Help = 0x2F,
    D0 = 0x30, D1 = 0x31, D2 = 0x32, D3 = 0x33, D4 = 0x34, D5 = 0x35, D6 = 0x36, D7 = 0x37, D8 = 0x38, D9 = 0x39,
    A = 0x41, B = 0x42, C = 0x43, D = 0x44, E = 0x45, F = 0x46, G = 0x47, H = 0x48, I = 0x49, J = 0x4A, K = 0x4B, L = 0x4C, M = 0x4D, N = 0x4E, O = 0x4F, P = 0x50, Q = 0x51, R = 0x52, S = 0x53, T = 0x54, U = 0x55, V = 0x56, W = 0x57, X = 0x58, Y = 0x59, Z = 0x5A,
    LWin = 0x5B, RWin = 0x5C, Apps = 0x5D, Sleep = 0x5F,
    Numpad0 = 0x60, Numpad1 = 0x61, Numpad2 = 0x62, Numpad3 = 0x63, Numpad4 = 0x64, Numpad5 = 0x65, Numpad6 = 0x66, Numpad7 = 0x67, Numpad8 = 0x68, Numpad9 = 0x69,
    Multiply = 0x6A, Add = 0x6B, Separator = 0x6C, Subtract = 0x6D, Decimal = 0x6E, Divide = 0x6F,
    F1 = 0x70, F2 = 0x71, F3 = 0x72, F4 = 0x73, F5 = 0x74, F6 = 0x75, F7 = 0x76, F8 = 0x77, F9 = 0x78, F10 = 0x79, F11 = 0x7A, F12 = 0x7B, F13 = 0x7C, F14 = 0x7D, F15 = 0x7E, F16 = 0x7F, F17 = 0x80, F18 = 0x81, F19 = 0x82, F20 = 0x83, F21 = 0x84, F22 = 0x85, F23 = 0x86, F24 = 0x87,
    NumLock = 0x90, Scroll = 0x91,
    LShift = 0xA0, RShift = 0xA1, LControl = 0xA2, RControl = 0xA3, LMenu = 0xA4, RMenu = 0xA5,
    BrowserBack = 0xA6, BrowserForward = 0xA7, BrowserRefresh = 0xA8, BrowserStop = 0xA9, BrowserSearch = 0xAA, BrowserFavorites = 0xAB, BrowserHome = 0xAC,
    VolumeMute = 0xAD, VolumeDown = 0xAE, VolumeUp = 0xAF,
    MediaNextTrack = 0xB0, MediaPrevTrack = 0xB1, MediaStop = 0xB2, MediaPlayPause = 0xB3,
    LaunchMail = 0xB4, LaunchMediaSelect = 0xB5, LaunchApp1 = 0xB6, LaunchApp2 = 0xB7,
    Oem1 = 0xBA, OemPlus = 0xBB, OemComma = 0xBC, OemMinus = 0xBD, OemPeriod = 0xBE, Oem2 = 0xBF, Oem3 = 0xC0,
    Oem4 = 0xDB, Oem5 = 0xDC, Oem6 = 0xDD, Oem7 = 0xDE, Oem8 = 0xDF, Oem102 = 0xE2,
    ProcessKey = 0xE5, Packet = 0xE7, Attn = 0xF6, CrSel = 0xF7, ExSel = 0xF8, ErEof = 0xF9, Play = 0xFA, Zoom = 0xFB, Noname = 0xFC, Pa1 = 0xFD, OemClear = 0xFE
}

/// <summary>
/// Defines the return values for the WM_NCHITTEST message, indicating which part of the window the cursor is over.
/// </summary>
public enum HitTestValues : int
{
    /// <summary>On the screen background or on a dividing line between windows (same as Nowhere, but sends a beep). </summary>
    Error = -2,
    /// <summary>In a window currently covered by another window in the same thread. </summary>
    Transparent = -1,
    /// <summary>On the screen background or on a dividing line between windows. </summary>
    Nowhere = 0,
    /// <summary>In a client area. </summary>
    Client = 1,
    /// <summary>In a title bar. </summary>
    Caption = 2,
    /// <summary>In a window menu or in a Help button of a title bar. </summary>
    SysMenu = 3,
    /// <summary>In a size box (same as GrowBox). </summary>
    GrowBox = 4,
    /// <summary>In a menu. </summary>
    Menu = 5,
    /// <summary>In a horizontal scroll bar. </summary>
    HScroll = 6,
    /// <summary>In the vertical scroll bar. </summary>
    VScroll = 7,
    /// <summary>In a Minimize button. </summary>
    MinButton = 8,
    /// <summary>In a Maximize button. </summary>
    MaxButton = 9,
    /// <summary>In the left border of a resizable window. </summary>
    Left = 10,
    /// <summary>In the right border of a resizable window. </summary>
    Right = 11,
    /// <summary>In the upper-horizontal border of a window. </summary>
    Top = 12,
    /// <summary>In the upper-left corner of a window border. </summary>
    TopLeft = 13,
    /// <summary>In the upper-right corner of a window border. </summary>
    TopRight = 14,
    /// <summary>In the lower-horizontal border of a resizable window. </summary>
    Bottom = 15,
    /// <summary>In the lower-left corner of a border of a resizable window. </summary>
    BottomLeft = 16,
    /// <summary>In the lower-right corner of a border of a resizable window. </summary>
    BottomRight = 17,
    /// <summary>In the border of a window that does not have a sizing border. </summary>
    Border = 18,
    /// <summary>In a Close button. </summary>
    Close = 20,
    /// <summary>In a Help button. </summary>
    Help = 21
}

[Flags]
public enum TrackMouseEventFlags : uint
{
    Hover = 0x00000001,
    Leave = 0x00000002,
    NonClient = 0x00000010,
    Query = 0x40000000,
    Cancel = 0x80000000,

    HoverDefault = 0xFFFFFFFF
}

/// <summary>
/// Defines flags indicating the state of mouse buttons and modifier keys during mouse events.
/// </summary>
/// <remarks>
/// Primarily used to decode the <c>WPARAM</c> of mouse messages such as <c>WM_LBUTTONDOWN</c> 
/// or <c>WM_MOUSEMOVE</c>, mapping directly to <c>MK_*</c> native constants.
/// </remarks>
[Flags]
public enum MouseButtons : int
{
    None = 0x0000,
    Left = 0x0001,    // MK_LBUTTON
    Right = 0x0002,   // MK_RBUTTON
    Shift = 0x0004,   // MK_SHIFT
    Control = 0x0008, // MK_CONTROL
    Middle = 0x0010,  // MK_MBUTTON
    XButton1 = 0x0020,
    XButton2 = 0x0040
}

[Flags]
public enum SetHotKeyModifier : byte
{
    None = 0x00,
    Shift = 0x01, // HOTKEYF_SHIFT
    Control = 0x02, // HOTKEYF_CONTROL
    Alt = 0x04, // HOTKEYF_ALT
    Ext = 0x08  // HOTKEYF_EXT (Extended key modifier)
}

/// <summary>
/// Modifiers used with the RegisterHotKey function (MOD_*).
/// </summary>
[Flags]
public enum RegisterHotKeyModifiers : uint
{
    None = 0x0000,
    Alt = 0x0001,      // MOD_ALT
    Control = 0x0002,  // MOD_CONTROL
    Shift = 0x0004,    // MOD_SHIFT
    Win = 0x0008,      // MOD_WIN
    NoRepeat = 0x4000  // MOD_NOREPEAT
}

[Flags]
public enum KeyState : short
{
    None = 0,

    /// <summary>
    /// For GetKeyState: The key is toggled (e.g., Caps Lock is on).
    /// For GetAsyncKeyState: Indicates if the key was pressed since the last call. 
    /// WARNING: Microsoft explicitly states this bit is unreliable in modern Windows for GetAsyncKeyState.
    /// </summary>
    Toggled = 0x0001,

    /// <summary>
    /// The key is currently held down.
    /// </summary>
    Down = unchecked((short)0x8000)
}