namespace TypedWinAPI.Shell32;

/// <summary>
/// Flags that indicate the content and validity of the other structure members.
/// </summary>
[Flags]
public enum ExecuteMask : uint
{
    /// <summary> Default. No special mask. </summary>
    DEFAULT = 0x00000000,
    /// <summary> Use the class name given by the lpClass member. </summary>
    CLASSNAME = 0x00000001,
    /// <summary> Use the class key given by the hkeyClass member. </summary>
    CLASSKEY = 0x00000003,
    /// <summary> Use the item identifier list given by the lpIDList member. </summary>
    IDLIST = 0x00000004,
    /// <summary> Use the item identifier list to invoke the application. </summary>
    INVOKEIDLIST = 0x0000000c,
    /// <summary> Use the icon given by the hIcon member. </summary>
    ICON = 0x00000010,
    /// <summary> Use the keyboard shortcut given by the dwHotKey member. </summary>
    HOTKEY = 0x00000020,
    /// <summary> Use to indicate that the hProcess member receives the process handle. </summary>
    NOCLOSEPROCESS = 0x00000040,
    /// <summary> Validate the share and connect to a drive letter. </summary>
    CONNECTNETDRV = 0x00000080,
    /// <summary> Wait for the DDE conversation to terminate before returning. </summary>
    NOASYNC = 0x00000100,
    /// <summary> Wait for the DDE conversation to terminate before returning. (Same as NOASYNC) </summary>
    FLAG_DDEWAIT = 0x00000100,
    /// <summary> Expand any environment variables specified in the string given by the lpFile or lpDirectory member. </summary>
    DOENVSUBST = 0x00000200,
    /// <summary> Do not display an error message box if an error occurs. </summary>
    FLAG_NO_UI = 0x00000400,
    /// <summary> Use this flag to indicate a Unicode application. </summary>
    UNICODE = 0x00004000,
    /// <summary> Use to create a console for the new process instead of having it inherit the parent's console. </summary>
    NO_CONSOLE = 0x00008000,
    /// <summary> The execution can be performed on a background thread. </summary>
    ASYNCOK = 0x00100000,
    /// <summary> Use the monitor given by the hMonitor member. </summary>
    MonitorHandle = 0x00200000,
    /// <summary> Do not perform a zone check. </summary>
    NOZONECHECKS = 0x00800000,
    /// <summary> Do not query the class store for the application. </summary>
    NOQUERYCLASSSTORE = 0x01000000,
    /// <summary> Wait for the new process to become idle before returning. </summary>
    WAITFORINPUTIDLE = 0x02000000,
    /// <summary> Keep track of the number of times this application has been launched. </summary>
    FLAG_LOG_USAGE = 0x04000000,
    /// <summary> The hInstApp member is used to specify the IUnknown of an object that implements IServiceProvider. </summary>
    FLAG_HINST_IS_SITE = 0x08000000,
}

[Flags]
public enum ShellExecuteFlags : uint
{
    Default = 0x00000000,
    Classname = 0x00000001,
    Classkey = 0x00000003,
    IdList = 0x00000004,
    InvokeIdList = 0x0000000C,
    HotKey = 0x00000020,
    NoCloseProcess = 0x00000040,
    ConnectNetDrv = 0x00000080,
    NoAsync = 0x00000100,
    DoEnvSubst = 0x00000200,
    FlagNoUI = 0x00000400,
    Unicode = 0x00004000,
    NoConsole = 0x00008000,
    AsyncOK = 0x00100000,
    HMonitor = 0x00200000,
    NoZoneChecks = 0x00800000,
    NoUI = 0x04000000,
    WaitForInputIdle = 0x02000000
}