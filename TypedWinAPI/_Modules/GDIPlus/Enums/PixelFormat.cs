namespace TypedWinAPI.GDIPlus;

public enum PixelFormat : int
{
    Indexed = 0x00010000,
    Gdi = 0x00020000,
    Alpha = 0x00040000,
    PAlpha = 0x00080000,
    Extended = 0x00100000,
    Canonical = 0x00200000,

    Undefined = 0,
    DontCare = 0,

    Format1bppIndexed = 0x00030101,
    Format4bppIndexed = 0x00030204,
    Format8bppIndexed = 0x00030308,
    Format16bppGrayScale = 0x00104004,
    Format16bppRGB555 = 0x00025005,
    Format16bppRGB565 = 0x00025006,
    Format16bppARGB1555 = 0x00065007,
    Format24bppRGB = 0x00021808,
    Format32bppRGB = 0x00022009,
    Format32bppARGB = 0x0026200A,
    Format32bppPARGB = 0x000E200B,
    Format48bppRGB = 0x0010300C,
    Format64bppARGB = 0x0034400D,
    Format64bppPARGB = 0x001C400E,
    Format32bppCMYK = 0x0000200F,
    Max = 16
}