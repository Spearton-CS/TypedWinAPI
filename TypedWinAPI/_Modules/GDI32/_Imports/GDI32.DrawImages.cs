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
}