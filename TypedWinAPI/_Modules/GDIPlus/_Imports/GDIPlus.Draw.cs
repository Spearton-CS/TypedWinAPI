using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDrawLine")]
    public static partial Status DrawLine(
        GraphicsHandle graphics, PenHandle pen,
        float x1, float y1, float x2, float y2);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDrawRectangle")]
    public static partial Status DrawRectangle(
        GraphicsHandle graphics, PenHandle pen,
        float x, float y, float width, float height);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDrawPath")]
    public static partial Status DrawPath(GraphicsHandle graphics, PenHandle pen, PathHandle path);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDrawEllipse")]
    public static partial Status DrawEllipse(
        GraphicsHandle graphics, PenHandle pen,
        float x, float y, float width, float height);
}