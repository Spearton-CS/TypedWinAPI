namespace TypedWinAPI.User32;

/// <summary>
/// Exhaustive Windows Message Identifiers (WM_*).
/// Defines the message codes sent to a window procedure (WndProc) in Windows 10 / 11.
/// </summary>
public enum WindowMessage : uint
{
    #region Lifecycle & General

    /// <summary>Performs no operation. An application sends a WM_NULL message if it wants to post a message that the recipient window will ignore.</summary>
    Null = 0x0000,
    /// <summary>Sent when an application requests that a window be created by calling the CreateWindowEx or CreateWindow function.</summary>
    Create = 0x0001,
    /// <summary>Sent when a window is being destroyed. It is sent to the window procedure of the window being destroyed after the window is removed from the screen.</summary>
    Destroy = 0x0002,
    /// <summary>Sent after a window has been moved.</summary>
    Move = 0x0003,
    /// <summary>Sent to a window after its size has changed.</summary>
    Size = 0x0005,
    /// <summary>Sent to both the window being activated and the window being deactivated.</summary>
    Activate = 0x0006,
    /// <summary>Sent to a window after it has gained the keyboard focus.</summary>
    SetFocus = 0x0007,
    /// <summary>Sent to a window immediately before it loses the keyboard focus.</summary>
    KillFocus = 0x0008,
    /// <summary>Sent when an application changes its enabled state.</summary>
    Enable = 0x000A,
    /// <summary>An application sends the WM_SETREDRAW message to a window to allow changes in that window to be redrawn or to prevent changes in that window from being redrawn.</summary>
    SetRedraw = 0x000B,
    /// <summary>Sets the text of a window.</summary>
    SetText = 0x000C,
    /// <summary>Copies the text that corresponds to a window into a buffer provided by the caller.</summary>
    GetText = 0x000D,
    /// <summary>Determines the length, in characters, of the text associated with a window.</summary>
    GetTextLength = 0x000E,
    /// <summary>Sent when the system or another application makes a request to paint a portion of an application's window.</summary>
    Paint = 0x000F,
    /// <summary>Sent as a signal that a window or an application should terminate.</summary>
    Close = 0x0010,
    /// <summary>Sent to an application when the user chooses to end the session or when an application calls one of the shutdown functions.</summary>
    QueryEndSession = 0x0011,
    /// <summary>Indicates a request to terminate an application and is generated when the application calls the PostQuitMessage function.</summary>
    Quit = 0x0012,
    /// <summary>Sent to an icon when the user requests that the icon be opened into a window.</summary>
    QueryOpen = 0x0013,
    /// <summary>Sent when the window background must be erased (for example, when a window is resized).</summary>
    EraseBackground = 0x0014,
    /// <summary>Sent to all top-level windows when a change is made to a system color setting.</summary>
    SysColorChange = 0x0015,
    /// <summary>Sent to an application when the session ends.</summary>
    EndSession = 0x0016,
    /// <summary>Sent to a window when the ShowWindow function is called.</summary>
    ShowWindow = 0x0018,
    /// <summary>Sent to all top-level windows after the SetLocaleInfo function changes the system locale or after the user changes settings in Control Panel.</summary>
    SettingChange = 0x001A,
    /// <summary>Alias for SettingChange (WinAPI: WM_WININICHANGE).</summary>
    WinIniChange = 0x001A,
    /// <summary>Sent to all top-level windows when the user changes device-mode settings.</summary>
    DevModeChange = 0x001B,
    /// <summary>Sent to both the application being activated and the application being deactivated.</summary>
    ActivateApp = 0x001C,
    /// <summary>Sent to a window when the font used by the window is about to change.</summary>
    FontChange = 0x001D,
    /// <summary>Sent to an application when there is a change in the time zone settings of the system.</summary>
    TimeChange = 0x001E,
    /// <summary>Sent to a window when the user cancels the window's tracking of a popup menu.</summary>
    CancelMode = 0x001F,
    /// <summary>Sent to a window if the mouse causes the cursor to move within a window and mouse input is not captured.</summary>
    SetCursor = 0x0020,
    /// <summary>Sent when the cursor is in an inactive window and the user presses a mouse button.</summary>
    MouseActivate = 0x0021,
    /// <summary>Sent to a child window when the user clicks the child window's title bar, or when the window is activated, moved, or sized.</summary>
    ChildActivate = 0x0022,
    /// <summary>Sent by the computer-based training (CBT) application to a CBTProc hook procedure before any window is created, activated, moved, sized, minimized, maximized, or destroyed.</summary>
    QueuedSync = 0x0023,
    /// <summary>Sent to a window when the size or position of the window is about to change. Allows restricting window bounds.</summary>
    GetMinMaxInfo = 0x0024,
    /// <summary>Sent to a window when the SetWindowLong function is about to change one or more of the window's styles.</summary>
    StyleChanging = 0x007C,
    /// <summary>Sent to a window after the SetWindowLong function has changed one or more of the window's styles.</summary>
    StyleChanged = 0x007D,

