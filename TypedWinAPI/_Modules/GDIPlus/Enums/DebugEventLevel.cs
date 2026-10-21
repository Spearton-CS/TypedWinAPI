namespace TypedWinAPI.GDIPlus;

/// <summary>
/// Specifies the level of debug events to be reported.
/// </summary>
public enum DebugEventLevel : int
{
    /// <summary> Report only fatal errors. </summary>
    Fatal = 0,

    /// <summary> Report warnings and fatal errors. </summary>
    Warning = 1
}