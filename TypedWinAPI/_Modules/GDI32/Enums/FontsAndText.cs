namespace TypedWinAPI.GDI32;

/// <summary>
/// Groups magic consts (WinAPI: *_CHARSET).
/// </summary>
public enum FontCharacterSet : byte
{
    /// <summary> WinAPI: ANSI_CHARSET </summary>
    Ansi = 0,
    /// <summary> WinAPI: DEFAULT_CHARSET </summary>
    Default = 1,
    /// <summary> WinAPI: SYMBOL_CHARSET </summary>
    Symbol = 2,
    /// <summary> WinAPI: MAC_CHARSET </summary>
    Mac = 77,
    /// <summary> WinAPI: SHIFTJIS_CHARSET </summary>
    ShiftJis = 128,
    /// <summary> WinAPI: HANGEUL_CHARSET </summary>
    Hangeul = 129,
    /// <summary> Alias for Hangeul. WinAPI: HANGUL_CHARSET </summary>
    Hangul = 129,
    /// <summary> WinAPI: JOHAB_CHARSET </summary>
    Johab = 130,
    /// <summary> WinAPI: GB2312_CHARSET </summary>
    Gb2312 = 134,
    /// <summary> WinAPI: CHINESEBIG5_CHARSET </summary>
    ChineseBig5 = 136,
    /// <summary> WinAPI: GREEK_CHARSET </summary>
    Greek = 161,
    /// <summary> WinAPI: TURKISH_CHARSET </summary>
    Turkish = 162,
    /// <summary> WinAPI: VIETNAMESE_CHARSET </summary>
    Vietnamese = 163,
    /// <summary> WinAPI: HEBREW_CHARSET </summary>
    Hebrew = 177,
    /// <summary> WinAPI: ARABIC_CHARSET </summary>
    Arabic = 178,
    /// <summary> WinAPI: BALTIC_CHARSET </summary>
    Baltic = 186,
    /// <summary> WinAPI: RUSSIAN_CHARSET </summary>
    Russian = 204,
    /// <summary> WinAPI: THAI_CHARSET </summary>
    Thai = 222,
    /// <summary> WinAPI: EASTEUROPE_CHARSET </summary>
    EastEurope = 238,
    /// <summary> WinAPI: OEM_CHARSET </summary>
    Oem = 255
}

/// <summary>
/// Groups magic consts (WinAPI: TA_* / VTA_*).
/// </summary>
[Flags]
public enum TextAlignmentFlags : uint
{
    /// <summary> WinAPI: TA_NOUPDATECP </summary>
    NoUpdateCurrentPosition = 0,
    /// <summary> WinAPI: TA_UPDATECP </summary>
    UpdateCurrentPosition = 1,
    /// <summary> WinAPI: TA_LEFT </summary>
    Left = 0,
    /// <summary> WinAPI: TA_RIGHT </summary>
    Right = 2,
    /// <summary> WinAPI: TA_CENTER </summary>
    Center = 6,
    /// <summary> WinAPI: TA_TOP </summary>
    Top = 0,
    /// <summary> WinAPI: TA_BOTTOM </summary>
    Bottom = 8,
    /// <summary> WinAPI: TA_BASELINE </summary>
    Baseline = 24,
    /// <summary> WinAPI: TA_RTLREADING </summary>
    RightToLeftReading = 256,
    /// <summary> WinAPI: TA_MASK </summary>
    Mask = Baseline | Center | UpdateCurrentPosition | RightToLeftReading,

    // Vertical text aliases
    /// <summary> WinAPI: VTA_BASELINE </summary>
    VerticalBaseline = Baseline,
    /// <summary> WinAPI: VTA_LEFT </summary>
    VerticalLeft = Bottom,
    /// <summary> WinAPI: VTA_RIGHT </summary>
    VerticalRight = Top,
    /// <summary> WinAPI: VTA_CENTER </summary>
    VerticalCenter = Center,
    /// <summary> WinAPI: VTA_BOTTOM </summary>
    VerticalBottom = Right,
    /// <summary> WinAPI: VTA_TOP </summary>
    VerticalTop = Left
}

