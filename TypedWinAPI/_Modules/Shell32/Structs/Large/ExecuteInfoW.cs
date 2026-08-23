namespace TypedWinAPI.Shell32;

unsafe partial struct ExecuteInfoW
{
    public ExecuteInfoW() => this.cbSize = 120;
    public ExecuteInfoW(
        ExecuteMask fMask,
        User32.WindowHandle hwnd,
        char* lpVerb,
        char* lpFile,
        char* lpParameters,
        char* lpDirectory,
        User32.ShowWindowCommand nShow,
        InstanceHandle hInstApp,
        SHItemID* lpIDList,
        char* lpClass,
        KeyHandle hKeyClass,
        User32.HotKey dwHotKey,
        User32.IconHandle hIcon,
        SHCore.MonitorHandle hMonitor,
        ProcessHandle hProcess)
    {
        this.cbSize = 120;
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