    #endregion

    #region Window layout & Drawing hooks

    /// <summary>Sent to a minimized window when the background of the icon must be filled before painting the icon.</summary>
    IconEraseBackground = 0x0027,
    /// <summary>Sent to a dialog box procedure to set the keyboard focus to a different control in the dialog box.</summary>
    NextDialogControl = 0x0028,
    /// <summary>Sent to all windows when the user changes the system's spooler settings.</summary>
    SpoolerStatus = 0x002A,
    /// <summary>Sent to the parent window of an owner-drawn button, combo box, list box, or menu when a visual aspect of the control has changed.</summary>
    DrawItem = 0x002B,
    /// <summary>Sent to the parent window of an owner-drawn button, combo box, list box, or menu when the control is created.</summary>
    MeasureItem = 0x002C,
    /// <summary>Sent to the owner of a list box or combo box when the list box or combo box is destroyed or when items are removed.</summary>
    DeleteItem = 0x002D,
    /// <summary>Sent by a list box or combo box to its owner window to request the visual representation of an item.</summary>
    VKeyToItem = 0x002E,
    /// <summary>Sent by a list box with the LBS_WANTKEYBOARDINPUT style to its owner in response to a WM_KEYDOWN message.</summary>
    CharToItem = 0x002F,
    /// <summary>Sets the font that a control is to use when drawing text.</summary>
    SetFont = 0x0030,
    /// <summary>Retrieves the font with which a control is currently drawing its text.</summary>
    GetFont = 0x0031,
    /// <summary>Sent to a window to associate a hot key with the window.</summary>
    SetHotKey = 0x0032,
    /// <summary>Sent to a window to determine the hot key associated with that window.</summary>
    GetHotKey = 0x0033,
    /// <summary>Sent to a minimized (iconic) window when the window is about to be dragged by the user but does not have an icon defined for its class.</summary>
    QueryDragIcon = 0x0037,
    /// <summary>Sent to determine the relative position of a new item in the sorted list of an owner-drawn combo box or list box.</summary>
    CompareItem = 0x0039,
    /// <summary>Sent by the Microsoft Active Accessibility runtime to request an accessibility object.</summary>
    GetObject = 0x003D,
    /// <summary>Informs a window that the system is low on memory.</summary>
    Compacting = 0x0041,
    /// <summary>Sent to a window whose size or position is about to change as a result of a call to the SetWindowPos function or another window-management function.</summary>
    WindowPosChanging = 0x0046,
    /// <summary>Sent to a window whose size or position has changed as a result of a call to the SetWindowPos function or another window-management function.</summary>
    WindowPosChanged = 0x0047,
    /// <summary>Sent by the Windows or TaskBar for getting window's icon. If not proceed - Alt+Tab and TaskBar can just loose any icons</summary>
    GetIcon = 0x007F,
    /// <summary>For dynamic changing of window's icon</summary>
    SetIcon = 0x0080,

    #endregion

    #region Infrastructure & Communication

    /// <summary>Sent to an application to request that it draw a portion of its client area.</summary>
    PaintIcon = 0x0026,
    /// <summary>Sent when an application passes data to another application.</summary>
    CopyData = 0x004A,
    /// <summary>Posted to an application when a user cancels the application's journaling activities.</summary>
    CancelJournal = 0x004B,
    /// <summary>Sent by a common control to its parent window when an event has occurred or the control requires some information.</summary>
    Notify = 0x004E,
    /// <summary>Sent to a window when the user selects a new input language.</summary>
    InputLangChangeRequest = 0x0050,
    /// <summary>Sent to the topmost affected windows after the application's input language has been changed.</summary>
    InputLangChange = 0x0051,
    /// <summary>Sent to an application that has initiated a training session with Microsoft Windows Tutorial.</summary>
    TCard = 0x0052,
    /// <summary>Indicates that the user pressed the F1 key or clicked the Help button.</summary>
    Help = 0x0053,
    /// <summary>Sent to all windows when the user logs on or off.</summary>
    UserChanged = 0x0054,
    /// <summary>Determines if a window accepts ANSI or Unicode structures in the WM_NOTIFY notification message.</summary>
    NotifyFormat = 0x0055,
    /// <summary>Sent to a window when the system detects that the monitor display resolution or color depth has changed.</summary>
    DisplayChange = 0x007E,
    /// <summary>Sent to a window when the user clicks the right mouse button or presses Shift+F10 over it.</summary>
    ContextMenu = 0x007B,

