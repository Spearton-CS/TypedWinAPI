namespace TypedWinAPI.Kernel32;

/// <summary>
/// Control codes for video drivers (IOCTL_VIDEO_*).
/// </summary>
public enum VideoControlCode : uint
{
    /// <summary> Sets the display mode of the video adapter. </summary>
    SetDisplayMode = 0x00230414,
    /// <summary> Queries the current display parameters of the video adapter. </summary>
    QueryDisplayParameters = 0x00230460,
    /// <summary> Retrieves the number of available video modes. </summary>
    QueryNumAvailModes = 0x00230400,
    /// <summary> Retrieves information about all available video modes. </summary>
    QueryAvailModes = 0x00230404,
    /// <summary> Retrieves the current display mode. </summary>
    QueryCurrentMode = 0x0023040C,
    /// <summary> Resets the device to its default state. </summary>
    ResetDevice = 0x00230410
}