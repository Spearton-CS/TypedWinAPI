using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL)]
    public static partial Status GdiplusStartup(out GpSessionToken token, in GdiplusStartupInput input, GdiplusStartupOutput* output);

    [LibraryImport(DLL)]
    public static partial void GdiplusShutdown(GpSessionToken token);
}