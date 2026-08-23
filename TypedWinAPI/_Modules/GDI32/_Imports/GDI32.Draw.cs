using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool4 BitBlt(
        DeviceContextHandle hdcDest, int xDest, int yDest, int w, int h,
        DeviceContextHandle hdcSource, int xSrc, int ySrc, TernaryRasterOperations rop);
    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool4 PatBlt(DeviceContextHandle hdc,
        int x, int y, int w, int h,
        TernaryRasterOperations rop);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BackgroundMode SetBkMode(DeviceContextHandle hdc, BackgroundMode mode);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool4 Rectangle(DeviceContextHandle hdc, int left, int top, int right, int bottom);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool4 MoveToEx(DeviceContextHandle hdc, int x, int y, Point* lpPoint);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool4 LineTo(DeviceContextHandle hdc, int x, int y);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool4 Ellipse(DeviceContextHandle hdc, int left, int top, int right, int bottom);
}