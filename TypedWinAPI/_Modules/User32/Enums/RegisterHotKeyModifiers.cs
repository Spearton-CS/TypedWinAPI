namespace TypedWinAPI.User32;

/// <summary>
/// Modifiers used with the RegisterHotKey function (MOD_*).
/// </summary>
[Flags]
public enum RegisterHotKeyModifiers : uint
{
    None = 0x0000,
    Alt = 0x0001,      // MOD_ALT
    Control = 0x0002,  // MOD_CONTROL
    Shift = 0x0004,    // MOD_SHIFT
    Win = 0x0008,      // MOD_WIN
    NoRepeat = 0x4000  // MOD_NOREPEAT
}