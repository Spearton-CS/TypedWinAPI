using System.Runtime.InteropServices;

namespace TypedWinAPI.MSimg32;

public static unsafe partial class MSimg32
{
    public const string DLL = "msimg32.dll";

    #region Transparency

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL AlphaBlend(
        HDC hdcDest,
        int xDest, int yDest, int wDest, int hDest,
        HDC hdcSrc,
        int xSrc, int ySrc, int wSrc, int hSrc,
        BLENDFUNCTION blendFunction);

    #endregion

}