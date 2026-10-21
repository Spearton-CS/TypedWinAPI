using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL)]
    public static partial Status GdipGetImageWidth(GpImage image, out uint width);
    [LibraryImport(DLL)]
    public static partial Status GdipGetImageHeight(GpImage image, out uint height);

    [LibraryImport(DLL)]
    public static partial Status GdipGetImageGraphicsContext(GpImage image, out GpGraphics graphics);

    #region Draw image

    [LibraryImport(DLL)]
    public static partial Status GdipDrawImage(GpGraphics graphics, GpImage image, float x, float y);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawImageRect(GpGraphics graphics, GpImage image, float x, float y, float width, float height);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawImagePoints(GpGraphics graphics, GpImage image, in PointF destPoints, int count = 3);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawImagePointRect(
        GpGraphics graphics, GpImage image,
        float x, float y,
        float srcX, float srcY, float srcWidth, float srcHeight,
        Unit srcUnit);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawImageRectRect(
        GpGraphics graphics, GpImage image,
        float destX, float destY, float destWidth, float destHeight,
        float srcX, float srcY, float srcWidth, float srcHeight,
        Unit srcUnit, Handle imageAttributes,
        delegate* unmanaged<void*, BOOL> callback = null, void* callbackData = null);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawImagePointsRect(
        GpGraphics graphics, GpImage image, int count,
        float srcX, float srcY, float srcWidth, float srcHeight,
        Unit srcUnit, Handle imageAttributes,
        delegate* unmanaged<void*, BOOL> callback = null, void* callbackData = null);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawImageFX(
        GpGraphics graphics, GpImage image,
        RectF* source, GpMatrix matrix, Handle effect,
        Handle imageAttributes, Unit unit);

    #endregion
}