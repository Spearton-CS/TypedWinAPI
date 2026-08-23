using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial class GDI32
{
    [LibraryImport(DLL, SetLastError = true)]
    public static partial ColorRef SetTextColor(DeviceContextHandle hdc, ColorRef crColor);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial Bool4 TextOutW(DeviceContextHandle hdc, int x, int y, char* lpString, int len);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial Bool4 GetTextExtentPoint32W(DeviceContextHandle hdc, char* lpString, int len, out Size lpSize);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial Bool4 TextOutW(DeviceContextHandle hdc, int x, int y, string lpString, int len);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial Bool4 GetTextExtentPoint32W(DeviceContextHandle hdc, string lpString, int len, out Size lpSize);
#endif
}