namespace TypedWinAPI.GDI32;

/// <summary> Specifies the hatch style of a brush (HS_*). </summary>
public enum HatchStyle : int
{
    Horizontal = 0,
    Vertical = 1,
    FDiagonal = 2,
    BDiagonal = 3,
    Cross = 4,
    DiagCross = 5
}

/// <summary>
/// Specifies the type of stock object to retrieve (from GetStockObject).
/// </summary>
public enum StockObjects : int
{
    // Brushes
    WhiteBrush = 0,
    LightGrayBrush = 1,
    GrayBrush = 2,
    DarkGrayBrush = 3,
    BlackBrush = 4,
    NullBrush = 5,
    HollowBrush = 5, // Alias for NullBrush

    // Pens
    WhitePen = 6,
    BlackPen = 7,
    NullPen = 8,

    // Fonts
    OemFixedFont = 10,
    AnsiFixedFont = 11,
    AnsiVarFont = 12,
    SystemFont = 13,
    DeviceDefaultFont = 14,
    DefaultPalette = 15,
    SystemFixedFont = 16,
    DefaultGuiFont = 17, // DEFAULT_GUI_FONT

    // DC brush and pen (Windows 2000 and later)
    DcBrush = 18, // DC_BRUSH
    DcPen = 19    // DC_PEN
}

/// <summary>
/// Specifies the pen style, line end caps, and line joins (PS_*).
/// </summary>
[Flags]
public enum PenStyle : int
{
    // --- Basic Styles (0x0000000F) ---
    /// <summary> The pen is solid. </summary>
    Solid = 0,
    /// <summary> The pen is dashed. This style is valid only when the pen width is one or less in device units. </summary>
    Dash = 1,
    /// <summary> The pen is dotted. This style is valid only when the pen width is one or less in device units. </summary>
    Dot = 2,
    /// <summary> The pen has alternating dashes and dots. This style is valid only when the pen width is one or less in device units. </summary>
    DashDot = 3,
    /// <summary> The pen has alternating dashes and double dots. This style is valid only when the pen width is one or less in device units. </summary>
    DashDotDot = 4,
    /// <summary> The pen is invisible. </summary>
    Null = 5,
    /// <summary> The pen is solid. When used with a drawing function that takes a bounding rectangle, the dimensions of the figure are shrunk so that it fits entirely in the bounding rectangle. </summary>
    InsideFrame = 6,
    /// <summary> The pen uses a styling array supplied by the user (valid only for ExtCreatePen). </summary>
    UserStyle = 7,
    /// <summary> The pen sets every other pixel. (valid only for ExtCreatePen). </summary>
    Alternate = 8,

    // --- Type (0x00010000) ---
    /// <summary> The pen is cosmetic (width is always 1 pixel). </summary>
    Cosmetic = 0x00000000,
    /// <summary> The pen is geometric (width is specified in logical units). </summary>
    Geometric = 0x00010000,

    // --- End Caps (0x00000F00) ---
    /// <summary> Line ends are round. </summary>
    EndCapRound = 0x00000000,
    /// <summary> Line ends are square. </summary>
    EndCapSquare = 0x00000100,
    /// <summary> Line ends are flat. </summary>
    EndCapFlat = 0x00000200,

    // --- Joins (0x0000F000) ---
    /// <summary> Line joins are round. </summary>
    JoinRound = 0x00000000,
    /// <summary> Line joins are beveled. </summary>
    JoinBevel = 0x00001000,
    /// <summary> Line joins are mitered. </summary>
    JoinMiter = 0x00002000
}