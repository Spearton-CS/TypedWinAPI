namespace TypedWinAPI.Shell32;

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
