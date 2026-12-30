namespace TypedWinAPI.Kernel32;

/// <summary>
/// Virtual memory allocation type flags (WinAPI: MEM_*).
/// </summary>
[Flags]
public enum AllocationType : uint
{
    /// <summary> WinAPI: MEM_COMMIT </summary>
    Commit = 0x00001000,
    /// <summary> WinAPI: MEM_RESERVE </summary>
    Reserve = 0x00002000,
    /// <summary> WinAPI: MEM_COMMIT | MEM_RESERVE </summary>
    CommitAndReserve = Commit | Reserve,
    /// <summary> WinAPI: MEM_RESET </summary>
    Reset = 0x00080000,
    /// <summary> WinAPI: MEM_TOP_DOWN </summary>
    TopDown = 0x00100000,
    /// <summary> WinAPI: MEM_WRITE_WATCH </summary>
    WriteWatch = 0x00200000,
    /// <summary> WinAPI: MEM_PHYSICAL </summary>
    Physical = 0x00400000,
    /// <summary> WinAPI: MEM_RESET_UNDO </summary>
    ResetUndo = 0x01000000,
    /// <summary> WinAPI: MEM_LARGE_PAGES </summary>
    LargePages = 0x20000000
}

/// <summary>
/// Type of pages in a virtual memory region (WinAPI: MEM_PRIVATE / MEM_MAPPED / MEM_IMAGE).
/// </summary>
[Flags]
public enum MemoryType : uint
{
    /// <summary> WinAPI: MEM_PRIVATE </summary>
    Private = 0x00020000,
    /// <summary> WinAPI: MEM_MAPPED </summary>
    Mapped = 0x00040000,
    /// <summary> WinAPI: MEM_IMAGE </summary>
    Image = 0x01000000
}

/// <summary>
/// State of pages in a virtual memory region (WinAPI: MEM_COMMIT / MEM_RESERVE / MEM_FREE).
/// </summary>
[Flags]
public enum MemoryState : uint
{
    /// <summary> WinAPI: MEM_COMMIT </summary>
    Commit = 0x00001000,
    /// <summary> WinAPI: MEM_RESERVE </summary>
    Reserve = 0x00002000,
    /// <summary> WinAPI: MEM_FREE </summary>
    Free = 0x00010000
}

/// <summary>
/// Memory page protection constants (WinAPI: PAGE_*).
/// </summary>
[Flags]
public enum MemoryProtection : uint
{
    /// <summary> WinAPI: PAGE_NOACCESS </summary>
    NoAccess = 0x01,
    /// <summary> WinAPI: PAGE_READONLY </summary>
    ReadOnly = 0x02,
    /// <summary> WinAPI: PAGE_READWRITE </summary>
    ReadWrite = 0x04,
    /// <summary> WinAPI: PAGE_WRITECOPY </summary>
    WriteCopy = 0x08,
    /// <summary> WinAPI: PAGE_EXECUTE </summary>
    Execute = 0x10,
    /// <summary> WinAPI: PAGE_EXECUTE_READ </summary>
    ExecuteRead = 0x20,
    /// <summary> WinAPI: PAGE_EXECUTE_READWRITE </summary>
    ExecuteReadWrite = 0x40,
    /// <summary> WinAPI: PAGE_EXECUTE_WRITECOPY </summary>
    ExecuteWriteCopy = 0x80,

    // Modifiers
    /// <summary> WinAPI: PAGE_GUARD </summary>
    Guard = 0x100,
    /// <summary> WinAPI: PAGE_NOCACHE </summary>
    NoCache = 0x200,
    /// <summary> WinAPI: PAGE_WRITECOMBINE </summary>
    WriteCombine = 0x400,
    /// <summary> WinAPI: PAGE_TARGETS_INVALID / PAGE_TARGETS_NO_UPDATE </summary>
    TargetsInvalid = 0x40000000
}

/// <summary>
/// Free operation type for VirtualFree (WinAPI: MEM_*).
/// </summary>
[Flags]
public enum FreeType : uint
{
    /// <summary> WinAPI: MEM_COALESCE_PLACEHOLDERS </summary>
    CoalescePlaceholders = 0x00000001,
    /// <summary> WinAPI: MEM_PRESERVE_PLACEHOLDER </summary>
    PreservePlaceholder = 0x00000002,
    /// <summary> WinAPI: MEM_DECOMMIT </summary>
    Decommit = 0x00004000,
    /// <summary> WinAPI: MEM_RELEASE </summary>
    Release = 0x00008000
}

/// <summary>
/// Options that control the behavior of <see cref="Kernel32.HeapAlloc"/> (WinAPI: HEAP_*).
/// </summary>
[Flags]
public enum HeapAllocFlags : uint
{
    None = 0x00000000,
    /// <summary> Disables serialized access for this allocation. WinAPI: HEAP_NO_SERIALIZE </summary>
    NoSerialize = 0x00000001,
    /// <summary> Raises an SEH exception instead of returning null on failure. WinAPI: HEAP_GENERATE_EXCEPTIONS </summary>
    GenerateExceptions = 0x00000004,
    /// <summary> Initializes the allocated memory block to zero. WinAPI: HEAP_ZERO_MEMORY </summary>
    ZeroMemory = 0x00000008
}

/// <summary>
/// Options that control the behavior of <see cref="Kernel32.HeapFree"/> (WinAPI: HEAP_*).
/// </summary>
[Flags]
public enum HeapFreeFlags : uint
{
    None = 0x00000000,
    /// <summary> Disables serialized access for this deallocation. WinAPI: HEAP_NO_SERIALIZE </summary>
    NoSerialize = 0x00000001
}