    #endregion

    #region Non-client area

    /// <summary>Sent to a window when its non-client area is being created.</summary>
    NcCreate = 0x0081,
    /// <summary>Sent to a window when its non-client area is being destroyed.</summary>
    NcDestroy = 0x0082,
    /// <summary>Sent when the size and position of a window's client area must be calculated.</summary>
    NcCalcSize = 0x0083,
    /// <summary>Sent to a window in order to determine what part of the window corresponds to a particular mouse coordinate.</summary>
    NcHitTest = 0x0084,
    /// <summary>Sent to a window when its frame (non-client area) must be painted.</summary>
    NcPaint = 0x0085,
    /// <summary>Sent to a window when its non-client area needs to be changed to indicate an active or inactive state.</summary>
    NcActivate = 0x0086,
    /// <summary>Sent to the parent window of a control when the control is about to be drawn.</summary>
    GetDlgCode = 0x0087,
    /// <summary>Used to synchronize painting while navigating menus.</summary>
    SyncPaint = 0x0088,
    /// <summary>Sent to a window when the mouse pointer moves within its non-client area.</summary>
    NcMouseMove = 0x00A0,
    /// <summary>Sent when the user presses the left mouse button while the cursor is within the non-client area.</summary>
    NcLButtonDown = 0x00A1,
    /// <summary>Sent when the user releases the left mouse button while the cursor is within the non-client area.</summary>
    NcLButtonUp = 0x00A2,
    /// <summary>Sent when the user double-clicks the left mouse button while the cursor is within the non-client area.</summary>
    NcLButtonDblClk = 0x00A3,
    /// <summary>Sent when the user presses the right mouse button while the cursor is within the non-client area.</summary>
    NcRButtonDown = 0x00A4,
    /// <summary>Sent when the user releases the right mouse button while the cursor is within the non-client area.</summary>
    NcRButtonUp = 0x00A5,
    /// <summary>Sent when the user double-clicks the right mouse button while the cursor is within the non-client area.</summary>
    NcRButtonDblClk = 0x00A6,
    /// <summary>Sent when the user presses the middle mouse button while the cursor is within the non-client area.</summary>
    NcMButtonDown = 0x00A7,
    /// <summary>Sent when the user releases the middle mouse button while the cursor is within the non-client area.</summary>
    NcMButtonUp = 0x00A8,
    /// <summary>Sent when the user double-clicks the middle mouse button while the cursor is within the non-client area.</summary>
    NcMButtonDblClk = 0x00A9,
    /// <summary>Sent when the user presses the first or second X button while the cursor is in the nonclient area of a window.</summary>
    NcXButtonDown = 0x00AB,
    /// <summary>Sent when the user releases the first or second X button while the cursor is in the nonclient area of a window.</summary>
    NcXButtonUp = 0x00AC,
    /// <summary>Sent when the user double-clicks the first or second X button while the cursor is in the nonclient area of a window.</summary>
    NcXButtonDblClk = 0x00AD,
    /// <summary>Undocumented XP/Vista/Win7/10/11 Internal theme message for drawing caption headers.</summary>
    NcUahDrawCaption = 0x00AE,
    /// <summary>Undocumented XP/Vista/Win7/10/11 Internal theme message for drawing window frames.</summary>
    NcUahDrawFrame = 0x00AF,

    #endregion

    #region Standard Controls Colors

    /// <summary>Sent to the parent window of a message box before the system draws the message box.</summary>
    CtlColorMsgBox = 0x0132,
    /// <summary>Sent to the parent window of an edit control before the system draws the edit control.</summary>
    CtlColorEdit = 0x0133,
    /// <summary>Sent to the parent window of a list box before the system draws the list box.</summary>
    CtlColorListBox = 0x0134,
    /// <summary>Sent to the parent window of a button before the system draws the button.</summary>
    CtlColorBtn = 0x0135,
    /// <summary>Sent to a dialog box before the system draws the dialog box.</summary>
    CtlColorDlg = 0x0136,
    /// <summary>Sent to the parent window of a scroll bar control before the system draws the scroll bar.</summary>
    CtlColorScrollbar = 0x0137,
    /// <summary>Sent to the parent window of a static control before the system draws the static control.</summary>
    CtlColorStatic = 0x0138,

