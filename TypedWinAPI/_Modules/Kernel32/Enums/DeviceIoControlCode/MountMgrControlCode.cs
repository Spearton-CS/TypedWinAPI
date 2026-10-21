namespace TypedWinAPI.Kernel32;

/// <summary>
/// Control codes for Mount Manager operations (IOCTL_MOUNTMGR_*).
/// </summary>
public enum MountMgrControlCode : uint
{
    /// <summary> Creates a new point for the specified volume. </summary>
    CreatePoint = 0x006D0000,
    /// <summary> Deletes a specific point for a volume. </summary>
    DeletePoint = 0x006D0004,
    /// <summary> Queries mount points for a volume. </summary>
    QueryPoints = 0x006D0008,
    /// <summary> Deletes points without sending notifications. </summary>
    DeletePointsDbOnly = 0x006D000C,
    /// <summary> Identifies the next drive letter that can be used. </summary>
    NextDriveLetter = 0x006D0010,
    /// <summary> Automatically mounts new volumes. </summary>
    AutoMount = 0x006D0014,
    /// <summary> Checks if the automount feature is enabled. </summary>
    QueryAutoMount = 0x006D003C,
    /// <summary> Sets the automount state for the system. </summary>
    SetAutoMount = 0x006D0040
}