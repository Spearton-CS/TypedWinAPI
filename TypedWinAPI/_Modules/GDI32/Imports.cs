using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

public static unsafe partial class GDI32
{
    public const string DLL = "gdi32.dll";

    #region Live-Cycle

    #region Create

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HDC CreateCompatibleDC(HDC hdc);
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HBITMAP CreateCompatibleBitmap(HDC hdc, int cx, int cy);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HBRUSH CreateSolidBrush(COLORREF crColor);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HBRUSH CreateHatchBrush(HatchStyle iHatch, COLORREF color);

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

    #region Object select & get stock

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HGDIOBJ SelectObject(HDC hdc, HGDIOBJ h);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HGDIOBJ GetStockObject(this StockObjects i);

    #endregion

    #region Save and restore DC

    [LibraryImport(DLL, SetLastError = true)]
    public static partial int SaveDC(HDC hdc);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL RestoreDC(HDC hdc, int nSavedDC);

    #endregion

    #endregion

    #region Clipping and Regions

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HRGN CreateRectRgn(int x1, int y1, int x2, int y2);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial RegionType SelectClipRgn(HDC hdc, HRGN hrgn);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial RegionType CombineRgn(HRGN hrgnDest, HRGN hrgnSrc1, HRGN hrgnSrc2, CombineRgnStyles iMode);

    #endregion

    #region Draw

    #region Settings

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BackgroundMode SetBkMode(HDC hdc, BackgroundMode mode);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial COLORREF SetBkColor(HDC hdc, COLORREF color);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial COLORREF SetDCBrushColor(HDC hdc, COLORREF color);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial COLORREF SetDCPenColor(HDC hdc, COLORREF color);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL MoveToEx(HDC hdc, int x, int y, POINT* lpPoint = null);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL MoveToEx(HDC hdc, int x, int y, out POINT lpPoint)
    {
        fixed (POINT* ptr = &lpPoint)
            return MoveToEx(hdc, x, y, ptr);
    }

    #endregion

    #region Primitives

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL LineTo(HDC hdc, int x, int y);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL Rectangle(HDC hdc, int left, int top, int right, int bottom);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL Ellipse(HDC hdc, int left, int top, int right, int bottom);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL RoundRect(HDC hdc, int left, int top, int right, int bottom, int width, int height);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL Polygon(HDC hdc, POINT* apt, int cpt);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL Polyline(HDC hdc, POINT* apt, int cpt);

#if ManagedObjects
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL Polygon(HDC hdc, [In] POINT[] apt, int cpt);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL Polyline(HDC hdc, [In] POINT[] apt, int cpt);
#endif

    #endregion

    #region Text

    [LibraryImport(DLL, SetLastError = true)]
    public static partial COLORREF SetTextColor(HDC hdc, COLORREF crColor);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial BOOL TextOutW(HDC hdc, int x, int y, char* lpString, int len);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GetTextExtentPoint32W(HDC hdc, char* lpString, int len, out SIZE lpSize);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL ExtTextOutW(HDC hdc, int x, int y, ExtTextOutOptions options, RECT* lprect, char* lpString, uint c, int* lpDx);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial uint SetTextAlign(HDC hdc, TextAlignFlags align);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial BOOL TextOutW(HDC hdc, int x, int y, string lpString, int len);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial BOOL GetTextExtentPoint32W(HDC hdc, string lpString, int len, out SIZE lpSize);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial BOOL ExtTextOutW(HDC hdc, int x, int y, ExtTextOutOptions options, RECT* lprect, string lpString, uint c, int* lpDx);
#endif

    #endregion

    #region Images

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL BitBlt(
        HDC hdcDest, int xDest, int yDest, int w, int h,
        HDC hdcSource, int xSrc, int ySrc, TernaryRasterOperations rop);
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL PatBlt(HDC hdc,
        int x, int y, int w, int h,
        TernaryRasterOperations rop);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HBITMAP CreateDIBSection(
        HDC hdc,
        in BITMAPINFOHEADER pbmi,
        DibIUsage iUsage,
        out byte* ppvBits,
        Handle hSection, uint dwOffset);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL StretchBlt(HDC hdcDest, int xDest, int yDest, int wDest, int hDest, HDC hdcSrc, int xSrc, int ySrc, int wSrc, int hSrc, TernaryRasterOperations rop);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial int SetStretchBltMode(HDC hdc, StretchBltMode mode);

    #endregion

    #endregion
}