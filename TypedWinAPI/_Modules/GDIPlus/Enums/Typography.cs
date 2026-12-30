namespace TypedWinAPI.GDIPlus;

/// <summary>
/// WinAPI: Gdiplus::GpFontStyles
/// </summary>
[Flags]
public enum GpFontStyles : int
{
    /// <summary> WinAPI: FontStyleRegular </summary>
    Regular = 0,
    /// <summary> WinAPI: FontStyleBold </summary>
    Bold = 1,
    /// <summary> WinAPI: FontStyleItalic </summary>
    Italic = 2,
    /// <summary> WinAPI: FontStyleBoldItalic </summary>
    BoldItalic = 3,
    /// <summary> WinAPI: FontStyleUnderline </summary>
    Underline = 4,
    /// <summary> WinAPI: FontStyleStrikeout </summary>
    Strikeout = 8
}

/// <summary>
/// Specifies how to display hotkey prefixes (ampersands) in a string. WinAPI: Gdiplus::GpHotkeyPrefix
/// </summary>
public enum GpHotkeyPrefix : int
{
    /// <summary> WinAPI: HotkeyPrefixNone </summary>
    None = 0,
    /// <summary> WinAPI: HotkeyPrefixShow </summary>
    Show = 1,
    /// <summary> WinAPI: HotkeyPrefixHide </summary>
    Hide = 2
}

/// <summary>
/// WinAPI: Gdiplus::GpTextRenderingHint
/// </summary>
public enum GpTextRenderingHint : int
{
    /// <summary> WinAPI: TextRenderingHintSystemDefault </summary>
    SystemDefault = 0,
    /// <summary> WinAPI: TextRenderingHintSingleBitPerPixelGridFit </summary>
    SingleBitPerPixelGridFit = 1,
    /// <summary> WinAPI: TextRenderingHintSingleBitPerPixel </summary>
    SingleBitPerPixel = 2,
    /// <summary> WinAPI: TextRenderingHintAntiAliasGridFit </summary>
    AntiAliasGridFit = 3,
    /// <summary> WinAPI: TextRenderingHintAntiAlias </summary>
    AntiAlias = 4,
    /// <summary> Best quality for LCD screens. WinAPI: TextRenderingHintClearTypeGridFit </summary>
    ClearTypeGridFit = 5
}

/// <summary>
/// Specifies how to trim characters from a string that does not completely fit into a layout shape. WinAPI: Gdiplus::GpStringTrimming
/// </summary>
public enum GpStringTrimming : int
{
    /// <summary> WinAPI: StringTrimmingNone </summary>
    None = 0,
    /// <summary> WinAPI: StringTrimmingCharacter </summary>
    Character = 1,
    /// <summary> WinAPI: StringTrimmingWord </summary>
    Word = 2,
    /// <summary> WinAPI: StringTrimmingEllipsisCharacter </summary>
    EllipsisCharacter = 3,
    /// <summary> WinAPI: StringTrimmingEllipsisWord </summary>
    EllipsisWord = 4,
    /// <summary> WinAPI: StringTrimmingEllipsisPath </summary>
    EllipsisPath = 5
}

/// <summary>
/// WinAPI: Gdiplus::GpStringFormatFlags
/// </summary>
[Flags]
public enum GpStringFormatFlags : int
{
    None = 0,
    /// <summary> WinAPI: StringFormatFlagsDirectionRightToLeft </summary>
    DirectionRightToLeft = 0x00000001,
    /// <summary> WinAPI: StringFormatFlagsDirectionVertical </summary>
    DirectionVertical = 0x00000002,
    /// <summary> WinAPI: StringFormatFlagsNoFitBlackBox </summary>
    NoFitBlackBox = 0x00000004,
    /// <summary> WinAPI: StringFormatFlagsDisplayFormatControl </summary>
    DisplayFormatControl = 0x00000020,
    /// <summary> WinAPI: StringFormatFlagsNoFontFallback </summary>
    NoFontFallback = 0x00000400,
    /// <summary> WinAPI: StringFormatFlagsMeasureTrailingSpaces </summary>
    MeasureTrailingSpaces = 0x00000800,
    /// <summary> WinAPI: StringFormatFlagsNoWrap </summary>
    NoWrap = 0x00001000,
    /// <summary> WinAPI: StringFormatFlagsLineLimit </summary>
    LineLimit = 0x00002000,
    /// <summary> WinAPI: StringFormatFlagsNoClip </summary>
    NoClip = 0x00004000,
    /// <summary> WinAPI: StringFormatFlagsBypassGDI </summary>
    BypassGdi = unchecked((int)0x80000000)
}

/// <summary>
/// WinAPI: Gdiplus::GpStringAlignment
/// </summary>
public enum GpStringAlignment : int
{
    /// <summary> Left or Top. WinAPI: StringAlignmentNear </summary>
    Near = 0,
    /// <summary> Center. WinAPI: StringAlignmentCenter </summary>
    Center = 1,
    /// <summary> Right or Bottom. WinAPI: StringAlignmentFar </summary>
    Far = 2
}