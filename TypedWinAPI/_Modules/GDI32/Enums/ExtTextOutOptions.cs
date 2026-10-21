namespace TypedWinAPI.GDI32;

/// <summary> Specifies how the background is treated for ExtTextOut (ETO_*). </summary>
[Flags]
public enum ExtTextOutOptions : uint
{
    None = 0,
    Opaque = 0x0002,
    Clipped = 0x0004,
    GlyphIndex = 0x0010,
    RtlReading = 0x0080,
    NumericsLocal = 0x0400,
    NumericsLatin = 0x0800,
    IgnoredLanguage = 0x1000,
    Pdy = 0x2000
}
