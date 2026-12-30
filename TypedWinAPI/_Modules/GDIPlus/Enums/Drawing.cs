namespace TypedWinAPI.GDIPlus;

/// <summary>
/// WinAPI: Gdiplus::GpCombineMode
/// </summary>
public enum GpCombineMode : int
{
    /// <summary> Overwrites the existing region. WinAPI: CombineModeReplace </summary>
    Replace = 0,
    /// <summary> WinAPI: CombineModeIntersect </summary>
    Intersect = 1,
    /// <summary> WinAPI: CombineModeUnion </summary>
    Union = 2,
    /// <summary> WinAPI: CombineModeXor </summary>
    Xor = 3,
    /// <summary> WinAPI: CombineModeExclude </summary>
    Exclude = 4,
    /// <summary> WinAPI: CombineModeComplement </summary>
    Complement = 5
}

/// <summary>
/// WinAPI: GpWrapMode (Gdiplus::GpWrapMode)
/// </summary>
public enum GpWrapMode : int
{
    /// <summary> WinAPI: WrapModeTile </summary>
    Tile = 0,
    /// <summary> WinAPI: WrapModeTileFlipX </summary>
    TileFlipX = 1,
    /// <summary> WinAPI: WrapModeTileFlipY </summary>
    TileFlipY = 2,
    /// <summary> WinAPI: WrapModeTileFlipXY </summary>
    TileFlipXY = 3,
    /// <summary> WinAPI: WrapModeClamp </summary>
    Clamp = 4
}

/// <summary>
/// Groups magic consts (WinAPI: GpPixelFormat*).
/// </summary>
public enum GpPixelFormat : int
{
    /// <summary> WinAPI: PixelFormatUndefined </summary>
    Undefined = 0,
    /// <summary> Alias for Undefined. WinAPI: PixelFormatDontCare </summary>
    DontCare = 0,

    // Flag masks
    /// <summary> Pixel data contains color-indexed values. WinAPI: PixelFormatIndexed </summary>
    Indexed = 0x00010000,
    /// <summary> Pixel format is supported by GDI. WinAPI: PixelFormatGDI </summary>
    Gdi = 0x00020000,
    /// <summary> Pixel data contains alpha values that are not premultiplied. WinAPI: PixelFormatAlpha </summary>
    Alpha = 0x00040000,
    /// <summary> Pixel data contains premultiplied alpha values. WinAPI: PixelFormatPAlpha </summary>
    PremultipliedAlpha = 0x00080000,
    /// <summary> Reserved for 16 bits per channel. WinAPI: PixelFormatExtended </summary>
    Extended = 0x00100000,
    /// <summary> WinAPI: PixelFormatCanonical </summary>
    Canonical = 0x00200000,

    // Concrete formats
    /// <summary> WinAPI: PixelFormat1bppIndexed </summary>
    Format1bppIndexed = 0x00030101,
    /// <summary> WinAPI: PixelFormat4bppIndexed </summary>
    Format4bppIndexed = 0x00030402,
    /// <summary> WinAPI: PixelFormat8bppIndexed </summary>
    Format8bppIndexed = 0x00030803,
    /// <summary> WinAPI: PixelFormat16bppGrayScale </summary>
    Format16bppGrayScale = 0x00101004,
    /// <summary> WinAPI: PixelFormat16bppRGB555 </summary>
    Format16bppRgb555 = 0x00021005,
    /// <summary> WinAPI: PixelFormat16bppRGB565 </summary>
    Format16bppRgb565 = 0x00021006,
    /// <summary> WinAPI: PixelFormat16bppARGB1555 </summary>
    Format16bppArgb1555 = 0x00061007,
    /// <summary> WinAPI: PixelFormat24bppRGB </summary>
    Format24bppRgb = 0x00021808,
    /// <summary> WinAPI: PixelFormat32bppRGB </summary>
    Format32bppRgb = 0x00022009,
    /// <summary> WinAPI: PixelFormat32bppARGB </summary>
    Format32bppArgb = 0x0026200A,
    /// <summary> WinAPI: PixelFormat32bppPARGB </summary>
    Format32bppPArgb = 0x000E200B,
    /// <summary> WinAPI: PixelFormat48bppRGB </summary>
    Format48bppRgb = 0x0010300C,
    /// <summary> WinAPI: PixelFormat64bppARGB </summary>
    Format64bppArgb = 0x0034400D,
    /// <summary> WinAPI: PixelFormat64bppPARGB </summary>
    Format64bppPArgb = 0x001C400E,
    /// <summary> WinAPI: PixelFormat32bppCMYK </summary>
    Format32bppCmyk = 0x0000200F,

    /// <summary> Maximum index value for this enumeration. WinAPI: PixelFormatMax </summary>
    Max = 16
}

/// <summary>
/// WinAPI: GpFillMode (Gdiplus::GpFillMode)
/// </summary>
public enum GpFillMode : int
{
    /// <summary> Specifies the alternate fill mode. WinAPI: FillModeAlternate </summary>
    Alternate = 0,
    /// <summary> Specifies the winding fill mode. WinAPI: FillModeWinding </summary>
    Winding = 1
}