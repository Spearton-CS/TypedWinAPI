using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL, EntryPoint = "GdipGraphicsClear")]
    public static partial Status Clear(GraphicsHandle graphics, ColorBGRA color);

    [LibraryImport(DLL, EntryPoint = "GdipFillRectangle")]
    public static partial Status FillRectangle(
        GraphicsHandle graphics, BrushHandle brush,
        float x, float y, float width, float height);

    [LibraryImport(DLL, EntryPoint = "GdipFillPath")]
    public static partial Status FillPath(GraphicsHandle graphics, BrushHandle brush, PathHandle path);

    [LibraryImport(DLL, EntryPoint = "GdipFillEllipse")]
    public static partial Status FillEllipse(
        GraphicsHandle graphics, BrushHandle brush,
        float x, float y, float width, float height);
}