/// <summary>
/// Groups magic consts (WinAPI: ETO_*).
/// </summary>
[Flags]
public enum ExtendedTextOutOptions : uint
{
    None = 0,
    /// <summary> WinAPI: ETO_OPAQUE </summary>
    Opaque = 0x0002,
    /// <summary> WinAPI: ETO_CLIPPED </summary>
    Clipped = 0x0004,
    /// <summary> WinAPI: ETO_GLYPH_INDEX </summary>
    GlyphIndex = 0x0010,
    /// <summary> WinAPI: ETO_RTLREADING </summary>
    RightToLeftReading = 0x0080,
    /// <summary> WinAPI: ETO_NUMERICSLOCAL </summary>
    NumericsLocal = 0x0400,
    /// <summary> WinAPI: ETO_NUMERICSLATIN </summary>
    NumericsLatin = 0x0800,
    /// <summary> WinAPI: ETO_IGNORELANGUAGE </summary>
    IgnoreLanguage = 0x1000,
    /// <summary> Spacing array contains pairs of (dx, dy) values. WinAPI: ETO_PDY </summary>
    PairDeltaY = 0x2000
}

/// <summary>
/// Groups magic consts (WinAPI: *_QUALITY).
/// </summary>
public enum FontQuality : byte
{
    /// <summary> WinAPI: DEFAULT_QUALITY </summary>
    Default = 0,
    /// <summary> WinAPI: DRAFT_QUALITY </summary>
    Draft = 1,
    /// <summary> WinAPI: PROOF_QUALITY </summary>
    Proof = 2,
    /// <summary> WinAPI: NONANTIALIASED_QUALITY </summary>
    NonAntialiased = 3,
    /// <summary> WinAPI: ANTIALIASED_QUALITY </summary>
    Antialiased = 4,
    /// <summary> WinAPI: CLEARTYPE_QUALITY </summary>
    ClearType = 5,
    /// <summary> WinAPI: CLEARTYPE_NATURAL_QUALITY </summary>
    ClearTypeNatural = 6
}

/// <summary>
/// Groups magic consts (WinAPI: *_PITCH / FF_*).
/// </summary>
[Flags]
public enum FontPitchAndFamily : byte
{
    // Pitch
    /// <summary> WinAPI: DEFAULT_PITCH </summary>
    DefaultPitch = 0,
    /// <summary> WinAPI: FIXED_PITCH </summary>
    FixedPitch = 1,
    /// <summary> WinAPI: VARIABLE_PITCH </summary>
    VariablePitch = 2,
    /// <summary> WinAPI: MONO_FONT </summary>
    MonoFont = 8,

    // Families
    /// <summary> WinAPI: FF_DONTCARE </summary>
    DontCare = 0 << 4,
    /// <summary> WinAPI: FF_ROMAN </summary>
    Roman = 1 << 4,
    /// <summary> WinAPI: FF_SWISS </summary>
    Swiss = 2 << 4,
    /// <summary> WinAPI: FF_MODERN </summary>
    Modern = 3 << 4,
    /// <summary> WinAPI: FF_SCRIPT </summary>
    Script = 4 << 4,
    /// <summary> WinAPI: FF_DECORATIVE </summary>
    Decorative = 5 << 4
}

