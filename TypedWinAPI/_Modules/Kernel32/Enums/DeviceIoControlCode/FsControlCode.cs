namespace TypedWinAPI.Kernel32;

/// <summary>
/// Control codes for file system operations (FSCTL_*).
/// </summary>
public enum FsControlCode : uint
{
    /// <summary> Locks a volume. </summary>
    LockVolume = 0x00090018,
    /// <summary> Unlocks a volume. </summary>
    UnlockVolume = 0x0009001C,
    /// <summary> Dismounts a volume regardless of open handles. </summary>
    DismountVolume = 0x00090020,
    /// <summary> Determines whether the specified volume is mounted. </summary>
    IsVolumeMounted = 0x00090028,
    /// <summary> Determines whether the specified volume is dirty. </summary>
    IsVolumeDirty = 0x00090078,
    /// <summary> Retrieves information about the specified file system volume. </summary>
    GetVolumeData = 0x00090064,
    /// <summary> Retrieves a bitmap of occupied and available clusters on a volume. </summary>
    GetVolumeBitmap = 0x0009006F,
    /// <summary> Retrieves a physical cluster map for a file. </summary>
    GetRetrievalPointers = 0x00090073,
    /// <summary> Moves one or more virtual clusters of a file from one logical cluster to another. </summary>
    MoveFile = 0x00090074,
    /// <summary> Sets the compression state of a file or directory. </summary>
    SetCompression = 0x0009C040,
    /// <summary> Sets the encryption state of a file or directory. </summary>
    SetEncryption = 0x000900D7,
    /// <summary> Marks the specified file as sparse. </summary>
    SetSparse = 0x000900C4,
    /// <summary> Fills a specified range of a file with zeros. </summary>
    SetZeroData = 0x000980C8,
    /// <summary> Scans a file or alternate stream looking for ranges that may contain nonzero data. </summary>
    QueryAllocatedRanges = 0x000940CF,
    /// <summary> Creates an update sequence number (USN) change journal. </summary>
    CreateUsnJournal = 0x000900E7,
    /// <summary> Queries for information about the current update sequence number (USN) change journal. </summary>
    QueryUsnJournal = 0x000900F4,
    /// <summary> Reads the update sequence number (USN) change journal. </summary>
    ReadUsnJournal = 0x000900BB,
    /// <summary> Sets a reparse point on a file or directory. </summary>
    SetReparsePoint = 0x000900A4,
    /// <summary> Retrieves the reparse point data associated with the file or directory. </summary>
    GetReparsePoint = 0x000900A8,
    /// <summary> Deletes a reparse point from the specified file or directory. </summary>
    DeleteReparsePoint = 0x000900AC,
    /// <summary> Signals the file system driver not to perform any I/O boundary checks. </summary>
    AllowExtendedDasdIo = 0x00090083
}