using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    #region Create

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HDC CreateCompatibleDC(HDC hdc);
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HBITMAP CreateCompatibleBitmap(HDC hdc, int cx, int cy);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HBRUSH CreateSolidBrush(COLORREF crColor);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HPEN CreatePen(PenStyle fnPenStyle, int nWidth, COLORREF crColor);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HFONT CreateFontW(
        int nHeight, int nWidth, int nEscapement, int nOrientation,
        FontWeight fnWeight, byte fdwItalic, byte fdwUnderline, byte fdwStrikeOut,
        FontCharSet fdwCharSet, FontOutputPrecision fdwOutputPrecision, FontClipPrecision fdwClipPrecision,
        FontQuality fdwQuality, FontPitchAndFamily fdwPitchAndFamily, char* lpszFace);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial HFONT CreateFontW(
        int nHeight, int nWidth, int nEscapement, int nOrientation,
        FontWeight fnWeight, byte fdwItalic, byte fdwUnderline, byte fdwStrikeOut,
        FontCharSet fdwCharSet, FontOutputPrecision fdwOutputPrecision, FontClipPrecision fdwClipPrecision,
        FontQuality fdwQuality, FontPitchAndFamily fdwPitchAndFamily, string lpszFace);
#endif

#endregion

    #region Delete

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL DeleteObject(HGDIOBJ ho);
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL DeleteDC(HDC hdc);

    #endregion

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HGDIOBJ SelectObject(HDC hdc, HGDIOBJ h);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HGDIOBJ GetStockObject(this StockObjects i);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial int SaveDC(HDC hdc);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL RestoreDC(HDC hdc, int nSavedDC);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HBRUSH CreateHatchBrush(HatchStyle iHatch, COLORREF color);
}