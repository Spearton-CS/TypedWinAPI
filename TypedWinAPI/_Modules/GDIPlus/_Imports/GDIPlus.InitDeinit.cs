using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL, EntryPoint = "GdiplusStartup")]
    public static partial Status Startup(out SessionTokenHandle token, in StartupInput input, StartupOutput* output);

    [LibraryImport(DLL, EntryPoint = "GdiplusShutdown")]
    public static partial void Shutdown(SessionTokenHandle token);
}