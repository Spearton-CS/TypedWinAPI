namespace TypedWinAPI.Kernel32;

/// <summary>
/// Action to take on a file or device that exists or does not exist (WinAPI: CREATE_* / OPEN_* / TRUNCATE_*).
/// </summary>
public enum CreationDisposition : uint
{
    /// <summary> WinAPI: CREATE_NEW </summary>
    CreateNew = 1,
    /// <summary> WinAPI: CREATE_ALWAYS </summary>
    CreateAlways = 2,
    /// <summary> WinAPI: OPEN_EXISTING </summary>
    OpenExisting = 3,
    /// <summary> WinAPI: OPEN_ALWAYS </summary>
    OpenAlways = 4,
    /// <summary> WinAPI: TRUNCATE_EXISTING </summary>
    TruncateExisting = 5
}

/// <summary>
/// Starting point for the file pointer move (WinAPI: FILE_BEGIN / FILE_CURRENT / FILE_END).
/// </summary>
public enum SeekOrigin : uint
{
    /// <summary> WinAPI: FILE_BEGIN </summary>
    Begin = 0,
    /// <summary> WinAPI: FILE_CURRENT </summary>
    Current = 1,
    /// <summary> WinAPI: FILE_END </summary>
    End = 2
}

/// <summary>
/// Sharing mode for a file or device (WinAPI: FILE_SHARE_*).
/// </summary>
[Flags]
public enum FileShare : uint
{
    None = 0x00000000,
    /// <summary> WinAPI: FILE_SHARE_READ </summary>
    Read = 0x00000001,
    /// <summary> WinAPI: FILE_SHARE_WRITE </summary>
    Write = 0x00000002,
    /// <summary> WinAPI: FILE_SHARE_DELETE </summary>
    Delete = 0x00000004,
    ReadWrite = Read | Write,
    All = Read | Write | Delete
}

/// <summary>
/// File attributes and creation flags (WinAPI: FILE_ATTRIBUTE_* / FILE_FLAG_*).
/// </summary>
[Flags]
public enum FileAttributes : uint
{
    None = 0x00000000,

    // Attributes (FILE_ATTRIBUTE_*)
    /// <summary> WinAPI: FILE_ATTRIBUTE_READONLY </summary>
    ReadOnly = 0x00000001,
    /// <summary> WinAPI: FILE_ATTRIBUTE_HIDDEN </summary>
    Hidden = 0x00000002,
    /// <summary> WinAPI: FILE_ATTRIBUTE_SYSTEM </summary>
    System = 0x00000004,
    /// <summary> WinAPI: FILE_ATTRIBUTE_DIRECTORY </summary>
    Directory = 0x00000010,
    /// <summary> WinAPI: FILE_ATTRIBUTE_ARCHIVE </summary>
    Archive = 0x00000020,
    /// <summary> WinAPI: FILE_ATTRIBUTE_DEVICE </summary>
    Device = 0x00000040,
    /// <summary> WinAPI: FILE_ATTRIBUTE_NORMAL </summary>
    Normal = 0x00000080,
    /// <summary> WinAPI: FILE_ATTRIBUTE_TEMPORARY </summary>
    Temporary = 0x00000100,
    /// <summary> WinAPI: FILE_ATTRIBUTE_SPARSE_FILE </summary>
    SparseFile = 0x00000200,
    /// <summary> WinAPI: FILE_ATTRIBUTE_REPARSE_POINT </summary>
    ReparsePoint = 0x00000400,
    /// <summary> WinAPI: FILE_ATTRIBUTE_COMPRESSED </summary>
    Compressed = 0x00000800,
    /// <summary> WinAPI: FILE_ATTRIBUTE_OFFLINE </summary>
    Offline = 0x00001000,
    /// <summary> WinAPI: FILE_ATTRIBUTE_NOT_CONTENT_INDEXED </summary>
    NotContentIndexed = 0x00002000,
    /// <summary> WinAPI: FILE_ATTRIBUTE_ENCRYPTED </summary>
    Encrypted = 0x00004000,
    /// <summary> WinAPI: FILE_ATTRIBUTE_INTEGRITY_STREAM </summary>
    IntegrityStream = 0x00008000,
    /// <summary> WinAPI: FILE_ATTRIBUTE_VIRTUAL </summary>
    Virtual = 0x00010000,
    /// <summary> WinAPI: FILE_ATTRIBUTE_NO_SCRUB_DATA </summary>
    NoScrubData = 0x00020000,
    /// <summary> WinAPI: FILE_ATTRIBUTE_RECALL_ON_OPEN </summary>
    RecallOnOpen = 0x00040000,
    /// <summary> WinAPI: FILE_ATTRIBUTE_PINNED </summary>
    Pinned = 0x00080000,
    /// <summary> WinAPI: FILE_ATTRIBUTE_UNPINNED </summary>
    Unpinned = 0x00100000,
    /// <summary> WinAPI: FILE_ATTRIBUTE_RECALL_ON_DATA_ACCESS </summary>
    RecallOnDataAccess = 0x00400000,

