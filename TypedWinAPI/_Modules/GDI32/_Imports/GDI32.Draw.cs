using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 BitBlt(
        DeviceContextHandle hdcDest, int xDest, int yDest, int w, int h,
        DeviceContextHandle hdcSource, int xSrc, int ySrc, TernaryRasterOperations rop);
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 PatBlt(DeviceContextHandle hdc,
        int x, int y, int w, int h,
        TernaryRasterOperations rop);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BackgroundMode SetBkMode(DeviceContextHandle hdc, BackgroundMode mode);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 Rectangle(DeviceContextHandle hdc, int left, int top, int right, int bottom);

    [LibraryImport(DLL, EntryPoint = "MoveToEx", SetLastError = true)]
    public static partial Bool32 MoveTo(DeviceContextHandle hdc, int x, int y, Point32* lpPoint);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 LineTo(DeviceContextHandle hdc, int x, int y);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 Ellipse(DeviceContextHandle hdc, int left, int top, int right, int bottom);
}