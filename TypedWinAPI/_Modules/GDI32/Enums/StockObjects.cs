namespace TypedWinAPI.GDI32;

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