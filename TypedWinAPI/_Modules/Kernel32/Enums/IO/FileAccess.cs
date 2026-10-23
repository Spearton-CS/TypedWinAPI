namespace TypedWinAPI.Kernel32;

[Flags]
public enum FileAccess : uint
{
    ReadData = 0x0001,
    WriteData = 0x0002,
    AppendData = 0x0004,
    ReadEa = 0x0008,
    WriteEa = 0x0010,
    Execute = 0x0020,
    ReadAttributes = 0x0080,
    WriteAttributes = 0x0100,
    GenericRead = 0x80000000,
    GenericWrite = 0x40000000,
    GenericExecute = 0x20000000,
    GenericAll = 0x10000000
}
