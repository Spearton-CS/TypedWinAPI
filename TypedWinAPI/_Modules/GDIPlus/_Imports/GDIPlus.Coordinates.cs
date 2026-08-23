using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipTranslateWorldTransform")]
    public static partial Status TranslateWorldTransform(GraphicsHandle graphics, float dx, float dy, MatrixOrder order);

    [LibraryImport(DLL, SetLastError = true, EntryPoint = "GdipScaleWorldTransform")]
    public static partial Status ScaleWorldTransform(GraphicsHandle graphics, float sx, float sy, MatrixOrder order);
}