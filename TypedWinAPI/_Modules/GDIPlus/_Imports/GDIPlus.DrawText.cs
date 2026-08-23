using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipMeasureString", StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status MeasureString(
        GraphicsHandle graphics,
        string text, int length, FontHandle font,
        in Rectangle32F layoutRect, StringFormatHandle stringFormat, out Rectangle32F boundingBox,
        out int codepointsFitted, out int linesFilled);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDrawString", StringMarshalling = StringMarshalling.Utf16)]
    public static partial Status DrawString(
        GraphicsHandle graphics,
        string text, int length, FontHandle font,
        in Rectangle32F layoutRect, StringFormatHandle stringFormat,
        BrushHandle brush);
#endif

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipMeasureString")]
    public static partial Status MeasureString(
        GraphicsHandle graphics,
        char* text, int length, FontHandle font,
        in Rectangle32F layoutRect, StringFormatHandle stringFormat, out Rectangle32F boundingBox,
        out int codepointsFitted, out int linesFilled);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipDrawString")]
    public static partial Status DrawString(
        GraphicsHandle graphics,
        char* text, int length, FontHandle font,
        in Rectangle32F layoutRect, StringFormatHandle stringFormat,
        BrushHandle brush);
}