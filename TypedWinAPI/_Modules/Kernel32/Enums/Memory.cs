namespace TypedWinAPI.Kernel32;

[Flags]
public enum AllocationType : uint
{
    Commit = 0x00001000,
    Reserve = 0x00002000,
    Reset = 0x00080000,
    TopDown = 0x00100000,
    Physical = 0x00400000,
    ResetUndo = 0x1000000,
    LargePages = 0x20000000
}

[Flags]
public enum MemoryType : uint
{
    Private = 0x20000,
    Mapped = 0x40000,
    Image = 0x1000000
}

[Flags]
public enum MemoryState : uint
{
    Commit = 0x1000,
    Reserve = 0x2000,
    Free = 0x10000
}

[Flags]
public enum MemoryProtection : uint
{
    NoAccess = 0x01,
    ReadOnly = 0x02,
    ReadWrite = 0x04,
    WriteCopy = 0x08,
    Execute = 0x10,
    ExecuteRead = 0x20,
    ExecuteReadWrite = 0x40,
    ExecuteWriteCopy = 0x80,
    Guard = 0x100,
    NoCache = 0x200,
    WriteCombine = 0x400
}

[Flags]
public enum FreeType : uint
{
    Decommit = 0x00004000,
    Release = 0x00008000
}

/// <summary>
/// Options that control the behavior of <see cref="Kernel32.HeapAlloc"/>.
/// </summary>
[Flags]
public enum HeapAllocFlags : uint
{
    /// <summary>
    /// No special allocation options; uses default heap behavior.
    /// </summary>
    None = 0x00000000,

    /// <summary>
    /// Disables serialized access for this allocation. Not thread-safe, but avoids synchronization overhead.
    /// </summary>
    NoSerialize = 0x00000001,

    /// <summary>
    /// Raises a structured exception (SEH) instead of returning <see langword="null"/> if the allocation fails.
    /// </summary>
    GenerateExceptions = 0x00000004,

    /// <summary>
    /// Initializes the allocated memory block to zero.
    /// </summary>
    ZeroMemory = 0x00000008
}

/// <summary>
/// Options that control the behavior of <see cref="Kernel32.HeapFree"/>.
/// </summary>
[Flags]
public enum HeapFreeFlags : uint
{
    /// <summary>
    /// No special deallocation options; uses default heap behavior.
    /// </summary>
    None = 0x00000000,

    /// <summary>
    /// Disables serialized access for this deallocation. Not thread-safe, but avoids synchronization overhead.
    /// </summary>
    NoSerialize = 0x00000001
}