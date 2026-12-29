using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using TypedWinAPI.GDI32;

namespace TypedWinAPI.GDIPlus;

unsafe partial struct GpGraphics : IDisposable
{
    #region Create & Dispose

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Status CreateFromHDC(HDC hdc, out GpGraphics graphics)
        => GDIPlus.GdipCreateFromHDC(hdc, out graphics);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Status FromImage(GpImage image, out GpGraphics graphics)
        => GDIPlus.GdipGetImageGraphicsContext(image, out graphics);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Dispose() => GDIPlus.GdipDeleteGraphics(this);

    #endregion

    #region Clipping & Containering

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetClipRectI(int x, int y, int w, int h, CombineMode combineMode)
        => GDIPlus.GdipSetClipRectI(this, x, y, w, h, combineMode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetClipRect(float x, float y, float w, float h, CombineMode combineMode)
        => GDIPlus.GdipSetClipRect(this, x, y, w, h, combineMode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status ResetClip()
        => GDIPlus.GdipResetClip(this);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetClipPath(GpPath path, CombineMode combineMode)
        => GDIPlus.GdipSetClipPath(this, path, combineMode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetClipRegion(GpRegion region, CombineMode combineMode)
        => GDIPlus.GdipSetClipRegion(this, region, combineMode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status BeginContainer2(out GraphicsContainer state)
        => GDIPlus.GdipBeginContainer2(this, out state);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status BeginContainerI(in RECT dstRect, in RECT srcRect, Unit unit, out GraphicsContainer state)
        => GDIPlus.GdipBeginContainerI(this, in dstRect, in srcRect, unit, out state);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status BeginContainer(in RectF dstRect, in RectF srcRect, Unit unit, out GraphicsContainer state)
        => GDIPlus.GdipBeginContainer(this, in dstRect, in srcRect, unit, out state);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status EndContainer(GraphicsContainer state)
        => GDIPlus.GdipEndContainer(this, state);

    #endregion

    #region Coordinates

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status TranslateWorldTransform(float dx, float dy, MatrixOrder order)
        => GDIPlus.GdipTranslateWorldTransform(this, dx, dy, order);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status ScaleWorldTransform(float sx, float sy, MatrixOrder order)
        => GDIPlus.GdipScaleWorldTransform(this, sx, sy, order);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status RotateWorldTransform(float angle, MatrixOrder order)
        => GDIPlus.GdipRotateWorldTransform(this, angle, order);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status ResetWorldTransform()
        => GDIPlus.GdipResetWorldTransform(this);

    #endregion

    #region Draw

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawLine(GpPen pen, float x1, float y1, float x2, float y2)
        => GDIPlus.GdipDrawLine(this, pen, x1, y1, x2, y2);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawLines(GpPen pen, PointF* points, int count)
        => GDIPlus.GdipDrawLines(this, pen, points, count);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawRectangle(GpPen pen, float x, float y, float width, float height)
        => GDIPlus.GdipDrawRectangle(this, pen, x, y, width, height);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawPath(GpPen pen, GpPath path)
        => GDIPlus.GdipDrawPath(this, pen, path);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawEllipse(GpPen pen, float x, float y, float width, float height)
        => GDIPlus.GdipDrawEllipse(this, pen, x, y, width, height);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawArc(GpPen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
        => GDIPlus.GdipDrawArc(this, pen, x, y, width, height, startAngle, sweepAngle);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawBezier(GpPen pen, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4)
        => GDIPlus.GdipDrawBezier(this, pen, x1, y1, x2, y2, x3, y3, x4, y4);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawPolygon(GpPen pen, PointF* points, int count)
        => GDIPlus.GdipDrawPolygon(this, pen, points, count);

#if ManagedObjects
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawLines(GpPen pen, [In] PointF[] points, int count)
        => GDIPlus.GdipDrawLines(this, pen, points, count);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawPolygon(GpPen pen, [In] PointF[] points, int count)
        => GDIPlus.GdipDrawPolygon(this, pen, points, count);
#endif

    #endregion

    #region DrawImage

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawImage(GpImage image, float x, float y)
        => GDIPlus.GdipDrawImage(this, image, x, y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawImageRect(GpImage image, float x, float y, float width, float height)
        => GDIPlus.GdipDrawImageRect(this, image, x, y, width, height);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawImagePoints(GpImage image, scoped ReadOnlySpan<PointF> destPoints, int count = 3)
        => GDIPlus.GdipDrawImagePoints(this, image, destPoints, count);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawImagePointRect(
        GpImage image,
        float x, float y,
        float srcX, float srcY, float srcWidth, float srcHeight,
        Unit srcUnit)
        => GDIPlus.GdipDrawImagePointRect(this, image, x, y, srcX, srcY, srcWidth, srcHeight, srcUnit);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawImageRectRect(
        GpImage image,
        float destX, float destY, float destWidth, float destHeight,
        float srcX, float srcY, float srcWidth, float srcHeight,
        Unit srcUnit, Handle imageAttributes,
        delegate* unmanaged<void*, BOOL> callback = null, void* callbackData = null)
        => GDIPlus.GdipDrawImageRectRect(this, image, destX, destY, destWidth, destHeight, srcX, srcY, srcWidth, srcHeight, srcUnit, imageAttributes, callback, callbackData);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawImagePointsRect(
        GpImage image, scoped ReadOnlySpan<PointF> points, int count,
        float srcX, float srcY, float srcWidth, float srcHeight,
        Unit srcUnit, Handle imageAttributes,
        delegate* unmanaged<void*, BOOL> callback = null, void* callbackData = null)
        => GDIPlus.GdipDrawImagePointsRect(this, image, points, count, srcX, srcY, srcWidth, srcHeight, srcUnit, imageAttributes, callback, callbackData);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawImageFX(
        GpImage image,
        RectF* source, GpMatrix matrix, Handle effect,
        Handle imageAttributes, Unit unit)
        => GDIPlus.GdipDrawImageFX(this, image, source, matrix, effect, imageAttributes, unit);

    #endregion

    #region DrawText

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status MeasureString(
        char* text, int length, GpFont font,
        in RectF layoutRect, GpStringFormat stringFormat, out RectF boundingBox,
        out int codepointsFitted, out int linesFilled)
        => GDIPlus.GdipMeasureString(this, text, length, font, in layoutRect, stringFormat, out boundingBox, out codepointsFitted, out linesFilled);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawString(
        char* text, int length, GpFont font,
        in RectF layoutRect, GpStringFormat stringFormat,
        GpBrush brush)
        => GDIPlus.GdipDrawString(this, text, length, font, in layoutRect, stringFormat, brush);

#if ManagedStrings
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status MeasureString(
        string text, int length, GpFont font,
        in RectF layoutRect, GpStringFormat stringFormat, out RectF boundingBox,
        out int codepointsFitted, out int linesFilled)
        => GDIPlus.GdipMeasureString(this, text, length, font, in layoutRect, stringFormat, out boundingBox, out codepointsFitted, out linesFilled);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status DrawString(
        string text, int length, GpFont font,
        in RectF layoutRect, GpStringFormat stringFormat,
        GpBrush brush)
        => GDIPlus.GdipDrawString(this, text, length, font, in layoutRect, stringFormat, brush);
#endif

    #endregion

    #region Fill

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status Clear(ARGB color)
        => GDIPlus.GdipGraphicsClear(this, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status FillRectangle(GpBrush brush, float x, float y, float width, float height)
        => GDIPlus.GdipFillRectangle(this, brush, x, y, width, height);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status FillPath(GpBrush brush, GpPath path)
        => GDIPlus.GdipFillPath(this, brush, path);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status FillEllipse(GpBrush brush, float x, float y, float width, float height)
        => GDIPlus.GdipFillEllipse(this, brush, x, y, width, height);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status FillPolygon(GpBrush brush, PointF* points, int count, FillMode fillMode)
        => GDIPlus.GdipFillPolygon(this, brush, points, count, fillMode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status FillPie(GpBrush brush, float x, float y, float width, float height, float startAngle, float sweepAngle)
        => GDIPlus.GdipFillPie(this, brush, x, y, width, height, startAngle, sweepAngle);

#if ManagedObjects
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status FillPolygon(GpBrush brush, [In] PointF[] points, int count, FillMode fillMode)
        => GDIPlus.GdipFillPolygon(this, brush, points, count, fillMode);
#endif

    #endregion

    #region Settings

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetSmoothingMode(SmoothingMode smoothingMode)
        => GDIPlus.GdipSetSmoothingMode(this, smoothingMode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetTextRenderingHint(TextRenderingHint hint)
        => GDIPlus.GdipSetTextRenderingHint(this, hint);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetPixelOffsetMode(PixelOffsetMode pixelOffsetMode)
        => GDIPlus.GdipSetPixelOffsetMode(this, pixelOffsetMode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetInterpolationMode(InterpolationMode interpolationMode)
        => GDIPlus.GdipSetInterpolationMode(this, interpolationMode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetWorldTransform(GpMatrix matrix)
        => GDIPlus.GdipSetWorldTransform(this, matrix);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetCompositingMode(CompositingMode compositingMode)
        => GDIPlus.GdipSetCompositingMode(this, compositingMode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetCompositingQuality(CompositingQuality compositingQuality)
        => GDIPlus.GdipSetCompositingQuality(this, compositingQuality);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Status SetPageUnit(Unit unit)
        => GDIPlus.GdipSetPageUnit(this, unit);

    #endregion
}