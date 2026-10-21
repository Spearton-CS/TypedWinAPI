using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL)]
    public static partial Status GdipDrawLine(
        GpGraphics graphics, GpPen pen,
        float x1, float y1, float x2, float y2);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawRectangle(
        GpGraphics graphics, GpPen pen,
        float x, float y, float width, float height);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawPath(GpGraphics graphics, GpPen pen, GpPath path);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawEllipse(
        GpGraphics graphics, GpPen pen,
        float x, float y, float width, float height);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawLines(GpGraphics graphics, GpPen pen, PointF* points, int count);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawArc(GpGraphics graphics, GpPen pen, float x, float y, float width, float height, float startAngle, float sweepAngle);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawBezier(GpGraphics graphics, GpPen pen, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawPolygon(GpGraphics graphics, GpPen pen, PointF* points, int count);

#if ManagedObjects
    [LibraryImport(DLL)]
    public static partial Status GdipDrawLines(GpGraphics graphics, GpPen pen, [In] PointF[] points, int count);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawPolygon(GpGraphics graphics, GpPen pen, [In] PointF[] points, int count);
#endif
}