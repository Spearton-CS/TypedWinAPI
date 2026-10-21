using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL)]
    public static partial Status GdipTranslateWorldTransform(GpGraphics graphics, float dx, float dy, MatrixOrder order);

    [LibraryImport(DLL)]
    public static partial Status GdipScaleWorldTransform(GpGraphics graphics, float sx, float sy, MatrixOrder order);

    [LibraryImport(DLL)]
    public static partial Status GdipRotateWorldTransform(GpGraphics graphics, float angle, MatrixOrder order);

    [LibraryImport(DLL)]
    public static partial Status GdipResetWorldTransform(GpGraphics graphics);
}