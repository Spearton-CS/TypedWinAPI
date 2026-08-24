using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    #region Create

    [LibraryImport(DLL, EntryPoint = "CreateCompatibleDC", SetLastError = true)]
    public static partial DeviceContextHandle CreateCompatibleDeviceContext(DeviceContextHandle hdc);
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BitmapHandle CreateCompatibleBitmap(DeviceContextHandle hdc, int cx, int cy);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BrushHandle CreateSolidBrush(ColorRGBX crColor);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial PenHandle CreatePen(PenStyle fnPenStyle, int nWidth, ColorRGBX crColor);

    [LibraryImport(DLL, EntryPoint = "CreateFontW", SetLastError = true)]
    public static partial FontHandle CreateFont(
        int nHeight, int nWidth, int nEscapement, int nOrientation,
        FontWeight fnWeight, byte fdwItalic, byte fdwUnderline, byte fdwStrikeOut,
        FontCharSet fdwCharSet, FontOutputPrecision fdwOutputPrecision, FontClipPrecision fdwClipPrecision,
        FontQuality fdwQuality, FontPitchAndFamily fdwPitchAndFamily, char* lpszFace);

#if ManagedStrings
    [LibraryImport(DLL, EntryPoint = "CreateFontW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial FontHandle CreateFont(
        int nHeight, int nWidth, int nEscapement, int nOrientation,
        FontWeight fnWeight, byte fdwItalic, byte fdwUnderline, byte fdwStrikeOut,
        FontCharSet fdwCharSet, FontOutputPrecision fdwOutputPrecision, FontClipPrecision fdwClipPrecision,
        FontQuality fdwQuality, FontPitchAndFamily fdwPitchAndFamily, string lpszFace);
#endif

#endregion

    #region Delete

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 DeleteObject(ObjectHandle ho);
    [LibraryImport(DLL, EntryPoint = "DeleteDC", SetLastError = true)]
    public static partial Bool32 DeleteDeviceContext(DeviceContextHandle hdc);

    #endregion

    [LibraryImport(DLL, SetLastError = true)]
    public static partial ObjectHandle SelectObject(DeviceContextHandle hdc, Handle h);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial ObjectHandle GetStockObject(StockObjects i);
}