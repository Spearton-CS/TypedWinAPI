namespace TypedWinAPI.User32;

[Flags]
public enum KeyState : short
{
    None = 0,

    /// <summary>
    /// For GetKeyState: The key is toggled (e.g., Caps Lock is on).
    /// For GetAsyncKeyState: Indicates if the key was pressed since the last call. 
    /// WARNING: Microsoft explicitly states this bit is unreliable in modern Windows for GetAsyncKeyState.
    /// </summary>
    Toggled = 0x0001,

    /// <summary>
    /// The key is currently held down.
    /// </summary>
    Down = unchecked((short)0x8000)
}