using System.Runtime.InteropServices;

using TypedWinAPI.GDI32;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    #region Create

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreateFromHDC")]
    public static partial Status CreateFromHDC(DeviceContextHandle hdc, out GraphicsHandle graphics);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreateBitmapFromHBITMAP")]
    public static partial Status CreateBitmapFrom(GDI32.BitmapHandle hbm, GDI32.PaletteHandle hpal, out BitmapHandle bitmap);
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreateBitmapFromScan0")]
    public static partial Status CreateBitmapFrom(
        int width, int height,
        int stride, PixelFormat format,
        byte* scan0, out BitmapHandle bitmap);

    /// <summary> Creates a pen object with a specified color and width. </summary>
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreatePen1")]
    public static partial Status CreatePen(ColorBGRA color, float width, Unit unit, out PenHandle pen);

    /// <summary> Creates a solid color brush. </summary>
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreateSolidFill")]
    public static partial Status CreateSolidBrush(ColorBGRA color, out BrushHandle brush);
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreateLineBrushI")]
    public static partial Status CreateLineBrush(
        in Point32 pt1, in Point32 pt2,
        ColorBGRA color1, ColorBGRA color2,
        WrapMode wrapMode, out BrushHandle brush);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreateFontFamilyFromName")]
    public static partial Status CreateFontFamilyFromName(char* name, FontCollectionHandle fontCollection, out FontFamilyHandle fontFamily);
#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreateFontFamilyFromName", StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status CreateFontFamilyFromName(string name, FontCollectionHandle fontCollection, out FontFamilyHandle fontFamily);
#endif

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreateFont")]
    public static partial Status CreateFont(
        FontFamilyHandle fontFamily,
        float emSize, FontStyle style, Unit unit,
        out FontHandle font);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreatePath")]
    public static partial Status CreatePath(FillMode fillMode, out PathHandle path);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreateStringFormat")]
    public static partial Status CreateStringFormat(StringFormatAttributes formatAttributes, Kernel32.LanguageId language, out StringFormatHandle format);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipCreateMatrix")]
    public static partial Status CreateMatrix(out MatrixHandle matrix);

    #endregion

    #region Load

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipLoadImageFromFile")]
    public static partial Status LoadImageFromFile(char* filename, out ImageHandle image);
#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipLoadImageFromFile", StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status LoadImageFromFile(string filename, out ImageHandle image);
#endif

#endregion

    #region Delete

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDeleteGraphics")]
    public static partial Status DeleteGraphics(GraphicsHandle graphics);

    /// <summary> Cleans up the pen object and releases its native memory. </summary>
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDeletePen")]
    public static partial Status DeletePen(PenHandle pen);

    /// <summary> Cleans up the brush object. </summary>
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDeleteBrush")]
    public static partial Status DeleteBrush(BrushHandle brush);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDeleteFont")]
    public static partial Status DeleteFont(FontHandle font);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDeleteFontFamily")]
    public static partial Status DeleteFontFamily(FontFamilyHandle fontFamily);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDeletePath")]
    public static partial Status DeletePath(PathHandle path);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDeleteStringFormat")]
    public static partial Status DeleteStringFormat(StringFormatHandle format);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDeleteMatrix")]
    public static partial Status DeleteMatrix(MatrixHandle matrix);

    #endregion

    #region Dispose

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDisposeImage")]
    public static partial Status DisposeImage(ImageHandle image);

    #endregion
}