    #endregion

    #region Keyboard input

    /// <summary>Sent to the window with the keyboard focus when a nonsystem key is pressed.</summary>
    KeyDown = 0x0100,
    /// <summary>Sent to the window with the keyboard focus when a nonsystem key is released.</summary>
    KeyUp = 0x0101,
    /// <summary>Sent to the window with the keyboard focus when a WM_KEYDOWN message is translated by the TranslateMessage function.</summary>
    Char = 0x0102,
    /// <summary>Sent to the window with the keyboard focus when the user presses a dead key.</summary>
    DeadChar = 0x0103,
    /// <summary>Sent to the window with the keyboard focus when the user presses the F10 key (which activates the menu bar) or holds down the ALT key and then presses another key.</summary>
    SysKeyDown = 0x0104,
    /// <summary>Sent to the window with the keyboard focus when the user releases a key that was pressed while the ALT key was held down.</summary>
    SysKeyUp = 0x0105,
    /// <summary>Sent to the window with the keyboard focus when a WM_SYSKEYDOWN message is translated by the TranslateMessage function.</summary>
    SysChar = 0x0106,
    /// <summary>Sent to the window with the keyboard focus when the user releases a dead key.</summary>
    SysDeadChar = 0x0107,
    /// <summary>Sent to the window with the keyboard focus when a WM_KEYDOWN message is translated by the TranslateMessage function (Unicode counterpart of WM_CHAR).</summary>
    UniChar = 0x0109,

    #endregion

    #region Input Method Editor (IME) & Raw Input

    /// <summary>Sent immediately before the IME generates the composition string as a result of a keystroke.</summary>
    ImeStartComposition = 0x010D,
    /// <summary>Sent to an application when the IME ends composition.</summary>
    ImeEndComposition = 0x010E,
    /// <summary>Sent to the window when the IME composition status changes.</summary>
    ImeComposition = 0x010F,
    /// <summary>Sent to an application to provide IME window positioning and execution context data.</summary>
    ImeSetContext = 0x0281,
    /// <summary>Sent to an application when an IME window changes state.</summary>
    ImeNotify = 0x0282,
    /// <summary>Sent to an application to direct the IME window to perform a command.</summary>
    ImeControl = 0x0283,
    /// <summary>Sent to an application when the IME window finds no space to expand the area for the composition window.</summary>
    ImeCompositionFull = 0x0284,
    /// <summary>Sent to an application when the operating system is about to change the current IME.</summary>
    ImeSelect = 0x0285,
    /// <summary>Sent to an application when the IME generates a character.</summary>
    ImeChar = 0x0286,
    /// <summary>Sent to an application to request information from the application.</summary>
    ImeRequest = 0x0288,
    /// <summary>Sent to an application by the IME to notify the application of a key press.</summary>
    ImeKeyDown = 0x0290,
    /// <summary>Sent to an application by the IME to notify the application of a key release.</summary>
    ImeKeyUp = 0x0291,
    /// <summary>Sent to the window that registered to receive raw input when a device is added or removed.</summary>
    InputDeviceChange = 0x00FE,
    /// <summary>Sent to the window that is receiving raw input from a HID device (Mouse/Keyboard/Gamepad).</summary>
    Input = 0x00FF,

    #endregion

    #region UI commands & System menus

    /// <summary>Sent to the dialog box procedure immediately before a dialog box is displayed.</summary>
    InitDialog = 0x0110,
    /// <summary>Sent when the user selects a command item from a menu, when a control sends a notification message to its parent window, or when an accelerator keystroke is translated.</summary>
    Command = 0x0111,
    /// <summary>Sent when the user selects a command from the Window menu (formerly known as the system or control menu) or when the user chooses the maximize button, minimize button, restore button, or close button.</summary>
    SysCommand = 0x0112,
    /// <summary>Sent to the window procedure associated with a timer when the timer expires.</summary>
    Timer = 0x0113,
    /// <summary>Sent when a horizontal scroll bar receives a scroll event.</summary>
    HScroll = 0x0114,
    /// <summary>Sent when a vertical scroll bar receives a scroll event.</summary>
    VScroll = 0x0115,

    #endregion

    #region Client area mouse input

