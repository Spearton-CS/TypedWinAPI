using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    /// <summary> Sets the rendering quality (Antialiasing). </summary>
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipSetSmoothingMode")]
    public static partial Status SetSmoothingMode(GraphicsHandle graphics, SmoothingMode smoothingMode);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipSetTextRenderingHint")]
    public static partial Status SetTextRenderingHint(GraphicsHandle graphics, TextRenderingHint hint);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipSetPixelOffsetMode")]
    public static partial Status SetPixelOffsetMode(GraphicsHandle graphics, PixelOffsetMode pixelOffsetMode);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipSetInterpolationMode")]
    public static partial Status SetInterpolationMode(GraphicsHandle graphics, InterpolationMode interpolationMode);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipSetWorldTransform")]
    public static partial Status SetWorldTransform(GraphicsHandle graphics, MatrixHandle matrix);
}