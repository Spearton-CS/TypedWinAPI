namespace TypedWinAPI.SHCore;

/// <summary>
/// Specifies DPI measurement modes for a monitor. WinAPI: MonitorDpiType (MDT_*)
/// </summary>
public enum MonitorDpiType : int
{
    /// <summary> Effective DPI used for UI scaling. WinAPI: MDT_EFFECTIVE_DPI </summary>
    Effective = 0,
    /// <summary> Alias for Effective. WinAPI: MDT_DEFAULT </summary>
    Default = 0,
    /// <summary> Angular DPI for optical rendering. WinAPI: MDT_ANGULAR_DPI </summary>
    Angular = 1,
    /// <summary> Native DPI reported by the monitor's EDID. WinAPI: MDT_RAW_DPI </summary>
    Raw = 2
}

/// <summary>
/// Defines DPI-awareness levels for a process. WinAPI: ProcessDpiAwareness
/// </summary>
public enum ProcessDpiAwareness : int
{
    /// <summary> Process does not scale for DPI changes; Windows stretches the window. WinAPI: PROCESS_DPI_UNAWARE </summary>
    Unaware = 0,
    /// <summary> DPI-aware for the primary monitor only. WinAPI: PROCESS_SYSTEM_DPI_AWARE </summary>
    SystemAware = 1,
    /// <summary> Per-monitor DPI aware. WinAPI: PROCESS_PER_MONITOR_DPI_AWARE </summary>
    PerMonitorAware = 2
}