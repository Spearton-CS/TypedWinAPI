using TypedWinAPI.User32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.Shell32;

unsafe partial struct ShellExecuteInfo
{
    public ShellExecuteInfo() => Size = 112;
    public ShellExecuteInfo(
        ShellExecuteFlags flags,
        WindowHandle window,
        char* verb,
        char* file,
        char* parameters,
        char* directory,
        ShowWindowCommand showCommand,
        InstanceHandle appInstance,
        ShellItemId* itemidList,
        char* className,
        ADVAPI32.KeyHandle classKey,
        HotKey hotKey,
        IconHandle icon,
        MonitorHandle monitor,
        ProcessHandle process) : this()
    {
        Flags = flags;
        Window = window;
        Verb = verb;
        File = file;
        Parameters = parameters;
        Directory = directory;
        ShowCommand = showCommand;
        AppInstance = appInstance;
        ItemIdList = itemidList;
        ClassName = className;
        ClassKey = classKey;
        HotKey = hotKey;
        Icon = icon;
        Monitor = monitor;
        Process = process;
    }
}