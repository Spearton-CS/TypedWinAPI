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