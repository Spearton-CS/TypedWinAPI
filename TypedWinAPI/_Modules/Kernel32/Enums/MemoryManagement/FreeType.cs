namespace TypedWinAPI.Kernel32;

[Flags]
public enum FreeType : uint
{
    Decommit = 0x00004000,
    Release = 0x00008000
}