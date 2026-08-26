using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    [LibraryImport(DLL, EntryPoint = "BitBlt", SetLastError = true)]
    public static partial Bool32 BitBlockTransfer(
        DeviceContextHandle hdcDest, int xDest, int yDest, int w, int h,
        DeviceContextHandle hdcSource, int xSrc, int ySrc, TernaryRasterOperations rop);
    [LibraryImport(DLL, EntryPoint = "PatBlt", SetLastError = true)]
    public static partial Bool32 PatternBlockTransfer(DeviceContextHandle hdc,
        int x, int y, int w, int h,
        TernaryRasterOperations rop);

    [LibraryImport(DLL, EntryPoint = "SetBkMode", SetLastError = true)]
    public static partial BackgroundMode SetBackgroundMode(DeviceContextHandle hdc, BackgroundMode mode);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 Rectangle(DeviceContextHandle hdc, int left, int top, int right, int bottom);

    [LibraryImport(DLL, EntryPoint = "MoveToEx", SetLastError = true)]
    public static partial Bool32 MoveTo(DeviceContextHandle hdc, int x, int y, Point32* lpPoint = null);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool32 MoveTo(DeviceContextHandle hdc, int x, int y, out Point32 lpPoint)
    {
        Unsafe.SkipInit(out lpPoint);
        fixed (Point32* ptr = &lpPoint)
            return MoveTo(hdc, x, y, ptr);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool32 MoveTo(DeviceContextHandle hdc, int x, int y)
        => MoveTo(hdc, x, y);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 LineTo(DeviceContextHandle hdc, int x, int y);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 Ellipse(DeviceContextHandle hdc, int left, int top, int right, int bottom);
}