namespace TypedWinAPI.SHCore;

/// <summary>
/// Specifies DPI measurement modes for a monitor.
/// </summary>
/// <remarks>Values are expressed in dots per inch (DPI). Use EFFECTIVE_DPI for UI scaling, ANGULAR_DPI for
/// angular/optical rendering, and RAW_DPI for the monitor's EDID-reported native DPI, which may differ from logical or
/// OS-scaled DPI.</remarks>
public enum MONITOR_DPI_TYPE
{
    /// <summary>
    /// The effective DPI used to determine the scale factor for UI elements.
    /// </summary>
    /// <remarks>Expressed in dots per inch (DPI); use when calculating UI scaling across display
    /// densities.</remarks>
    EFFECTIVE_DPI = 0,

    /// <summary>
    /// Angular dots-per-inch (DPI) measurement used for specific optical rendering.
    /// </summary>
    /// <remarks>Represents the angular DPI mode used by optical rendering subsystems to control angular
    /// resolution.</remarks>
    ANGULAR_DPI = 1,

    /// <summary>
    /// Raw DPI value reported by the monitor's EDID.
    /// </summary>
    /// <remarks>EDID (Extended Display Identification Data) reported native dots-per-inch; may differ from OS
    /// scaling or logical DPI.</remarks>
    RAW_DPI = 2
}

/// <summary>
/// Defines DPI-awareness levels for a process that control how Windows scales the process on displays with different
/// DPI settings.
/// </summary>
/// <remarks>Used with Windows DPI APIs to control scaling behavior</remarks>
public enum PROCESS_DPI_AWARENESS
{
    Invalid = -1,
    /// <summary>
    /// Old behavior, Windows does stretching of window... Worst one
    /// </summary>
    Unaware = 0,

    /// <summary>
    /// Indicates the application is DPI-aware for the primary monitor only.
    /// </summary>
    /// <remarks>Does not support per-monitor DPI. When moved to a monitor with a different DPI, the system
    /// may scale the window bitmap and cause blurring.</remarks>
    SystemAware = 1,

    /// <summary>
    /// Application is per-monitor DPI aware and re-renders when the DPI changes or when moved between monitors so
    /// rendering remains pixel-perfect.
    /// </summary>
    /// <remarks>Supported on Windows 8.1 and later. The application must handle DPI-change notifications (for
    /// example, WM_DPICHANGED) and scale or redraw UI and resources when the DPI changes. Opt in using a per-monitor
    /// DPI-aware manifest or the appropriate DPI-awareness APIs.</remarks>
    PerMonitorAware = 2
}