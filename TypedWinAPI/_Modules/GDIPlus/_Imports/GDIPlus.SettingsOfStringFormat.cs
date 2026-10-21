using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL)]
    public static partial Status GdipSetStringFormatAlign(GpStringFormat format, StringAlignment align);

    [LibraryImport(DLL)]
    public static partial Status GdipSetStringFormatLineAlign(GpStringFormat format, StringAlignment align);
}