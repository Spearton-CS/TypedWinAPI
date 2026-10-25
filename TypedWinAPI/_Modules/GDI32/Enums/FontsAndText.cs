namespace TypedWinAPI.GDI32;

public enum FontCharSet : byte
{
    Ansi = 0,
    Default = 1,
    Symbol = 2,
    ShiftJis = 128,
    Hangeul = 129,
    Hangul = 129,
    GB2312 = 134,
    ChineseBig5 = 136,
    OEM = 255,
    Russian = 204,
    Greek = 161,
    Turkish = 162,
    Vietnamese = 163,
    Hebrew = 177,
    Arabic = 178,
    Baltic = 186
}


/// <summary> Specifies the text alignment flags (TA_*). </summary>
[Flags]
public enum TextAlignFlags : uint
{
    NoUpdateCP = 0,
    UpdateCP = 1,
    Left = 0,
    Right = 2,
    Center = 6,
    Top = 0,
    Bottom = 8,
    Baseline = 24,
    RtlReading = 256
}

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

public enum FontQuality : byte
{
    Default = 0,
    Draft = 1,
    Proof = 2,
    NonAntialiased = 3,
    Antialiased = 4,
    ClearType = 5,
    ClearTypeNatural = 6
}

[Flags]
public enum FontPitchAndFamily : byte
{
    // Pitch
    DefaultPitch = 0,
    FixedPitch = 1,
    VariablePitch = 2,

    // Families
    DontCare = 0 << 4,
    Roman = 1 << 4,
    Swiss = 2 << 4,
    Modern = 3 << 4,
    Script = 4 << 4,
    Decorative = 5 << 4
}

public enum FontOutputPrecision : byte
{
    Default = 0,
    String = 1,
    Character = 2,
    Stroke = 3,
    TrueType = 4,
    Device = 5,
    Raster = 6,
    TrueTypeOnly = 7,
    Outline = 8,
    ScreenOutline = 9,
    PostScriptOnly = 10
}

[Flags]
public enum FontClipPrecision : byte
{
    Default = 0,
    Character = 1,
    Stroke = 2,
    Mask = 15,
    LeftHandAngles = 16,
    TT_Always = 32,
    DFA_Disable = 64,
    Embedded = 128
}

/// <summary>
/// Specifies the weight of the font in the range 0 through 1000 (FW_*).
/// </summary>
public enum FontWeight : int
{
    /// <summary> Default weight. </summary>
    DontCare = 0,
    /// <summary> Thin weight (100). </summary>
    Thin = 100,
    /// <summary> Extra-light weight (200). </summary>
    ExtraLight = 200,
    /// <summary> Alias for ExtraLight. </summary>
    UltraLight = 200,
    /// <summary> Light weight (300). </summary>
    Light = 300,
    /// <summary> Normal weight (400). </summary>
    Normal = 400,
    /// <summary> Alias for Normal. </summary>
    Regular = 400,
    /// <summary> Medium weight (500). </summary>
    Medium = 500,
    /// <summary> Semi-bold weight (600). </summary>
    SemiBold = 600,
    /// <summary> Alias for SemiBold. </summary>
    DemiBold = 600,
    /// <summary> Bold weight (700). </summary>
    Bold = 700,
    /// <summary> Extra-bold weight (800). </summary>
    ExtraBold = 800,
    /// <summary> Alias for ExtraBold. </summary>
    UltraBold = 800,
    /// <summary> Heavy weight (900). </summary>
    Heavy = 900,
    /// <summary> Alias for Heavy. </summary>
    Black = 900
}