using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL)]
    public static partial Status GdipGraphicsClear(GpGraphics graphics, ARGB color);

    [LibraryImport(DLL)]
    public static partial Status GdipFillRectangle(
        GpGraphics graphics, GpBrush brush,
        float x, float y, float width, float height);

    [LibraryImport(DLL)]
    public static partial Status GdipFillPath(GpGraphics graphics, GpBrush brush, GpPath path);

    [LibraryImport(DLL)]
    public static partial Status GdipFillEllipse(
        GpGraphics graphics, GpBrush brush,
        float x, float y, float width, float height);

    [LibraryImport(DLL)]
    public static partial Status GdipFillPolygon(GpGraphics graphics, GpBrush brush, PointF* points, int count, FillMode fillMode);

    [LibraryImport(DLL)]
    public static partial Status GdipFillPie(GpGraphics graphics, GpBrush brush, float x, float y, float width, float height, float startAngle, float sweepAngle);

#if ManagedObjects
    [LibraryImport(DLL)]
    public static partial Status GdipFillPolygon(GpGraphics graphics, GpBrush brush, [In] PointF[] points, int count, FillMode fillMode);
#endif
}