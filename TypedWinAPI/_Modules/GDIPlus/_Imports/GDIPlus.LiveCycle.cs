using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    #region Create

    [LibraryImport(DLL)]
    public static partial Status GdipCreateFromHDC(HDC hdc, out GpGraphics graphics);

    [LibraryImport(DLL)]
    public static partial Status GdipCreateBitmapFromHBITMAP(GDI32.HBITMAP hbm, GDI32.HPALETTE hpal, out GpBitmap bitmap);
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

    [LibraryImport(DLL)]
    public static partial Status GdipCloneBrush(GpBrush brush, out GpBrush cloneBrush);

    [LibraryImport(DLL)]
    public static partial Status GdipClonePen(GpPen pen, out GpPen clonePen);
}