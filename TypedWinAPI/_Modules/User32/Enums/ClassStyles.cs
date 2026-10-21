namespace TypedWinAPI.User32;

/// <summary>
/// Specifies the window class styles.
/// </summary>
[Flags]
public enum ClassStyles : uint
{
    None = 0x0000,
    VRedraw = 0x0001,
    HRedraw = 0x0002,
    DoubleClicks = 0x0008,
    OwnDC = 0x0020,
    ClassDC = 0x0040,
    ParentDC = 0x0080,
    NoClose = 0x0200,
    SaveBits = 0x0800,
    ByteAlignClient = 0x1000, // CS_BYTEALIGNCLIENT
    ByteAlignWindow = 0x2000, // CS_BYTEALIGNWINDOW
    GlobalClass = 0x4000,
    Ime = 0x00010000,         // CS_IME
    DropShadow = 0x00020000,  // CS_DROPSHADOW

    Standard = VRedraw | HRedraw
}