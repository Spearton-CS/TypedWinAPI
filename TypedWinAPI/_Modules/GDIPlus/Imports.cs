using System.Runtime.InteropServices;

using TypedWinAPI.GDI32;

namespace TypedWinAPI.GDIPlus;

public static unsafe partial class GDIPlus
{
    public const string DLL = "gdiplus.dll";

    #region Init and Deinit

    [LibraryImport(DLL)]
    public static partial Status GdiplusStartup(out GpSessionToken token, in GdiplusStartupInput input, GdiplusStartupOutput* output);

    [LibraryImport(DLL)]
    public static partial void GdiplusShutdown(GpSessionToken token);

    #endregion

    #region Live cycle

    #region Create

    [LibraryImport(DLL)]
    public static partial Status GdipCreateFromHDC(HDC hdc, out GpGraphics graphics);

    [LibraryImport(DLL)]
    public static partial Status GdipCreateBitmapFromHBITMAP(HBITMAP hbm, HPALETTE hpal, out GpBitmap bitmap);
    [LibraryImport(DLL)]
    public static partial Status GdipCreateBitmapFromScan0(
        int width, int height,
        int stride, PixelFormat format,
        byte* scan0, out GpBitmap bitmap);

    /// <summary> Creates a pen object with a specified color and width. </summary>
    [LibraryImport(DLL)]
    public static partial Status GdipCreatePen1(ARGB color, float width, Unit unit, out GpPen pen);

    /// <summary> Creates a solid color brush. </summary>
    [LibraryImport(DLL)]
    public static partial Status GdipCreateSolidBrushFill(ARGB color, out GpBrush brush);
    [LibraryImport(DLL)]
    public static partial Status GdipCreateLineBrush(
        in PointF pt1, in PointF pt2,
        ARGB color1, ARGB color2,
        WrapMode wrapMode, out GpBrush brush);

