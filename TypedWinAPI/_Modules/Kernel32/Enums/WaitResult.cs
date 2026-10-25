namespace TypedWinAPI.Kernel32;

public enum WaitResult : uint
{
    Object0 = 0x00000000,
    Abandoned = 0x00000080,
    Abandoned0 = 0x00000080, // Base for multiple abandoned
    Timeout = 0x00000102,
    Failed = 0xFFFFFFFF
}