    /// <summary>Sent to a window when the mouse pointer moves.</summary>
    MouseMove = 0x0200,
    /// <summary>Sent when the user presses the left mouse button while the cursor is in the client area of a window.</summary>
    LButtonDown = 0x0201,
    /// <summary>Sent when the user releases the left mouse button while the cursor is in the client area of a window.</summary>
    LButtonUp = 0x0202,
    /// <summary>Sent when the user double-clicks the left mouse button while the cursor is in the client area of a window.</summary>
    LButtonDblClk = 0x0203,
    /// <summary>Sent when the user presses the right mouse button while the cursor is in the client area of a window.</summary>
    RButtonDown = 0x0204,
    /// <summary>Sent when the user releases the right mouse button while the cursor is in the client area of a window.</summary>
    RButtonUp = 0x0205,
    /// <summary>Sent when the user double-clicks the right mouse button while the cursor is in the client area of a window.</summary>
    RButtonDblClk = 0x0206,
    /// <summary>Sent when the user presses the middle mouse button while the cursor is in the client area of a window.</summary>
    MButtonDown = 0x0207,
    /// <summary>Sent when the user releases the middle mouse button while the cursor is in the client area of a window.</summary>
    MButtonUp = 0x0208,
    /// <summary>Sent when the user double-clicks the middle mouse button while the cursor is in the client area of a window.</summary>
    MButtonDblClk = 0x0209,
    /// <summary>Sent to the focus window when the mouse wheel is rotated.</summary>
    MouseWheel = 0x020A,
    /// <summary>Sent when the user presses the first or second X button while the cursor is in the client area.</summary>
    XButtonDown = 0x020B,
    /// <summary>Sent when the user releases the first or second X button while the cursor is in the client area.</summary>
    XButtonUp = 0x020C,
    /// <summary>Sent when the user double-clicks the first or second X button while the cursor is in the client area.</summary>
    XButtonDblClk = 0x020D,
    /// <summary>Sent to the focus window when the mouse horizontal wheel is tilted or rotated.</summary>
    MouseHWheel = 0x020E,
    /// <summary>Posted to a window when the cursor hovers over the client area of the window for the period of time specified in a prior call to TrackMouseEvent.</summary>
    MouseHover = 0x02A1,
    /// <summary>Posted to a window when the cursor leaves the client area of the window specified in a prior call to TrackMouseEvent.</summary>
    MouseLeave = 0x02A3,
    /// <summary>Posted to a window when the cursor hovers over the non-client area of the window.</summary>
    NcMouseHover = 0x02A0,
    /// <summary>Posted to a window when the cursor leaves the non-client area of the window.</summary>
    NcMouseLeave = 0x02A2,

    #endregion

    #region Touch, Pen & Gestures

    /// <summary>Sent to a window when one or more touch points (fingers) touch the screen.</summary>
    Touch = 0x0240,
    /// <summary>Sent to a window when a gesture (pan, zoom, rotate via trackpad or screen) is detected.</summary>
    Gesture = 0x0119,
    /// <summary>Sent to a window before a gesture is processed to allow the window to configure what gestures it wants to receive.</summary>
    GestureNotify = 0x011A,

    #endregion

    #region Window sizing & Drag-drop state

    /// <summary>Sent to the parent window of a child window when the child window is created or destroyed, or when the user clicks a mouse button while the cursor is over the child window.</summary>
    ParentNotify = 0x0210,
    /// <summary>Informs an application's main window procedure that a menu modal loop has been entered.</summary>
    EnterMenuLoop = 0x0211,
    /// <summary>Informs an application's main window procedure that a menu modal loop has been exited.</summary>
    ExitMenuLoop = 0x0212,
    /// <summary>Sent to an application when the right or left arrow key is used to switch between the menu bar and the system menu.</summary>
    NextMenu = 0x0213,
    /// <summary>Sent to a window that the user is resizing. Inspecting this allows changing resize behavior dynamically.</summary>
    Sizing = 0x0214,
    /// <summary>Sent to the window that is losing the mouse capture.</summary>
    CaptureChanged = 0x0215,
    /// <summary>Sent to a window that the user is moving.</summary>
    Moving = 0x0216,
    /// <summary>Notifies an application of a change to the hardware configuration of a device or the computer.</summary>
    DeviceChange = 0x0219,
    /// <summary>Sent once to a window after it enters the moving or sizing modal loop.</summary>
    EnterSizeMove = 0x0231,
    /// <summary>Sent once to a window after it exits the moving or sizing modal loop.</summary>
    ExitSizeMove = 0x0232,
    /// <summary>Sent when the user drops a file on the window of an application that has registered itself as a recipient of dropped files.</summary>
    DropFiles = 0x0233,

    #endregion

    #region Modern windows 10|11 integration

