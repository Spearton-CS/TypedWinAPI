using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    [LibraryImport(DLL, SetLastError = true)]
    public static partial HRGN CreateRectRgn(int x1, int y1, int x2, int y2);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial RegionType SelectClipRgn(HDC hdc, HRGN hrgn);
    [LibraryImport(DLL, SetLastError = true)]
    public static partial RegionType CombineRgn(HRGN hrgnDest, HRGN hrgnSrc1, HRGN hrgnSrc2, CombineRgnStyles iMode);
}