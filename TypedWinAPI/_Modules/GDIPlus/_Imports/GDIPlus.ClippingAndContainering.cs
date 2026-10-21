using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    #region Clip

    [LibraryImport(DLL)]
    public static partial Status GdipSetClipRectI(GpGraphics graphics, int x, int y, int w, int h, CombineMode combineMode);
    [LibraryImport(DLL)]
    public static partial Status GdipSetClipRect(GpGraphics graphics, float x, float y, float w, float h, CombineMode combineMode);
    [LibraryImport(DLL)]
    public static partial Status GdipResetClip(GpGraphics graphics);

    [LibraryImport(DLL)]
    public static partial Status GdipSetClipPath(GpGraphics graphics, GpPath path, CombineMode combineMode);

    [LibraryImport(DLL)]
    public static partial Status GdipSetClipRegion(GpGraphics graphics, GpRegion region, CombineMode combineMode);

    #endregion

    #region Container

    [LibraryImport(DLL)]
    public static partial Status GdipBeginContainer2(GpGraphics graphics, out GraphicsContainer state);
    [LibraryImport(DLL)]
    public static partial Status GdipBeginContainerI(GpGraphics graphics, in RECT dstRect, in RECT srcRect, Unit unit, out GraphicsContainer state);
    [LibraryImport(DLL)]
    public static partial Status GdipBeginContainer(GpGraphics graphics, in RectF dstRect, in RectF srcRect, Unit unit, out GraphicsContainer state);

    [LibraryImport(DLL)]
    public static partial Status GdipEndContainer(GpGraphics graphics, GraphicsContainer state);

    #endregion
}