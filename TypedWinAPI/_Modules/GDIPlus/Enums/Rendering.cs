namespace TypedWinAPI.GDIPlus;

/// <summary>
/// Specifies how source colors are combined with background colors. WinAPI: Gdiplus::GpCompositingMode
/// </summary>
public enum GpCompositingMode : int
{
    /// <summary> WinAPI: CompositingModeSourceOver </summary>
    SourceOver = 0,
    /// <summary> WinAPI: CompositingModeSourceCopy </summary>
    SourceCopy = 1
}

/// <summary>
/// WinAPI: Gdiplus::GpSmoothingMode
/// </summary>
public enum GpSmoothingMode : int
{
    /// <summary> WinAPI: SmoothingModeInvalid </summary>
    Invalid = -1,
    /// <summary> WinAPI: SmoothingModeDefault </summary>
    Default = 0,
    /// <summary> WinAPI: SmoothingModeHighSpeed </summary>
    HighSpeed = 1,
    /// <summary> WinAPI: SmoothingModeHighQuality </summary>
    HighQuality = 2,
    /// <summary> WinAPI: SmoothingModeNone </summary>
    None = 3,
    /// <summary> WinAPI: SmoothingModeAntiAlias </summary>
    AntiAlias = 4,
    /// <summary> Alias for AntiAlias. WinAPI: SmoothingModeAntiAlias8x4 </summary>
    AntiAlias8x4 = 4,
    /// <summary> WinAPI: SmoothingModeAntiAlias8x8 </summary>
    AntiAlias8x8 = 5
}

/// <summary>
/// WinAPI: Gdiplus::GpPixelOffsetMode
/// </summary>
public enum GpPixelOffsetMode : int
{
    /// <summary> WinAPI: PixelOffsetModeInvalid </summary>
    Invalid = -1,
    /// <summary> WinAPI: PixelOffsetModeDefault </summary>
    Default = 0,
    /// <summary> WinAPI: PixelOffsetModeHighSpeed </summary>
    HighSpeed = 1,
    /// <summary> Centers pixels; useful for 1px lines/borders. WinAPI: PixelOffsetModeHighQuality </summary>
    HighQuality = 2,
    /// <summary> WinAPI: PixelOffsetModeNone </summary>
    None = 3,
    /// <summary> Offsets by -0.5, -0.5 for sharp lines. WinAPI: PixelOffsetModeHalf </summary>
    Half = 4
}

/// <summary>
/// WinAPI: Gdiplus::GpInterpolationMode
/// </summary>
public enum GpInterpolationMode : int
{
    /// <summary> WinAPI: InterpolationModeInvalid </summary>
    Invalid = -1,
    /// <summary> WinAPI: InterpolationModeDefault </summary>
    Default = 0,
    /// <summary> WinAPI: InterpolationModeLowQuality </summary>
    LowQuality = 1,
    /// <summary> WinAPI: InterpolationModeHighQuality </summary>
    HighQuality = 2,
    /// <summary> WinAPI: InterpolationModeBilinear </summary>
    Bilinear = 3,
    /// <summary> WinAPI: InterpolationModeBicubic </summary>
    Bicubic = 4,
    /// <summary> WinAPI: InterpolationModeNearestNeighbor </summary>
    NearestNeighbor = 5,
    /// <summary> WinAPI: InterpolationModeHighQualityBilinear </summary>
    HighQualityBilinear = 6,
    /// <summary> WinAPI: InterpolationModeHighQualityBicubic </summary>
    HighQualityBicubic = 7
}

/// <summary>
/// Specifies the quality level to use during compositing. WinAPI: Gdiplus::GpCompositingQuality
/// </summary>
public enum GpCompositingQuality : int
{
    /// <summary> WinAPI: CompositingQualityInvalid </summary>
    Invalid = -1,
    /// <summary> WinAPI: CompositingQualityDefault </summary>
    Default = 0,
    /// <summary> WinAPI: CompositingQualityHighSpeed </summary>
    HighSpeed = 1,
    /// <summary> WinAPI: CompositingQualityHighQuality </summary>
    HighQuality = 2,
    /// <summary> WinAPI: CompositingQualityGammaCorrected </summary>
    GammaCorrected = 3,
    /// <summary> WinAPI: CompositingQualityAssumeLinear </summary>
    AssumeLinear = 4
}