namespace TypedWinAPI.GDI32;

/// <summary>
/// Groups magic consts (WinAPI: SetBkMode / GetBkMode).
/// </summary>
public enum BackgroundMode : int
{
    /// <summary> WinAPI: TRANSPARENT </summary>
    Transparent = 1,
    /// <summary> WinAPI: OPAQUE </summary>
    Opaque = 2
}