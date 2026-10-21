namespace TypedWinAPI.GDI32;

/// <summary> Specifies the text alignment flags (TA_*). </summary>
[Flags]
public enum TextAlignFlags : uint
{
    NoUpdateCP = 0,
    UpdateCP = 1,
    Left = 0,
    Right = 2,
    Center = 6,
    Top = 0,
    Bottom = 8,
    Baseline = 24,
    RtlReading = 256
}