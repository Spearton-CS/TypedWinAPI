using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    /// <summary> Sets the rendering quality (Antialiasing). </summary>
    [LibraryImport(DLL, EntryPoint = "GdipSetSmoothingMode")]
    public static partial Status SetSmoothingMode(GraphicsHandle graphics, SmoothingMode smoothingMode);

    [LibraryImport(DLL, EntryPoint = "GdipSetTextRenderingHint")]
    public static partial Status SetTextRenderingHint(GraphicsHandle graphics, TextRenderingHint hint);

    [LibraryImport(DLL, EntryPoint = "GdipSetPixelOffsetMode")]
    public static partial Status SetPixelOffsetMode(GraphicsHandle graphics, PixelOffsetMode pixelOffsetMode);

    [LibraryImport(DLL, EntryPoint = "GdipSetInterpolationMode")]
    public static partial Status SetInterpolationMode(GraphicsHandle graphics, InterpolationMode interpolationMode);

    [LibraryImport(DLL, EntryPoint = "GdipSetWorldTransform")]
    public static partial Status SetWorldTransform(GraphicsHandle graphics, MatrixHandle matrix);
}