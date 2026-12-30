namespace TypedWinAPI.Shell32;

/// <summary>
/// Flags that indicate the content and validity of the members of ShellExecuteInfoW.
/// WinAPI: SEE_MASK_*
/// </summary>
[Flags]
public enum ShellExecuteFlags : uint
{
    /// <summary> Default. No special mask. WinAPI: SEE_MASK_DEFAULT </summary>
    Default = 0x00000000,
    /// <summary> Use the class name given by the lpClass member. WinAPI: SEE_MASK_CLASSNAME </summary>
    ClassName = 0x00000001,
    /// <summary> Use the class key given by the hkeyClass member. WinAPI: SEE_MASK_CLASSKEY </summary>
    ClassKey = 0x00000003,
    /// <summary> Use the item identifier list given by the lpIDList member. WinAPI: SEE_MASK_IDLIST </summary>
    IdList = 0x00000004,
    /// <summary> Use the item identifier list to invoke the application. WinAPI: SEE_MASK_INVOKEIDLIST </summary>
    InvokeIdList = 0x0000000C,
    /// <summary> Use the icon given by the hIcon member (deprecated). WinAPI: SEE_MASK_ICON </summary>
    Icon = 0x00000010,
    /// <summary> Use the keyboard shortcut given by the dwHotKey member. WinAPI: SEE_MASK_HOTKEY </summary>
    HotKey = 0x00000020,
    /// <summary> Indicate that the hProcess member receives the process handle. WinAPI: SEE_MASK_NOCLOSEPROCESS </summary>
    NoCloseProcess = 0x00000040,
    /// <summary> Validate the share and connect to a drive letter. WinAPI: SEE_MASK_CONNECTNETDRV </summary>
    ConnectNetDrive = 0x00000080,
    /// <summary> Wait for the DDE conversation to terminate before returning. WinAPI: SEE_MASK_NOASYNC </summary>
    NoAsync = 0x00000100,
    /// <summary> Alias for NoAsync. WinAPI: SEE_MASK_FLAG_DDEWAIT </summary>
    DdeWait = 0x00000100,
    /// <summary> Expand any environment variables in lpFile or lpDirectory. WinAPI: SEE_MASK_DOENVSUBST </summary>
    ExpandEnvironmentVariables = 0x00000200,
    /// <summary> Do not display an error message box if an error occurs. WinAPI: SEE_MASK_FLAG_NO_UI </summary>
    NoUi = 0x00000400,
    /// <summary> Indicate a Unicode application. WinAPI: SEE_MASK_UNICODE </summary>
    Unicode = 0x00004000,
    /// <summary> Create a new console for the process instead of inheriting the parent's console. WinAPI: SEE_MASK_NO_CONSOLE </summary>
    NoConsole = 0x00008000,
    /// <summary> Execution can be performed on a background thread. WinAPI: SEE_MASK_ASYNCOK </summary>
    AsyncOk = 0x00100000,
    /// <summary> Use the monitor given by the hMonitor member. WinAPI: SEE_MASK_HMONITOR </summary>
    Monitor = 0x00200000,
    /// <summary> Do not perform a zone check. WinAPI: SEE_MASK_NOZONECHECKS </summary>
    NoZoneChecks = 0x00800000,
    /// <summary> Do not query the class store for the application. WinAPI: SEE_MASK_NOQUERYCLASSSTORE </summary>
    NoQueryClassStore = 0x01000000,
    /// <summary> Wait for the new process to become idle before returning. WinAPI: SEE_MASK_WAITFORINPUTIDLE </summary>
    WaitForInputIdle = 0x02000000,
    /// <summary> Keep track of the number of times this application has been launched. WinAPI: SEE_MASK_FLAG_LOG_USAGE </summary>
    LogUsage = 0x04000000,
    /// <summary> The hInstApp member specifies an IUnknown implementing IServiceProvider. WinAPI: SEE_MASK_FLAG_HINST_IS_SITE </summary>
    InstanceIsSite = 0x08000000
}