    /// <summary>Sent when the effective dots per inch (dpi) for a window has changed.</summary>
    DpiChanged = 0x02E0,
    /// <summary>Sent to child windows immediately before their parent's DPI changes.</summary>
    DpiChangedBeforeParent = 0x02E2,
    /// <summary>Sent to child windows immediately after their parent's DPI changes.</summary>
    DpiChangedAfterParent = 0x02E3,
    /// <summary>Sent to a window to query the size of a window's client area when DPI scaling occurs.</summary>
    GetDpiScaledSize = 0x02E4,
    /// <summary>Sent to all top-level windows when the Desktop Window Manager (DWM) composition state changes (e.g., Aero/Acrylic toggles).</summary>
    DwmCompositionChanged = 0x031E,
    /// <summary>Sent to a window when its non-client area needs to be painted by the DWM.</summary>
    DwmNcPaint = 0x031F,
    /// <summary>Sent to all top-level windows when the colorization color has changed.</summary>
    DwmColorizationColorChanged = 0x0320,
    /// <summary>Sent to a window when its maximized state has changed.</summary>
    DwmWindowMaximizedChange = 0x0321,
    /// <summary>Sent to all windows when the user changes the current OS visual style theme.</summary>
    ThemeChanged = 0x031A,
    /// <summary>Sent to a window when the layout of the title bar buttons is requested (e.g., Windows 11 Snap Layouts metrics).</summary>
    GetTitleBarInfoEx = 0x033F,

    #endregion

    #region Power Management & Session

    /// <summary>Notifies an application of power management events (battery state, low power, suspension, resume).</summary>
    PowerBroadcast = 0x0218,
    /// <summary>Informs the application about changes in the remote desktop or local terminal session status (lock/unlock screen).</summary>
    WtsSessionChange = 0x02B1,

    #endregion

    #region System printing & Context hooks

    /// <summary>Requests that a window draw its client and non-client areas into a specified device context (DC).</summary>
    Print = 0x0317,
    /// <summary>Requests that a window draw its client area into a specified device context (typically for printing/screenshots).</summary>
    PrintClient = 0x0318,
    /// <summary>Notifies a window that the user generated an application command event, for example, by clicking an application command button using the mouse or typing an application command key on the keyboard.</summary>
    AppCommand = 0x0319,

    #endregion

    #region Clipboard

    /// <summary>An application sends the WM_CUT message to an edit control or combo box to delete the current selection and copy it to the clipboard.</summary>
    Cut = 0x0300,
    /// <summary>An application sends the WM_COPY message to an edit control or combo box to copy the current selection to the clipboard.</summary>
    Copy = 0x0301,
    /// <summary>An application sends the WM_PASTE message to an edit control or combo box to copy the current content of the clipboard into the control.</summary>
    Paste = 0x0302,
    /// <summary>An application sends the WM_CLEAR message to an edit control or combo box to delete (clear) the current selection, if any, from the edit control.</summary>
    Clear = 0x0303,
    /// <summary>An application sends the WM_UNDO message to an edit control to undo the last operation.</summary>
    Undo = 0x0304,
    /// <summary>Sent to the clipboard owner if it has delayed rendering a specific clipboard format and if an application has requested data in that format.</summary>
    RenderFormat = 0x0305,
    /// <summary>Sent to the clipboard owner before it is destroyed, if the clipboard owner has delayed rendering one or more clipboard formats.</summary>
    RenderAllFormats = 0x0306,
    /// <summary>Sent to the clipboard owner when a call to the EmptyClipboard function empties the clipboard.</summary>
    DestroyClipboard = 0x0307,
    /// <summary>Sent to the first window in the clipboard viewer chain when the content of the clipboard changes.</summary>
    DrawClipboard = 0x0308,
    /// <summary>Sent to the clipboard owner when the clipboard contains data in the CF_OWNERDISPLAY format and the clipboard application's client area needs repainting.</summary>
    PaintClipboard = 0x0309,
    /// <summary>Sent to the clipboard owner when the clipboard contains data in the CF_OWNERDISPLAY format and an event occurs in the clipboard viewer's vertical scroll bar.</summary>
    VScrollClipboard = 0x030A,
    /// <summary>Sent to the clipboard owner when the clipboard contains data in the CF_OWNERDISPLAY format and the clipboard viewer's client area has changed size.</summary>
    SizeClipboard = 0x030B,
    /// <summary>Sent to the clipboard owner by a clipboard viewer window to request the name of a CF_OWNERDISPLAY clipboard format.</summary>
    AskCbFormatName = 0x030C,
    /// <summary>Sent to the first window in the clipboard viewer chain when a window is being removed from the chain.</summary>
    ChangeCbChain = 0x030D,
    /// <summary>Sent to the clipboard owner when the clipboard contains data in the CF_OWNERDISPLAY format and an event occurs in the clipboard viewer's horizontal scroll bar.</summary>
    HScrollClipboard = 0x030E,
    /// <summary>Sent when the contents of the clipboard have changed.</summary>
    ClipboardUpdate = 0x031D,

