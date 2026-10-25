namespace TypedWinAPI.GDIPlus;

public enum Status : int
{
    Ok = 0,
    GenericError = 1,
    InvalidParameter = 2,
    OutOfMemory = 3,
    ObjectBusy = 4,
    InsufficientBuffer = 5,
    NotImplemented = 6,
    Win32Error = 7,
    WrongState = 8,
    Aborted = 9,
    FileNotFound = 10,
    ValueOverflow = 11,
    AccessDenied = 12,
    UnknownImageFormat = 13,
    FontFamilyNotFound = 14,
    FontStyleNotFound = 15,
    NotTrueTypeFont = 16,
    UnsupportedGdiplusVersion = 17,
    GdiplusNotInitialized = 18,
    PropertyNotFound = 19,
    PropertyNotSupported = 20,
    ProfileNotFound = 21
}

/// <summary>
/// Specifies the level of debug events to be reported.
/// </summary>
public enum DebugEventLevel : int
{
    /// <summary> Report only fatal errors. </summary>
    Fatal = 0,

    /// <summary> Report warnings and fatal errors. </summary>
    Warning = 1
}

public enum Unit : int
{
    /// <summary>
    /// Specified in transformation
    /// </summary>
    World = 0,
    /// <summary>
    /// For video it's pixels
    /// </summary>
    Display = 1,
    Pixel = 2,
    /// <summary>
    /// 1/72 of inch
    /// </summary>
    Point = 3,
    Inch = 4,
    /// <summary>
    /// 1/300 of inch
    /// </summary>
    Document = 5,
    Millimeter = 6
}

public enum MatrixOrder : int
{
    /// <summary> The new operation is applied before the old operation. </summary>
    Prepend = 0,
    /// <summary> The new operation is applied after the old operation. </summary>
    Append = 1
}