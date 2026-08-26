using System.Runtime.CompilerServices;

namespace TypedWinAPI.GDI32;

unsafe partial struct GraphicsHandle : IDisposable
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static GraphicsHandle CreateCompatible(DeviceContextHandle hdc)
        => (GraphicsHandle)GDI32.CreateCompatibleDeviceContext(hdc);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Dispose() => GDI32.DeleteDeviceContext(this);

    #region Transfer

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 BitBlockTransfer(
        DeviceContextHandle hdcDest, int xDest, int yDest, int w, int h,
        int xSrc, int ySrc, TernaryRasterOperations rop)
        => GDI32.BitBlockTransfer(hdcDest, xDest, yDest, w, h, this, xSrc, ySrc, rop);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 PatternBlockTransfer(int x, int y, int w, int h, TernaryRasterOperations rop)
        => GDI32.PatternBlockTransfer(this, x, y, w, h, rop);

    #endregion

    #region Settings

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BackgroundMode SetBackgroundMode(BackgroundMode mode)
        => GDI32.SetBackgroundMode(this, mode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 MoveTo(int x, int y, out Point32 lpPoint)
        => GDI32.MoveTo(this, x, y, out lpPoint);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 MoveTo(int x, int y) => GDI32.MoveTo(this, x, y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ColorRGBX SetTextColor(ColorRGBX crColor)
        => GDI32.SetTextColor(this, crColor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ObjectHandle SelectObject(PenHandle pen)
        => GDI32.SelectObject(this, pen);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ObjectHandle SelectObject(BrushHandle brush)
        => GDI32.SelectObject(this, brush);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ObjectHandle SelectObject(FontHandle font)
        => GDI32.SelectObject(this, font);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ObjectHandle SelectObject(BitmapHandle bmp)
        => GDI32.SelectObject(this, bmp);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ObjectHandle SelectObject(RegionHandle rgn)
        => GDI32.SelectObject(this, rgn);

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
    public readonly Bool32 TextOut(int x, int y, char* lpString, int len)
        => GDI32.TextOut(this, x, y, lpString, len);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 GetTextExtentPoint(char* lpString, int len, out Size32 lpSize)
        => GDI32.GetTextExtentPoint(this, lpString, len, out lpSize);

#if ManagedStrings
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 TextOut(int x, int y, string lpString, int len)
        => GDI32.TextOut(this, x, y, lpString, len);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Bool32 GetTextExtentPoint(string lpString, int len, out Size32 lpSize)
        => GDI32.GetTextExtentPoint(this, lpString, len, out lpSize);
#endif

    #endregion
}