    // Flags (FILE_FLAG_*)
    /// <summary> WinAPI: FILE_FLAG_FIRST_PIPE_INSTANCE </summary>
    FirstPipeInstance = 0x00080000,
    /// <summary> WinAPI: FILE_FLAG_OPEN_NO_RECALL </summary>
    OpenNoRecall = 0x00100000,
    /// <summary> WinAPI: FILE_FLAG_OPEN_REPARSE_POINT </summary>
    OpenReparsePoint = 0x00200000,
    /// <summary> WinAPI: FILE_FLAG_SESSION_AWARE </summary>
    SessionAware = 0x00800000,
    /// <summary> WinAPI: FILE_FLAG_POSIX_SEMANTICS </summary>
    PosixSemantics = 0x01000000,
    /// <summary> WinAPI: FILE_FLAG_BACKUP_SEMANTICS </summary>
    BackupSemantics = 0x02000000,
    /// <summary> WinAPI: FILE_FLAG_DELETE_ON_CLOSE </summary>
    DeleteOnClose = 0x04000000,
    /// <summary> WinAPI: FILE_FLAG_SEQUENTIAL_SCAN </summary>
    SequentialScan = 0x08000000,
    /// <summary> WinAPI: FILE_FLAG_RANDOM_ACCESS </summary>
    RandomAccess = 0x10000000,
    /// <summary> WinAPI: FILE_FLAG_NO_BUFFERING </summary>
    NoBuffering = 0x20000000,
    /// <summary> WinAPI: FILE_FLAG_OVERLAPPED </summary>
    Overlapped = 0x40000000,
    /// <summary> WinAPI: FILE_FLAG_WRITE_THROUGH </summary>
    WriteThrough = 0x80000000,

    /// <summary> Return value of GetFileAttributesW on failure. WinAPI: INVALID_FILE_ATTRIBUTES </summary>
    Invalid = 0xFFFFFFFF
}

/// <summary>
/// File and generic access rights (WinAPI: FILE_* / GENERIC_* / STANDARD_RIGHTS_*).
/// </summary>
[Flags]
public enum FileAccess : uint
{
    None = 0x00000000,

    // File-specific rights
    /// <summary> WinAPI: FILE_READ_DATA / FILE_LIST_DIRECTORY </summary>
    ReadData = 0x0001,
    /// <summary> WinAPI: FILE_WRITE_DATA / FILE_ADD_FILE </summary>
    WriteData = 0x0002,
    /// <summary> WinAPI: FILE_APPEND_DATA / FILE_ADD_SUBDIRECTORY </summary>
    AppendData = 0x0004,
    /// <summary> WinAPI: FILE_READ_EA </summary>
    ReadEa = 0x0008,
    /// <summary> WinAPI: FILE_WRITE_EA </summary>
    WriteEa = 0x0010,
    /// <summary> WinAPI: FILE_EXECUTE / FILE_TRAVERSE </summary>
    Execute = 0x0020,
    /// <summary> WinAPI: FILE_DELETE_CHILD </summary>
    DeleteChild = 0x0040,
    /// <summary> WinAPI: FILE_READ_ATTRIBUTES </summary>
    ReadAttributes = 0x0080,
    /// <summary> WinAPI: FILE_WRITE_ATTRIBUTES </summary>
    WriteAttributes = 0x0100,

    // Standard rights
    /// <summary> WinAPI: DELETE </summary>
    Delete = 0x00010000,
    /// <summary> WinAPI: READ_CONTROL </summary>
    ReadControl = 0x00020000,
    /// <summary> WinAPI: WRITE_DAC </summary>
    WriteDac = 0x00040000,
    /// <summary> WinAPI: WRITE_OWNER </summary>
    WriteOwner = 0x00080000,
    /// <summary> WinAPI: SYNCHRONIZE </summary>
    Synchronize = 0x00100000,
    /// <summary> WinAPI: FILE_ALL_ACCESS </summary>
    AllAccess = 0x001F01FF,

    // Generic rights
    /// <summary> WinAPI: GENERIC_ALL </summary>
    GenericAll = 0x10000000,
    /// <summary> WinAPI: GENERIC_EXECUTE </summary>
    GenericExecute = 0x20000000,
    /// <summary> WinAPI: GENERIC_WRITE </summary>
    GenericWrite = 0x40000000,
    /// <summary> WinAPI: GENERIC_READ </summary>
    GenericRead = 0x80000000
}