    #endregion

    #region Extensibility limits (User & App ranges)

    /// <summary>Used to define private messages for use by private window classes, usually of the form WM_USER+X.</summary>
    User = 0x0400,
    /// <summary>Used to define private messages for use by the application, usually of the form WM_APP+X.</summary>
    App = 0x8000

    #endregion
}

/// <summary>
/// Dialog Box Window Messages (WM_DM_* / DM_*).
/// Specific messages sent to dialog boxes or control procedures within a dialog.
/// </summary>
public enum DialogMessage : uint
{
    /// <summary>Sent to the dialog box procedure to retrieve the identifier of the default push button control.</summary>
    GetDefId = 0x0400, // DM_GETDEFID

    /// <summary>Sent to the dialog box procedure to set the default push button control for a dialog box.</summary>
    SetDefId = 0x0401, // DM_SETDEFID

    /// <summary>Sent to a dialog box to force it to re-evaluate its layout and control positioning.</summary>
    Reposition = 0x0402, // DM_REPOSITION

    /// <summary>Sent to the dialog box procedure immediately before a dialog box is displayed. Dialog box procedures typically use this message to initialize controls and carry out any other initialization tasks.</summary>
    InitDialog = 0x0110, // WM_INITDIALOG

    /// <summary>Sent to a dialog box procedure to set the keyboard focus to a different control in the dialog box.</summary>
    NextDialogControl = 0x0028, // WM_NEXTDLGCTL

    /// <summary>Internal dialog engine message for initializing 3D container rendering hooks (legacy but sent by Win11 for compatibility).</summary>
    W32CtlContainer = 0x0119, // WM_WTHREEDCONTAINER (Overrides WM_GESTURE in dialog context)

    /// <summary>Sent by the dialog engine to retrieve the underlying accessibility or HTML object inside an MSHTML dialog host.</summary>
    HtmlGetObject = 0x011A // WM_HTML_GETOBJECT (Overrides WM_GESTURENOTIFY in dialog context)
}

/// <summary>
/// Windows Menu Architecture Messages (WM_MENU*).
/// Sent to the owner window of a menu during its lifecycle and interactions.
/// </summary>
public enum MenuMessage : uint
{
    /// <summary>Sent when a menu is about to become active. It occurs when the user clicks an item on the menu bar or presses a menu key.</summary>
    InitMenu = 0x0116,

    /// <summary>Sent when a drop-down menu or submenu is about to be displayed. Allows dynamic modification of items.</summary>
    InitMenuPopup = 0x0117,

    /// <summary>Sent when the user selects a menu item but before it is clicked/executed.</summary>
    MenuSelect = 0x011F,

    /// <summary>Sent when a menu character is pressed that does not match any mnemonic character defined for the current menu.</summary>
    MenuChar = 0x0120,

    /// <summary>Sent to the owner window of a modal dialog box or menu that is entering an idle state.</summary>
    EnterIdle = 0x0121,

    /// <summary>Sent when the user releases the right mouse button while the cursor is on a menu item.</summary>
    MenuRButtonUp = 0x0122,

    /// <summary>Sent to the owner of a drag-and-drop menu when the user drags a menu item.</summary>
    MenuDrag = 0x0123,

    /// <summary>Sent to the owner of a drag-and-drop menu when the mouse cursor enters a menu item or moves from the center of the item to the top or bottom of the item.</summary>
    MenuGetObject = 0x0124,

    /// <summary>Sent when a drop-down menu or submenu has been destroyed.</summary>
    UninitMenuPopup = 0x0125,

    /// <summary>Sent when the user makes a selection from a menu.</summary>
    MenuCommand = 0x0126,

    /// <summary>Notifies an application's main window procedure that a menu modal loop has been entered.</summary>
    EnterMenuLoop = 0x0211,

    /// <summary>Notifies an application's main window procedure that a menu modal loop has been exited.</summary>
    ExitMenuLoop = 0x0212,

    /// <summary>Sent to an application when the right or left arrow key is used to switch between the menu bar and the system menu.</summary>
    NextMenu = 0x0213
}

