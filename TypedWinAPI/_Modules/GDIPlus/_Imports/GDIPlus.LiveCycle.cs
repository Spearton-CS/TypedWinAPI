using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    #region Create

    [LibraryImport(DLL, EntryPoint = "GdipCreateFromHDC")]
    public static partial Status CreateFromHDC(DeviceContextHandle hdc, out GraphicsHandle graphics);

    [LibraryImport(DLL, EntryPoint = "GdipCreateBitmapFromHBITMAP")]
    public static partial Status CreateBitmapFrom(GDI32.BitmapHandle hbm, GDI32.PaletteHandle hpal, out BitmapHandle bitmap);
    [LibraryImport(DLL, EntryPoint = "GdipCreateBitmapFromScan0")]
    public static partial Status CreateBitmapFrom(
        int width, int height,
        int stride, PixelFormat format,
        byte* scan0, out BitmapHandle bitmap);

    /// <summary> Creates a pen object with a specified color and width. </summary>
    [LibraryImport(DLL, EntryPoint = "GdipCreatePen1")]
    public static partial Status CreatePen(ColorBGRA color, float width, Unit unit, out PenHandle pen);

    /// <summary> Creates a solid color brush. </summary>
    [LibraryImport(DLL, EntryPoint = "GdipCreateSolidFill")]
    public static partial Status CreateSolidBrush(ColorBGRA color, out BrushHandle brush);
    [LibraryImport(DLL, EntryPoint = "GdipCreateLineBrush")]
    public static partial Status CreateLineBrush(
        in Point32F pt1, in Point32F pt2,
        ColorBGRA color1, ColorBGRA color2,
        WrapMode wrapMode, out BrushHandle brush);

    [LibraryImport(DLL, EntryPoint = "GdipCreateFontFamilyFromName")]
    public static partial Status CreateFontFamilyFromName(char* name, FontCollectionHandle fontCollection, out FontFamilyHandle fontFamily);
#if ManagedStrings
    [LibraryImport(DLL, EntryPoint = "GdipCreateFontFamilyFromName", StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status CreateFontFamilyFromName(string name, FontCollectionHandle fontCollection, out FontFamilyHandle fontFamily);
#endif

    [LibraryImport(DLL, EntryPoint = "GdipCreateFont")]
    public static partial Status CreateFont(
        FontFamilyHandle fontFamily,
        float emSize, FontStyle style, Unit unit,
        out FontHandle font);

    [LibraryImport(DLL, EntryPoint = "GdipCreatePath")]
    public static partial Status CreatePath(FillMode fillMode, out PathHandle path);

    [LibraryImport(DLL, EntryPoint = "GdipCreateStringFormat")]
    public static partial Status CreateStringFormat(StringFormatAttributes formatAttributes, Kernel32.LanguageId language, out StringFormatHandle format);

    [LibraryImport(DLL, EntryPoint = "GdipCreateMatrix")]
    public static partial Status CreateMatrix(out MatrixHandle matrix);

    #endregion

    #region Load

    [LibraryImport(DLL, EntryPoint = "GdipLoadImageFromFile")]
    public static partial Status LoadImageFromFile(char* filename, out ImageHandle image);
#if ManagedStrings
    [LibraryImport(DLL, EntryPoint = "GdipLoadImageFromFile", StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status LoadImageFromFile(string filename, out ImageHandle image);
#endif

#endregion

    #region Delete

    [LibraryImport(DLL, EntryPoint = "GdipDeleteGraphics")]
    public static partial Status DeleteGraphics(GraphicsHandle graphics);

    /// <summary> Cleans up the pen object and releases its native memory. </summary>
    [LibraryImport(DLL, EntryPoint = "GdipDeletePen")]
    public static partial Status DeletePen(PenHandle pen);

    /// <summary> Cleans up the brush object. </summary>
    [LibraryImport(DLL, EntryPoint = "GdipDeleteBrush")]
    public static partial Status DeleteBrush(BrushHandle brush);

    [LibraryImport(DLL, EntryPoint = "GdipDeleteFont")]
    public static partial Status DeleteFont(FontHandle font);

    [LibraryImport(DLL, EntryPoint = "GdipDeleteFontFamily")]
    public static partial Status DeleteFontFamily(FontFamilyHandle fontFamily);

    [LibraryImport(DLL, EntryPoint = "GdipDeletePath")]
    public static partial Status DeletePath(PathHandle path);

    [LibraryImport(DLL, EntryPoint = "GdipDeleteStringFormat")]
    public static partial Status DeleteStringFormat(StringFormatHandle format);

    [LibraryImport(DLL, EntryPoint = "GdipDeleteMatrix")]
    public static partial Status DeleteMatrix(MatrixHandle matrix);

    #endregion

    #region Dispose

    [LibraryImport(DLL, EntryPoint = "GdipDisposeImage")]
    public static partial Status DisposeImage(ImageHandle image);

    #endregion
}