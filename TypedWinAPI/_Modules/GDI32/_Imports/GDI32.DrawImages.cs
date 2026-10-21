using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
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
}