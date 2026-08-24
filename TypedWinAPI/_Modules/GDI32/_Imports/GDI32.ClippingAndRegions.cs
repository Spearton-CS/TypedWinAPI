using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    [LibraryImport(DLL, EntryPoint = "CreateRectRgn", SetLastError = true)]
    public static partial RegionHandle CreateRectangleRegion(int x1, int y1, int x2, int y2);

    [LibraryImport(DLL, EntryPoint = "SelectClipRgn", SetLastError = true)]
    public static partial RegionType SelectClippingRegion(DeviceContextHandle hdc, RegionHandle hrgn);
}