using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI.GDI32;

unsafe partial struct GraphicsHandle : IDisposable
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static GraphicsHandle CreateCompatible(DeviceContextHandle hdc)
        => (GraphicsHandle)GDI32.CreateCompatibleDC(hdc);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Dispose() => GDI32.DeleteDC(this);

    #region Transfer

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 BitBlt(
        DeviceContextHandle hdcDest, int xDest, int yDest, int w, int h,
        int xSrc, int ySrc, TernaryRasterOperations rop)
        => GDI32.BitBlt(hdcDest, xDest, yDest, w, h, this, xSrc, ySrc, rop);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 PatBlt(int x, int y, int w, int h, TernaryRasterOperations rop)
        => GDI32.PatBlt(this, x, y, w, h, rop);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 StretchBlt(
        int xDest, int yDest, int wDest, int hDest,
        DeviceContextHandle hdcSrc, int xSrc, int ySrc, int wSrc, int hSrc, TernaryRasterOperations rop)
        => GDI32.StretchBlt(this, xDest, yDest, wDest, hDest, hdcSrc, xSrc, ySrc, wSrc, hSrc, rop);

    #endregion

    #region State

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int Save() => GDI32.SaveDC(this);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 Restore(int nSavedDC) => GDI32.RestoreDC(this, nSavedDC);

    #endregion

    #region Settings

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BackgroundMode SetBackgroundMode(BackgroundMode mode)
        => GDI32.SetBkMode(this, mode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 MoveToEx(int x, int y, out Point32 lpPoint)
        => GDI32.MoveToEx(this, x, y, out lpPoint);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 MoveToEx(int x, int y) => GDI32.MoveToEx(this, x, y, null);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ColorRGBX SetTextColor(ColorRGBX crColor)
        => GDI32.SetTextColor(this, crColor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly GDIObjectHandle SelectObject(GDIObjectHandle obj)
        => GDI32.SelectObject(this, obj);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ColorRGBX SetBkColor(ColorRGBX color)
        => GDI32.SetBkColor(this, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ColorRGBX SetDCBrushColor(ColorRGBX color)
        => GDI32.SetDCBrushColor(this, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ColorRGBX SetDCPenColor(ColorRGBX color)
        => GDI32.SetDCPenColor(this, color);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int SetStretchBltMode(StretchBltMode mode)
        => GDI32.SetStretchBltMode(this, mode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint SetTextAlign(TextAlignFlags align)
        => GDI32.SetTextAlign(this, align);

    #endregion

    #region Draw

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 Rectangle(int left, int top, int right, int bottom)
        => GDI32.Rectangle(this, left, top, right, bottom);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 LineTo(int x, int y) => GDI32.LineTo(this, x, y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 Ellipse(int left, int top, int right, int bottom)
        => GDI32.Ellipse(this, left, top, right, bottom);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 RoundRect(int left, int top, int right, int bottom, int width, int height)
        => GDI32.RoundRect(this, left, top, right, bottom, width, height);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 Polygon(Point32* apt, int cpt) => GDI32.Polygon(this, apt, cpt);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 Polyline(Point32* apt, int cpt) => GDI32.Polyline(this, apt, cpt);

#if ManagedObjects
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 Polygon([In] Point32[] apt, int cpt) => GDI32.Polygon(this, apt, cpt);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 Polyline([In] Point32[] apt, int cpt) => GDI32.Polyline(this, apt, cpt);
#endif

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 TextOutW(int x, int y, char* lpString, int len)
        => GDI32.TextOutW(this, x, y, lpString, len);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 GetTextExtentPoint32W(char* lpString, int len, out Size32 lpSize)
        => GDI32.GetTextExtentPoint32W(this, lpString, len, out lpSize);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 ExtTextOutW(int x, int y, ExtTextOutOptions options, Rectangle32* lprect, char* lpString, uint c, int* lpDx)
        => GDI32.ExtTextOutW(this, x, y, options, lprect, lpString, c, lpDx);

#if ManagedStrings
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 TextOutW(int x, int y, string lpString, int len)
        => GDI32.TextOutW(this, x, y, lpString, len);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 GetTextExtentPoint32W(string lpString, int len, out Size32 lpSize)
        => GDI32.GetTextExtentPoint32W(this, lpString, len, out lpSize);
#endif

    #endregion
}