/// <summary>
/// Multiple-Document Interface Messages (WM_MDI*).
/// Sent to an MDI client window to control or query child windows.
/// </summary>
public enum MdiMessage : uint
{
    /// <summary>An application sends the WM_MDICREATE message to a multiple-document interface (MDI) client window to create an MDI child window.</summary>
    Create = 0x0220,

    /// <summary>An application sends the WM_MDIDESTROY message to a multiple-document interface (MDI) client window to close an MDI child window.</summary>
    Destroy = 0x0221,

    /// <summary>An application sends the WM_MDIACTIVATE message to a multiple-document interface (MDI) client window to instruct the client window to activate a different MDI child window.</summary>
    Activate = 0x0222,

    /// <summary>An application sends the WM_MDIRESTORE message to a multiple-document interface (MDI) client window to restore an MDI child window from maximized or minimized size.</summary>
    Restore = 0x0223,

    /// <summary>An application sends the WM_MDINEXT message to a multiple-document interface (MDI) client window to activate the next or previous child window.</summary>
    Next = 0x0224,

    /// <summary>An application sends the WM_MDIMAXIMIZE message to a multiple-document interface (MDI) client window to maximize an MDI child window.</summary>
    Maximize = 0x0225,

    /// <summary>An application sends the WM_MDICASCADE message to a multiple-document interface (MDI) client window to arrange all its child windows in a cascade format.</summary>
    Cascade = 0x0226,

    /// <summary>An application sends the WM_MDITILE message to a multiple-document interface (MDI) client window to arrange all of its MDI child windows in a tile format.</summary>
    Tile = 0x0227,

    /// <summary>An application sends the WM_MDIICONARRANGE message to a multiple-document interface (MDI) client window to arrange all minimized MDI child windows.</summary>
    IconArrange = 0x0228,

    /// <summary>An application sends the WM_MDIGETACTIVE message to a multiple-document interface (MDI) client window to retrieve the handle to the active MDI child window.</summary>
    GetActive = 0x0229,

    /// <summary>An application sends the WM_MDISETMENU message to a multiple-document interface (MDI) client window to replace the entire menu of an MDI frame window, to replace the Window menu of the frame window, or both.</summary>
    SetMenu = 0x0230,

    /// <summary>An application sends the WM_MDIREFRESHMENU message to a multiple-document interface (MDI) client window to refresh the window menu of the MDI frame window.</summary>
    RefreshMenu = 0x0234
}

public enum HelpInfoContextType : int
{
    Window = 1,
    MenuItem = 2
}

/// <summary>
/// Specifies options for drawing a window into a device context via the WM_PRINT and WM_PRINTCLIENT messages.
/// </summary>
[Flags]
public enum PrintFlags : int
{
    None = 0x00,
    /// <summary> Draws the window only if it is visible. </summary>
    CheckVisible = 0x01,
    /// <summary> Draws the non-client area (borders, title bar) of the window. </summary>
    NonClient = 0x02,
    /// <summary> Draws the client area of the window. </summary>
    Client = 0x04,
    /// <summary> Erases the background before drawing the window. </summary>
    EraseBackground = 0x08,
    /// <summary> Draws all visible children windows. </summary>
    PrintChildren = 0x10,
    /// <summary> Draws all owned windows. </summary>
    PrintOwned = 0x20
}

/// <summary>
/// Represents the type of system command requested via WM_SYSCOMMAND.
/// </summary>
/// <remarks>
/// Note: The four low-order bits of the <c>wParam</c> are used internally by the system. 
/// When testing these values, use the bitwise AND operator with <c>0xFFF0</c>.
/// </remarks>
public enum SystemCommand : int
{
    Size = 0xF000,
    Move = 0xF010,
    Minimize = 0xF020,
    Maximize = 0xF030,
    NextWindow = 0xF040,
    PrevWindow = 0xF050,
    Close = 0xF060,
    VScroll = 0xF070,
    HScroll = 0xF080,
    MouseMenu = 0xF090,
    KeyMenu = 0xF100,
    Arrange = 0xF110,
    Restore = 0xF120,
    TaskList = 0xF130,
    ScreenSave = 0xF140,
    HotKey = 0xF150,
    Default = 0xF160,
    MonitorPower = 0xF170,
    ContextHelp = 0xF180,
    Separator = 0xF00F // SC_SEPARATOR
}

[Flags]
public enum PeekMessageRemoveFlags : uint
{
    NoRemove = 0x0000,
    Remove = 0x0001,
    NoYield = 0x0002
}