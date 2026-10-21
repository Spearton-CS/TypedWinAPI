using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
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
}