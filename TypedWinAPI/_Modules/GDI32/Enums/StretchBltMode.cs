namespace TypedWinAPI.GDI32;

/// <summary> Specifies the stretching mode for StretchBlt. </summary>
public enum StretchBltMode : int
{
    BlackOnWhite = 1,
    WhiteOnBlack = 2,
    ColorOnColor = 3,
    HalfTone = 4
}