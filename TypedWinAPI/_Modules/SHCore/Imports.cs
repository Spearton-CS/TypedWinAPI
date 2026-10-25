using System.Runtime.InteropServices;

using TypedWinAPI.User32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.SHCore;

public static unsafe partial class SHCore
{
    public const string DLL = "shcore.dll";

    #region DPI

    /// <summary>
    /// Sets the DPI awareness for the current process.
    /// </summary>
    [LibraryImport(DLL)]
    public static partial HRESULT SetProcessDpiAwareness(PROCESS_DPI_AWARENESS value);

    /// <summary>
    /// Retrieves the DPI awareness of the specified process.
    /// </summary>
    /// <param name="hProcess">Handle of the process. If null (or zero), retrieves the awareness of the current process.</param>
    /// <param name="value"></param>
    [LibraryImport(DLL)]
    public static partial HRESULT GetProcessDpiAwareness(ProcessHandle hProcess, out PROCESS_DPI_AWARENESS value);

    /// <summary>
    /// Retrieves the dots-per-inch (DPI) for the specified monitor.
    /// </summary>
    [LibraryImport(DLL)]
    public static partial HRESULT GetDpiForMonitor(HMONITOR hmon, MONITOR_DPI_TYPE dpiType, out uint dpiX, out uint dpiY);
    
    #endregion
}