namespace TypedWinAPI.MSimg32;

public enum AlphaFormat : byte
{
    None = 0x00,
    SourceAlpha = 0x01 // AC_SRC_ALPHA
}

public enum GradientFillMode : uint
{
    RectH = 0x00000000,
    RectV = 0x00000001,
    Triangle = 0x00000002
}

public enum BlendOp : byte
{
    SourceOver = 0x00 // AC_SRC_OVER
}