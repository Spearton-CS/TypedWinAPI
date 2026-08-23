using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    [LibraryImport(DLL, SetLastError = true)]
    public static partial ColorRGBX SetTextColor(DeviceContextHandle hdc, ColorRGBX crColor);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial Bool32 TextOutW(DeviceContextHandle hdc, int x, int y, char* lpString, int len);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool32 GetTextExtentPoint32W(DeviceContextHandle hdc, char* lpString, int len, out Size32 lpSize);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial Bool32 TextOutW(DeviceContextHandle hdc, int x, int y, string lpString, int len);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial Bool32 GetTextExtentPoint32W(DeviceContextHandle hdc, string lpString, int len, out Size32 lpSize);
#endif
}