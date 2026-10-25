namespace TypedWinAPI.GDIPlus;

[Flags]
public enum FontStyle : int
{
    Regular = 0,
    Bold = 1,
    Italic = 2,
    BoldItalic = 3,
    Underline = 4,
    Strikeout = 8
}

/// <summary> Specifies how to display hotkey prefixes (ampersands) in a string. </summary>
public enum HotkeyPrefix : int
{
    None = 0,
    Show = 1,
    Hide = 2
}

public enum TextRenderingHint : int
{
    SystemDefault = 0,
    SingleBitPerPixelGridFit = 1,
    SingleBitPerPixel = 2,
    AntiAliasGridFit = 3,
    AntiAlias = 4,
    ClearTypeGridFit = 5 // Best quality for LCD screens
}

/// <summary> Specifies how to trim characters from a string that does not completely fit into a layout shape. </summary>
public enum StringTrimming : int
{
    None = 0,
    Character = 1,
    Word = 2,
    EllipsisCharacter = 3,
    EllipsisWord = 4,
    EllipsisPath = 5
}

[Flags]
public enum StringFormatFlags : int
{
    DirectionRightToLeft = 0x00000001,
    DirectionVertical = 0x00000002,
    NoFitBlackBox = 0x00000004,
    DisplayFormatControl = 0x00000020,
    NoFontFallback = 0x00000400,
    MeasureTrailingSpaces = 0x00000800,
    NoWrap = 0x00001000,
    LineLimit = 0x00002000,
    NoClip = 0x00004000
}

public enum StringAlignment : int
{
    Near = 0,   // Left / Top
    Center = 1, // Center
    Far = 2     // Right / Bottom
}