namespace TypedWinAPI.GDIPlus;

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