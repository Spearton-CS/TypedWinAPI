using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL BitBlt(
        HDC hdcDest, int xDest, int yDest, int w, int h,
        HDC hdcSource, int xSrc, int ySrc, TernaryRasterOperations rop);
    [LibraryImport(DLL,  SetLastError = true)]
    public static partial BOOL PatBlt(HDC hdc,
        int x, int y, int w, int h,
        TernaryRasterOperations rop);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BackgroundMode SetBkMode(HDC hdc, BackgroundMode mode);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL Rectangle(HDC hdc, int left, int top, int right, int bottom);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL MoveToEx(HDC hdc, int x, int y, POINT* lpPoint = null);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL MoveToEx(HDC hdc, int x, int y, out POINT lpPoint)
    {
        Unsafe.SkipInit(out lpPoint);
        fixed (POINT* ptr = &lpPoint)
            return MoveToEx(hdc, x, y, ptr);
    }

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL LineTo(HDC hdc, int x, int y);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL Ellipse(HDC hdc, int left, int top, int right, int bottom);
}