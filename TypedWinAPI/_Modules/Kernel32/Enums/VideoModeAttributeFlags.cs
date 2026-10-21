namespace TypedWinAPI.Kernel32;

[Flags]
public enum VideoModeAttributeFlags : uint
{
    None = 0,
    Color = 0x0001,
    Graphics = 0x0002,
    PaletteDriven = 0x0004,
    ManagedPalette = 0x0008,
    Interlaced = 0x0010,
    MacrovisionCompliant = 0x0020,
    PortraitInitialized = 0x0040
}