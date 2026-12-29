using TypedWinAPI.User32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.Shell32;

unsafe partial struct SHELLEXECUTEINFOW
{
    public SHELLEXECUTEINFOW() => this.cbSize = 112;
    public SHELLEXECUTEINFOW(
        ExecuteMask fMask,
        WindowHandle hwnd,
        char* lpVerb,
        char* lpFile,
        char* lpParameters,
        char* lpDirectory,
        ShowWindowCommand nShow,
        InstanceHandle hInstApp,
        SHITEMID* lpIDList,
        char* lpClass,
        ADVAPI32.KeyHandle hKeyClass,
        HotKey dwHotKey,
        IconHandle hIcon,
        MonitorHandle hMonitor,
        ProcessHandle hProcess) : this()
    {
        this.fMask = fMask;
        this.hwnd = hwnd;
        this.lpVerb = lpVerb;
        this.lpFile = lpFile;
        this.lpParameters = lpParameters;
        this.lpDirectory = lpDirectory;
        this.nShow = nShow;
        this.hInstApp = hInstApp;
        this.lpIDList = lpIDList;
        this.lpClass = lpClass;
        this.hKeyClass = hKeyClass;
        this.dwHotKey = dwHotKey;
        this.hIcon = hIcon;
        this.hMonitor = hMonitor;
        this.hProcess = hProcess;
    }
}