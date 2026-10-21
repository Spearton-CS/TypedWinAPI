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

    [LibraryImport(DLL)]
    public static partial Status GdipAddPathArc(GpPath path, float x, float y, float width, float height, float startAngle, float sweepAngle);

    [LibraryImport(DLL)]
    public static partial Status GdipAddPathBezier(GpPath path, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4);

    [LibraryImport(DLL)]
    public static partial Status GdipAddPathEllipse(GpPath path, float x, float y, float width, float height);
}