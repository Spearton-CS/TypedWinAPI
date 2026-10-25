using System.Runtime.InteropServices;

using TypedWinAPI.GDI32;

namespace TypedWinAPI.MSimg32;

public static unsafe partial class MSimg32
{
    public const string DLL = "msimg32.dll";

    #region Transparency & Gradients

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL AlphaBlend(
        HDC hdcDest,
        int xDest, int yDest, int wDest, int hDest,
        HDC hdcSrc,
        int xSrc, int ySrc, int wSrc, int hSrc,
        BLENDFUNCTION blendFunction);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL TransparentBlt(
        HDC hdcDest,
        int xDest, int yDest, int wDest, int hDest,
        HDC hdcSrc,
        int xSrc, int ySrc, int wSrc, int hSrc,
        COLORREF crTransparent);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GradientFill(
        HDC hdc,
        TRIVERTEX* pVertex,
        uint nVertex,
        GRADIENT_RECT* pMesh,
        uint nMesh,
        GradientFillMode dwMode);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GradientFill(
        HDC hdc,
        TRIVERTEX* pVertex,
        uint nVertex,
        GRADIENT_TRIANGLE* pMesh,
        uint nMesh,
        GradientFillMode dwMode);

#if ManagedObjects
    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GradientFill(
        HDC hdc,
        [In] TRIVERTEX[] pVertex,
        uint nVertex,
        [In] GRADIENT_RECT[] pMesh,
        uint nMesh,
        GradientFillMode dwMode);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GradientFill(
        HDC hdc,
        [In] TRIVERTEX[] pVertex,
        uint nVertex,
        [In] GRADIENT_TRIANGLE[] pMesh,
        uint nMesh,
        GradientFillMode dwMode);
#endif

    #endregion
}