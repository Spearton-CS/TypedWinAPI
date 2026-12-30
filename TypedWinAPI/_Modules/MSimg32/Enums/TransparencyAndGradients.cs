namespace TypedWinAPI.MSimg32;

/// <summary>
/// Groups magic consts (WinAPI: AC_SRC_ALPHA).
/// </summary>
public enum AlphaFormat : byte
{
    None = 0x00,
    /// <summary> Source bitmap has a 32-bit premultiplied alpha channel. WinAPI: AC_SRC_ALPHA </summary>
    SourceAlpha = 0x01
}

/// <summary>
/// Groups magic consts (WinAPI: GRADIENT_FILL_*).
/// </summary>
public enum GradientFillMode : uint
{
    /// <summary> Horizontal rectangle gradient. WinAPI: GRADIENT_FILL_RECT_H </summary>
    RectangleHorizontal = 0x00000000,
    /// <summary> Vertical rectangle gradient. WinAPI: GRADIENT_FILL_RECT_V </summary>
    RectangleVertical = 0x00000001,
    /// <summary> Triangle gradient. WinAPI: GRADIENT_FILL_TRIANGLE </summary>
    Triangle = 0x00000002
}

/// <summary>
/// Groups magic consts (WinAPI: AC_SRC_OVER).
/// </summary>
public enum BlendOperation : byte
{
    /// <summary> Source bitmap is placed over destination bitmap based on alpha values. WinAPI: AC_SRC_OVER </summary>
    SourceOver = 0x00
}