    [LibraryImport(DLL)]
    public static partial Status GdipCreateFontFamilyFromName(char* name, GpFontCollection fontCollection, out GpFontFamily fontFamily);
#if ManagedStrings
    [LibraryImport(DLL, StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status GdipCreateFontFamilyFromName(string name, GpFontCollection fontCollection, out GpFontFamily fontFamily);
#endif

    [LibraryImport(DLL)]
    public static partial Status GdipCreateFont(
        GpFontFamily fontFamily,
        float emSize, FontStyle style, Unit unit,
        out GpFont font);

    [LibraryImport(DLL)]
    public static partial Status GdipCreatePath(FillMode fillMode, out GpPath path);

    [LibraryImport(DLL)]
    public static partial Status GdipCreateStringFormat(StringFormatFlags formatAttributes, Kernel32.LANGID language, out GpStringFormat format);

    [LibraryImport(DLL)]
    public static partial Status GdipCreateMatrix(out GpMatrix matrix);

    #endregion

    #region Load

    [LibraryImport(DLL)]
    public static partial Status GdipLoadImageFromFile(char* filename, out GpImage image);
#if ManagedStrings
    [LibraryImport(DLL, StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status GdipLoadImageFromFile(string filename, out GpImage image);
#endif

    #endregion

    #region Delete

    [LibraryImport(DLL)]
    public static partial Status GdipDeleteGraphics(GpGraphics graphics);

    /// <summary> Cleans up the pen object and releases its native memory. </summary>
    [LibraryImport(DLL)]
    public static partial Status GdipDeletePen(GpPen pen);

    /// <summary> Cleans up the brush object. </summary>
    [LibraryImport(DLL)]
    public static partial Status GdipDeleteBrush(GpBrush brush);

    [LibraryImport(DLL)]
    public static partial Status GdipDeleteFont(GpFont font);

    [LibraryImport(DLL)]
    public static partial Status GdipDeleteFontFamily(GpFontFamily fontFamily);

    [LibraryImport(DLL)]
    public static partial Status GdipDeletePath(GpPath path);

    [LibraryImport(DLL)]
    public static partial Status GdipDeleteStringFormat(GpStringFormat format);

    [LibraryImport(DLL)]
    public static partial Status GdipDeleteMatrix(GpMatrix matrix);

    #endregion

    #region Dispose

    [LibraryImport(DLL)]
    public static partial Status GdipDisposeImage(GpImage image);

    #endregion

    #region Clone

    [LibraryImport(DLL)]
    public static partial Status GdipCloneBrush(GpBrush brush, out GpBrush cloneBrush);

    [LibraryImport(DLL)]
    public static partial Status GdipClonePen(GpPen pen, out GpPen clonePen);

    #endregion

    #endregion

    #region Clipping and containering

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

    #endregion

    #region Coordinates

    [LibraryImport(DLL)]
    public static partial Status GdipTranslateWorldTransform(GpGraphics graphics, float dx, float dy, MatrixOrder order);

    [LibraryImport(DLL)]
    public static partial Status GdipScaleWorldTransform(GpGraphics graphics, float sx, float sy, MatrixOrder order);

    [LibraryImport(DLL)]
    public static partial Status GdipRotateWorldTransform(GpGraphics graphics, float angle, MatrixOrder order);

    [LibraryImport(DLL)]
    public static partial Status GdipResetWorldTransform(GpGraphics graphics);

    #endregion

    #region Settings

    #region Graphics

    /// <summary> Sets the rendering quality (Antialiasing). </summary>
    [LibraryImport(DLL)]
    public static partial Status GdipSetSmoothingMode(GpGraphics graphics, SmoothingMode smoothingMode);

    [LibraryImport(DLL)]
    public static partial Status GdipSetTextRenderingHint(GpGraphics graphics, TextRenderingHint hint);

    [LibraryImport(DLL)]
    public static partial Status GdipSetPixelOffsetMode(GpGraphics graphics, PixelOffsetMode pixelOffsetMode);

    [LibraryImport(DLL)]
    public static partial Status GdipSetInterpolationMode(GpGraphics graphics, InterpolationMode interpolationMode);

    [LibraryImport(DLL)]
    public static partial Status GdipSetWorldTransform(GpGraphics graphics, GpMatrix matrix);

    [LibraryImport(DLL)]
    public static partial Status GdipSetCompositingMode(GpGraphics graphics, CompositingMode compositingMode);

    [LibraryImport(DLL)]
    public static partial Status GdipSetCompositingQuality(GpGraphics graphics, CompositingQuality compositingQuality);

    [LibraryImport(DLL)]
    public static partial Status GdipSetPageUnit(GpGraphics graphics, Unit unit);


    #endregion

    #region StringFormat

    [LibraryImport(DLL)]
    public static partial Status GdipSetStringFormatAlign(GpStringFormat format, StringAlignment align);

    [LibraryImport(DLL)]
    public static partial Status GdipSetStringFormatLineAlign(GpStringFormat format, StringAlignment align);

    [LibraryImport(DLL)]
    public static partial Status GdipSetStringFormatTrimming(GpStringFormat format, StringTrimming trimming);

    [LibraryImport(DLL)]
    public static partial Status GdipSetStringFormatHotkeyPrefix(GpStringFormat format, HotkeyPrefix hotkeyPrefix);

    #endregion

    #region Image

    [LibraryImport(DLL)]
    public static partial Status GdipGetImageWidth(GpImage image, out uint width);
    [LibraryImport(DLL)]
    public static partial Status GdipGetImageHeight(GpImage image, out uint height);

    [LibraryImport(DLL)]
    public static partial Status GdipGetImageGraphicsContext(GpImage image, out GpGraphics graphics);

    #endregion

    #endregion

    #region Path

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

    #endregion

    #region Draw

    #region Primitives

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

    #endregion

    #region Text

    [LibraryImport(DLL)]
    public static partial Status GdipMeasureString(
        GpGraphics graphics,
        char* text, int length, GpFont font,
        in RectF layoutRect, GpStringFormat stringFormat, out RectF boundingBox,
        out int codepointsFitted, out int linesFilled);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawString(
        GpGraphics graphics,
        char* text, int length, GpFont font,
        in RectF layoutRect, GpStringFormat stringFormat,
        GpBrush brush);

#if ManagedStrings
    [LibraryImport(DLL, StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status GdipMeasureString(
        GpGraphics graphics,
        string text, int length, GpFont font,
        in RectF layoutRect, GpStringFormat stringFormat, out RectF boundingBox,
        out int codepointsFitted, out int linesFilled);

    [LibraryImport(DLL, StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status GdipDrawString(
        GpGraphics graphics,
        string text, int length, GpFont font,
        in RectF layoutRect, GpStringFormat stringFormat,
        GpBrush brush);
#endif

    #endregion

    #region Images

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
        Unit srcUnit, HANDLE imageAttributes,
        delegate* unmanaged<void*, BOOL> callback = null, void* callbackData = null);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawImagePointsRect(
        GpGraphics graphics, GpImage image, int count,
        float srcX, float srcY, float srcWidth, float srcHeight,
        Unit srcUnit, HANDLE imageAttributes,
        delegate* unmanaged<void*, BOOL> callback = null, void* callbackData = null);

    [LibraryImport(DLL)]
    public static partial Status GdipDrawImageFX(
        GpGraphics graphics, GpImage image,
        RectF* source, GpMatrix matrix, HANDLE effect,
        HANDLE imageAttributes, Unit unit);

    #endregion

    #endregion

    #region Fill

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

    #endregion
}