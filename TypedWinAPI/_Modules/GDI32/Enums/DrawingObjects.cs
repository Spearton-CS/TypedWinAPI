namespace TypedWinAPI.GDI32;

/// <summary>
/// Groups magic consts (WinAPI: HS_*).
/// </summary>
public enum HatchStyle : int
{
    /// <summary> WinAPI: HS_HORIZONTAL </summary>
    Horizontal = 0,
    /// <summary> WinAPI: HS_VERTICAL </summary>
    Vertical = 1,
    /// <summary> WinAPI: HS_FDIAGONAL </summary>
    ForwardDiagonal = 2,
    /// <summary> WinAPI: HS_BDIAGONAL </summary>
    BackwardDiagonal = 3,
    /// <summary> WinAPI: HS_CROSS </summary>
    Cross = 4,
    /// <summary> WinAPI: HS_DIAGCROSS </summary>
    DiagonalCross = 5
}

/// <summary>
/// Groups magic consts (WinAPI: GetStockObject).
/// </summary>
public enum StockObject : int
{
    // Brushes
    /// <summary> WinAPI: WHITE_BRUSH </summary>
    WhiteBrush = 0,
    /// <summary> WinAPI: LTGRAY_BRUSH </summary>
    LightGrayBrush = 1,
    /// <summary> WinAPI: GRAY_BRUSH </summary>
    GrayBrush = 2,
    /// <summary> WinAPI: DKGRAY_BRUSH </summary>
    DarkGrayBrush = 3,
    /// <summary> WinAPI: BLACK_BRUSH </summary>
    BlackBrush = 4,
    /// <summary> WinAPI: NULL_BRUSH </summary>
    NullBrush = 5,
    /// <summary> Alias for NullBrush. WinAPI: HOLLOW_BRUSH </summary>
    HollowBrush = 5,

    // Pens
    /// <summary> WinAPI: WHITE_PEN </summary>
    WhitePen = 6,
    /// <summary> WinAPI: BLACK_PEN </summary>
    BlackPen = 7,
    /// <summary> WinAPI: NULL_PEN </summary>
    NullPen = 8,

    // Fonts
    /// <summary> WinAPI: OEM_FIXED_FONT </summary>
    OemFixedFont = 10,
    /// <summary> WinAPI: ANSI_FIXED_FONT </summary>
    AnsiFixedFont = 11,
    /// <summary> WinAPI: ANSI_VAR_FONT </summary>
    AnsiVariableFont = 12,
    /// <summary> WinAPI: SYSTEM_FONT </summary>
    SystemFont = 13,
    /// <summary> WinAPI: DEVICE_DEFAULT_FONT </summary>
    DeviceDefaultFont = 14,
    /// <summary> WinAPI: DEFAULT_PALETTE </summary>
    DefaultPalette = 15,
    /// <summary> WinAPI: SYSTEM_FIXED_FONT </summary>
    SystemFixedFont = 16,
    /// <summary> WinAPI: DEFAULT_GUI_FONT </summary>
    DefaultGuiFont = 17,

    // DC brush and pen
    /// <summary> WinAPI: DC_BRUSH </summary>
    DeviceContextBrush = 18,
    /// <summary> WinAPI: DC_PEN </summary>
    DeviceContextPen = 19
}

/// <summary>
/// Groups magic consts (WinAPI: PS_*).
/// </summary>
[Flags]
public enum PenStyles : int
{
    // --- Basic Styles (0x0000000F) ---
    /// <summary> The pen is solid. WinAPI: PS_SOLID </summary>
    Solid = 0,
    /// <summary> The pen is dashed (valid only when width &lt;= 1 device unit). WinAPI: PS_DASH </summary>
    Dash = 1,
    /// <summary> The pen is dotted (valid only when width &lt;= 1 device unit). WinAPI: PS_DOT </summary>
    Dot = 2,
    /// <summary> Alternating dashes and dots. WinAPI: PS_DASHDOT </summary>
    DashDot = 3,
    /// <summary> Alternating dashes and double dots. WinAPI: PS_DASHDOTDOT </summary>
    DashDotDot = 4,
    /// <summary> The pen is invisible. WinAPI: PS_NULL </summary>
    Null = 5,
    /// <summary> Solid pen drawn inside the bounding rectangle. WinAPI: PS_INSIDEFRAME </summary>
    InsideFrame = 6,
    /// <summary> Uses a user-supplied styling array (ExtCreatePen only). WinAPI: PS_USERSTYLE </summary>
    UserStyle = 7,
    /// <summary> Sets every other pixel (ExtCreatePen only). WinAPI: PS_ALTERNATE </summary>
    Alternate = 8,
    /// <summary> Mask for basic style bits. WinAPI: PS_STYLE_MASK </summary>
    StyleMask = 0x0000000F,

    // --- End Caps (0x00000F00) ---
    /// <summary> Line ends are round. WinAPI: PS_ENDCAP_ROUND </summary>
    EndCapRound = 0x00000000,
    /// <summary> Line ends are square. WinAPI: PS_ENDCAP_SQUARE </summary>
    EndCapSquare = 0x00000100,
    /// <summary> Line ends are flat. WinAPI: PS_ENDCAP_FLAT </summary>
    EndCapFlat = 0x00000200,
    /// <summary> Mask for end cap bits. WinAPI: PS_ENDCAP_MASK </summary>
    EndCapMask = 0x00000F00,

    // --- Joins (0x0000F000) ---
    /// <summary> Line joins are round. WinAPI: PS_JOIN_ROUND </summary>
    JoinRound = 0x00000000,
    /// <summary> Line joins are beveled. WinAPI: PS_JOIN_BEVEL </summary>
    JoinBevel = 0x00001000,
    /// <summary> Line joins are mitered. WinAPI: PS_JOIN_MITER </summary>
    JoinMiter = 0x00002000,
    /// <summary> Mask for join bits. WinAPI: PS_JOIN_MASK </summary>
    JoinMask = 0x0000F000,

    // --- Type (0x000F0000) ---
    /// <summary> Cosmetic pen (width is always 1 pixel). WinAPI: PS_COSMETIC </summary>
    Cosmetic = 0x00000000,
    /// <summary> Geometric pen (width is in logical units). WinAPI: PS_GEOMETRIC </summary>
    Geometric = 0x00010000,
    /// <summary> Mask for type bits. WinAPI: PS_TYPE_MASK </summary>
    TypeMask = 0x000F0000
}