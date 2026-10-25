namespace TypedWinAPI.User32;

[Flags]
public enum PeekMessageRemoveFlags : uint
{
    NoRemove = 0x0000,
    Remove = 0x0001,
    NoYield = 0x0002
}