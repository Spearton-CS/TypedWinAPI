namespace TypedWinAPI.GDI32;

/// <summary>
/// Groups magic consts (WinAPI: BitmapInfoHeader.biBitCount / Bitmap.bmBitsPixel).
/// </summary>
public enum BitDepth : ushort
{
    /// <summary> Bit count is implied by the JPEG or PNG format. </summary>
    Unspecified = 0,
    Indexed1 = 1,
    Indexed4 = 4,
    Indexed8 = 8,
    Rgb16 = 16,
    Rgb24 = 24,
    Argb32 = 32
}

/// <summary>
/// Groups magic consts (WinAPI: BitBlt / StretchBlt raster operation codes).
/// </summary>
[Flags]
public enum TernaryRasterOperations : uint
{
    /// <summary> Direct copy. WinAPI: SRCCOPY </summary>
    SourceCopy = 0x00CC0020,
    /// <summary> Source OR Destination. WinAPI: SRCPAINT </summary>
    SourcePaint = 0x00EE0086,
    /// <summary> Source AND Destination. WinAPI: SRCAND </summary>
    SourceAnd = 0x008800C6,
    /// <summary> Source XOR Destination. WinAPI: SRCINVERT </summary>
    SourceInvert = 0x00660046,
    /// <summary> Source AND (NOT Destination). WinAPI: SRCERASE </summary>
    SourceErase = 0x00440328,
    /// <summary> NOT Source. WinAPI: NOTSRCCOPY </summary>
    NotSourceCopy = 0x00330008,
    /// <summary> NOT (Source OR Destination). WinAPI: NOTSRCERASE </summary>
    NotSourceErase = 0x001100A6,
    /// <summary> Source AND Pattern. WinAPI: MERGECOPY </summary>
    MergeCopy = 0x00C000CA,
    /// <summary> (NOT Source) OR Destination. WinAPI: MERGEPAINT </summary>
    MergePaint = 0x00BB0226,
    /// <summary> Pattern copy. WinAPI: PATCOPY </summary>
    PatternCopy = 0x00F00021,
    /// <summary> (NOT Source) OR Pattern OR Destination. WinAPI: PATPAINT </summary>
    PatternPaint = 0x00FB0A09,
    /// <summary> Pattern XOR Destination. WinAPI: PATINVERT </summary>
    PatternInvert = 0x005A0049,
    /// <summary> NOT Destination. WinAPI: DSTINVERT </summary>
    DestinationInvert = 0x00550009,
    /// <summary> Fill with palette index 0 (black). WinAPI: BLACKNESS </summary>
    Blackness = 0x00000042,
    /// <summary> Fill with palette index 1 (white). WinAPI: WHITENESS </summary>
    Whiteness = 0x00FF0062,

    /// <summary> Includes layered windows in the resulting image. WinAPI: CAPTUREBLT </summary>
    CaptureBlt = 0x40000000,
    /// <summary> Prevents the bitmap from being mirrored. WinAPI: NOMIRRORBITMAP </summary>
    NoMirrorBitmap = 0x80000000
}

/// <summary>
/// Groups magic consts (WinAPI: SetStretchBltMode / STRETCH_*).
/// </summary>
public enum BitmapStretchMode : int
{
    /// <summary> WinAPI: BLACKONWHITE </summary>
    BlackOnWhite = 1,
    /// <summary> Alias for BlackOnWhite. WinAPI: STRETCH_ANDSCANS </summary>
    AndScans = 1,
    /// <summary> WinAPI: WHITEONBLACK </summary>
    WhiteOnBlack = 2,
    /// <summary> Alias for WhiteOnBlack. WinAPI: STRETCH_ORSCANS </summary>
    OrScans = 2,
    /// <summary> WinAPI: COLORONCOLOR </summary>
    ColorOnColor = 3,
    /// <summary> Alias for ColorOnColor. WinAPI: STRETCH_DELETESCANS </summary>
    DeleteScans = 3,
    /// <summary> WinAPI: HALFTONE / STRETCH_HALFTONE </summary>
    Halftone = 4
}

/// <summary>
/// Groups magic consts (WinAPI: DIB_*).
/// </summary>
public enum DibColorUsage : uint
{
    /// <summary> WinAPI: DIB_RGB_COLORS </summary>
    RgbColors = 0,
    /// <summary> WinAPI: DIB_PAL_COLORS </summary>
    PaletteColors = 1
}

/// <summary>
/// Groups magic consts (WinAPI: BI_*).
/// </summary>
public enum BitmapCompression : uint
{
    /// <summary> WinAPI: BI_RGB </summary>
    Rgb = 0,
    /// <summary> WinAPI: BI_RLE8 </summary>
    Rle8 = 1,
    /// <summary> WinAPI: BI_RLE4 </summary>
    Rle4 = 2,
    /// <summary> WinAPI: BI_BITFIELDS </summary>
    Bitfields = 3,
    /// <summary> WinAPI: BI_JPEG </summary>
    Jpeg = 4,
    /// <summary> WinAPI: BI_PNG </summary>
    Png = 5,
    /// <summary> WinAPI: BI_CMYK </summary>
    Cmyk = 11,
    /// <summary> WinAPI: BI_CMYKRLE8 </summary>
    CmykRle8 = 12,
    /// <summary> WinAPI: BI_CMYKRLE4 </summary>
    CmykRle4 = 13
}