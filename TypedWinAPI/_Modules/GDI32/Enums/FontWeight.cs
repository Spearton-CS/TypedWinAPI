namespace TypedWinAPI.GDI32;

/// <summary>
/// Specifies the weight of the font in the range 0 through 1000 (FW_*).
/// </summary>
public enum FontWeight : int
{
    /// <summary> Default weight. </summary>
    DontCare = 0,
    /// <summary> Thin weight (100). </summary>
    Thin = 100,
    /// <summary> Extra-light weight (200). </summary>
    ExtraLight = 200,
    /// <summary> Alias for ExtraLight. </summary>
    UltraLight = 200,
    /// <summary> Light weight (300). </summary>
    Light = 300,
    /// <summary> Normal weight (400). </summary>
    Normal = 400,
    /// <summary> Alias for Normal. </summary>
    Regular = 400,
    /// <summary> Medium weight (500). </summary>
    Medium = 500,
    /// <summary> Semi-bold weight (600). </summary>
    SemiBold = 600,
    /// <summary> Alias for SemiBold. </summary>
    DemiBold = 600,
    /// <summary> Bold weight (700). </summary>
    Bold = 700,
    /// <summary> Extra-bold weight (800). </summary>
    ExtraBold = 800,
    /// <summary> Alias for ExtraBold. </summary>
    UltraBold = 800,
    /// <summary> Heavy weight (900). </summary>
    Heavy = 900,
    /// <summary> Alias for Heavy. </summary>
    Black = 900
}