/// <summary>
/// Groups magic consts (WinAPI: OUT_*_PRECIS).
/// </summary>
public enum FontOutputPrecision : byte
{
    /// <summary> WinAPI: OUT_DEFAULT_PRECIS </summary>
    Default = 0,
    /// <summary> WinAPI: OUT_STRING_PRECIS </summary>
    String = 1,
    /// <summary> WinAPI: OUT_CHARACTER_PRECIS </summary>
    Character = 2,
    /// <summary> WinAPI: OUT_STROKE_PRECIS </summary>
    Stroke = 3,
    /// <summary> WinAPI: OUT_TT_PRECIS </summary>
    TrueType = 4,
    /// <summary> WinAPI: OUT_DEVICE_PRECIS </summary>
    Device = 5,
    /// <summary> WinAPI: OUT_RASTER_PRECIS </summary>
    Raster = 6,
    /// <summary> WinAPI: OUT_TT_ONLY_PRECIS </summary>
    TrueTypeOnly = 7,
    /// <summary> WinAPI: OUT_OUTLINE_PRECIS </summary>
    Outline = 8,
    /// <summary> WinAPI: OUT_SCREEN_OUTLINE_PRECIS </summary>
    ScreenOutline = 9,
    /// <summary> WinAPI: OUT_PS_ONLY_PRECIS </summary>
    PostScriptOnly = 10
}

/// <summary>
/// Groups magic consts (WinAPI: CLIP_*).
/// </summary>
[Flags]
public enum FontClipPrecision : byte
{
    /// <summary> WinAPI: CLIP_DEFAULT_PRECIS </summary>
    Default = 0,
    /// <summary> WinAPI: CLIP_CHARACTER_PRECIS </summary>
    Character = 1,
    /// <summary> WinAPI: CLIP_STROKE_PRECIS </summary>
    Stroke = 2,
    /// <summary> WinAPI: CLIP_MASK </summary>
    Mask = 0x0F,
    /// <summary> WinAPI: CLIP_LH_ANGLES </summary>
    LeftHandAngles = 1 << 4,
    /// <summary> WinAPI: CLIP_TT_ALWAYS </summary>
    TrueTypeAlways = 2 << 4,
    /// <summary> WinAPI: CLIP_DFA_DISABLE </summary>
    DisableFontAssociation = 4 << 4,
    /// <summary> Alias for DisableFontAssociation. WinAPI: CLIP_DFA_OVERRIDE </summary>
    OverrideFontAssociation = 4 << 4,
    /// <summary> WinAPI: CLIP_EMBEDDED </summary>
    Embedded = 8 << 4
}

/// <summary>
/// Groups magic consts (WinAPI: FW_*). Specifies font weight in the range 0 through 1000.
/// </summary>
public enum FontWeight : int
{
    /// <summary> WinAPI: FW_DONTCARE </summary>
    DontCare = 0,
    /// <summary> WinAPI: FW_THIN </summary>
    Thin = 100,
    /// <summary> WinAPI: FW_EXTRALIGHT </summary>
    ExtraLight = 200,
    /// <summary> Alias for ExtraLight. WinAPI: FW_ULTRALIGHT </summary>
    UltraLight = 200,
    /// <summary> WinAPI: FW_LIGHT </summary>
    Light = 300,
    /// <summary> WinAPI: FW_NORMAL </summary>
    Normal = 400,
    /// <summary> Alias for Normal. WinAPI: FW_REGULAR </summary>
    Regular = 400,
    /// <summary> WinAPI: FW_MEDIUM </summary>
    Medium = 500,
    /// <summary> WinAPI: FW_SEMIBOLD </summary>
    SemiBold = 600,
    /// <summary> Alias for SemiBold. WinAPI: FW_DEMIBOLD </summary>
    DemiBold = 600,
    /// <summary> WinAPI: FW_BOLD </summary>
    Bold = 700,
    /// <summary> WinAPI: FW_EXTRABOLD </summary>
    ExtraBold = 800,
    /// <summary> Alias for ExtraBold. WinAPI: FW_ULTRABOLD </summary>
    UltraBold = 800,
    /// <summary> WinAPI: FW_HEAVY </summary>
    Heavy = 900,
    /// <summary> Alias for Heavy. WinAPI: FW_BLACK </summary>
    Black = 900
}