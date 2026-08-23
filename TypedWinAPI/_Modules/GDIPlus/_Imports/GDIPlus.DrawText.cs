using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipMeasureString", StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status MeasureString(
        GraphicsHandle graphics,
        string text, int length, FontHandle font,
        in RectF layoutRect, StringFormatHandle stringFormat, out RectF boundingBox,
        out int codepointsFitted, out int linesFilled);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDrawString", StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status DrawString(
        GraphicsHandle graphics,
        string text, int length, FontHandle font,
        in RectF layoutRect, StringFormatHandle stringFormat,
        BrushHandle brush);
#endif

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipMeasureString")]
    public static partial Status MeasureString(
        GraphicsHandle graphics,
        char* text, int length, FontHandle font,
        in RectF layoutRect, StringFormatHandle stringFormat, out RectF boundingBox,
        out int codepointsFitted, out int linesFilled);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDrawString")]
    public static partial Status DrawString(
        GraphicsHandle graphics,
        char* text, int length, FontHandle font,
        in RectF layoutRect, StringFormatHandle stringFormat,
        BrushHandle brush);
}