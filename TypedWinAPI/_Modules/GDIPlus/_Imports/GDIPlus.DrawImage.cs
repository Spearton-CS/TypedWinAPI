using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL, EntryPoint = "GdipGetImageWidth")]
    public static partial Status GetImageWidth(ImageHandle image, out uint width);
    [LibraryImport(DLL, EntryPoint = "GdipGetImageHeight")]
    public static partial Status GetImageHeight(ImageHandle image, out uint height);

    #region Draw image

    [LibraryImport(DLL, EntryPoint = "GdipDrawImage")]
    public static partial Status DrawImage(GraphicsHandle graphics, ImageHandle image, float x, float y);

    [LibraryImport(DLL, EntryPoint = "GdipDrawImageRect")]
    public static partial Status DrawImageRectangle(GraphicsHandle graphics, ImageHandle image, float x, float y, float width, float height);

    [LibraryImport(DLL, EntryPoint = "GdipDrawImagePoints")]
    public static partial Status DrawImagePoints(GraphicsHandle graphics, ImageHandle image, in Point32F destPoints, int count = 3);

    [LibraryImport(DLL, EntryPoint = "GdipDrawImagePointRect")]
    public static partial Status DrawImagePointRectangle(
        GraphicsHandle graphics, ImageHandle image,
        float x, float y,
        float srcX, float srcY, float srcWidth, float srcHeight,
        Unit srcUnit);

    [LibraryImport(DLL, EntryPoint = "GdipDrawImageRectRect")]
    public static partial Status DrawImageRectangleRectangle(
        GraphicsHandle graphics, ImageHandle image,
        float destX, float destY, float destWidth, float destHeight,
        float srcX, float srcY, float srcWidth, float srcHeight,
        Unit srcUnit, Handle imageAttributes,
        delegate* unmanaged<void*, Bool32> callback = null, void* callbackData = null);

    [LibraryImport(DLL, EntryPoint = "GdipDrawImagePointsRect")]
    public static partial Status DrawImagePointsRectangle(
        GraphicsHandle graphics, ImageHandle image, int count,
        float srcX, float srcY, float srcWidth, float srcHeight,
        Unit srcUnit, Handle imageAttributes,
        delegate* unmanaged<void*, Bool32> callback = null, void* callbackData = null);

    [LibraryImport(DLL, EntryPoint = "GdipDrawImageFX")]
    public static partial Status DrawImageEffects(
        GraphicsHandle graphics, ImageHandle image,
        Rectangle32F* source, MatrixHandle matrix, Handle effect,
        Handle imageAttributes, Unit unit);

    #endregion
}