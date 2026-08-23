using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipSetStringFormatAlign")]
    public static partial Status SetStringFormatAlign(StringFormatHandle format, StringAlignment align);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipSetStringFormatLineAlign")]
    public static partial Status SetStringFormatLineAlign(StringFormatHandle format, StringAlignment align);
}