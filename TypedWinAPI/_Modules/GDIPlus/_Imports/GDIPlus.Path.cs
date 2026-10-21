using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL)]
    public static partial Status GdipAddPathLine(GpPath path, float x1, float y1, float x2, float y2);

    [LibraryImport(DLL)]
    public static partial Status GdipClosePathFigure(GpPath path);

    [LibraryImport(DLL)]
    public static partial Status GdipAddPathRectangle(GpPath path, float x, float y, float width, float height);
}