using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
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
}