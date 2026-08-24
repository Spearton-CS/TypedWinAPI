using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    [LibraryImport(DLL, EntryPoint = "CreateDIBSection", SetLastError = true)]
    public static partial BitmapHandle CreateDeviceIndependentBitmapSection(
        DeviceContextHandle hdc,
        in BitmapInfoHeader pbmi,
        DibIUsage iUsage,
        out byte* ppvBits,
        Handle hSection, uint dwOffset);
}