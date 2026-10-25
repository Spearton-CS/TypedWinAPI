namespace TypedWinAPI.GDIPlus;

/// <summary> Specifies how source colors are combined with background colors. </summary>
public enum CompositingMode : int
{
    SourceOver = 0,
    SourceCopy = 1
}

public enum SmoothingMode : int
{
    Invalid = -1,
    Default = 0,
    HighSpeed = 1,
    HighQuality = 2,
    None = 3,
    AntiAlias = 4,
    AntiAlias8x4 = 5,
    AntiAlias8x8 = 6
}

public enum PixelOffsetMode : int
{
    Invalid = -1,
    Default = 0,
    HighSpeed = 1,
    HighQuality = 2, // Centers pixels; crucial for 1px lines/borders
    None = 3,
    Half = 4         // Offsets by -0.5, -0.5 for cleanest sharp lines
}

public enum InterpolationMode : int
{
    Invalid = -1,
    Default = 0,
    LowQuality = 1,
    HighQuality = 2,
    Bilinear = 3,
    Bicubic = 4,
    NearestNeighbor = 5,
    HighQualityBilinear = 6,
    HighQualityBicubic = 7
}

/// <summary> Specifies the quality level to use during compositing. </summary>
public enum CompositingQuality : int
{
    Invalid = -1,
    Default = 0,
    HighSpeed = 1,
    HighQuality = 2,
    GammaCorrected = 3,
    AssumeLinear = 4
}