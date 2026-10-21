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
}