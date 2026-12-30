namespace TypedWinAPI.GDIPlus;

/// <summary>
/// WinAPI: GpStatus (Gdiplus::GpStatus)
/// </summary>
public enum GpStatus : int
{
    /// <summary> WinAPI: Ok </summary>
    Ok = 0,
    /// <summary> WinAPI: GenericError </summary>
    GenericError = 1,
    /// <summary> WinAPI: InvalidParameter </summary>
    InvalidParameter = 2,
    /// <summary> WinAPI: OutOfMemory </summary>
    OutOfMemory = 3,
    /// <summary> WinAPI: ObjectBusy </summary>
    ObjectBusy = 4,
    /// <summary> WinAPI: InsufficientBuffer </summary>
    InsufficientBuffer = 5,
    /// <summary> WinAPI: NotImplemented </summary>
    NotImplemented = 6,
    /// <summary> WinAPI: Win32Error </summary>
    Win32Error = 7,
    /// <summary> WinAPI: WrongState </summary>
    WrongState = 8,
    /// <summary> WinAPI: Aborted </summary>
    Aborted = 9,
    /// <summary> WinAPI: FileNotFound </summary>
    FileNotFound = 10,
    /// <summary> WinAPI: ValueOverflow </summary>
    ValueOverflow = 11,
    /// <summary> WinAPI: AccessDenied </summary>
    AccessDenied = 12,
    /// <summary> WinAPI: UnknownImageFormat </summary>
    UnknownImageFormat = 13,
    /// <summary> WinAPI: FontFamilyNotFound </summary>
    FontFamilyNotFound = 14,
    /// <summary> WinAPI: FontStyleNotFound </summary>
    FontStyleNotFound = 15,
    /// <summary> WinAPI: NotTrueTypeFont </summary>
    NotTrueTypeFont = 16,
    /// <summary> WinAPI: UnsupportedGdiplusVersion </summary>
    UnsupportedGdiPlusVersion = 17,
    /// <summary> WinAPI: GdiplusNotInitialized </summary>
    GdiPlusNotInitialized = 18,
    /// <summary> WinAPI: PropertyNotFound </summary>
    PropertyNotFound = 19,
    /// <summary> WinAPI: PropertyNotSupported </summary>
    PropertyNotSupported = 20,
    /// <summary> WinAPI: ProfileNotFound </summary>
    ProfileNotFound = 21
}

/// <summary>
/// Specifies the level of debug events to be reported. WinAPI: Gdiplus::GpDebugEventLevel
/// </summary>
public enum GpDebugEventLevel : int
{
    /// <summary> Report only fatal errors. WinAPI: DebugEventLevelFatal </summary>
    Fatal = 0,
    /// <summary> Report warnings and fatal errors. WinAPI: DebugEventLevelWarning </summary>
    Warning = 1
}

/// <summary>
/// WinAPI: GpUnit (Gdiplus::GpUnit)
/// </summary>
public enum GpUnit : int
{
    /// <summary> Specified in world coordinate system. WinAPI: UnitWorld </summary>
    World = 0,
    /// <summary> Device-dependent unit (pixels for video, 1/100 inch for printers). WinAPI: UnitDisplay </summary>
    Display = 1,
    /// <summary> Device pixel. WinAPI: UnitPixel </summary>
    Pixel = 2,
    /// <summary> 1/72 of an inch. WinAPI: UnitPoint </summary>
    Point = 3,
    /// <summary> 1 inch. WinAPI: UnitInch </summary>
    Inch = 4,
    /// <summary> 1/300 of an inch. WinAPI: UnitDocument </summary>
    Document = 5,
    /// <summary> 1 millimeter. WinAPI: UnitMillimeter </summary>
    Millimeter = 6
}

/// <summary>
/// WinAPI: GpMatrixOrder (Gdiplus::GpMatrixOrder)
/// </summary>
public enum GpMatrixOrder : int
{
    /// <summary> The new operation is applied before the old operation. WinAPI: MatrixOrderPrepend </summary>
    Prepend = 0,
    /// <summary> The new operation is applied after the old operation. WinAPI: MatrixOrderAppend </summary>
    Append = 1
}