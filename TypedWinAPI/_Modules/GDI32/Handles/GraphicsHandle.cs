using System.Runtime.CompilerServices;

namespace TypedWinAPI.GDI32;

unsafe partial struct GraphicsHandle : IDisposable
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static GraphicsHandle CreateCompatible(HDC hdc)
        => (GraphicsHandle)GDI32.CreateCompatibleDC(hdc);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Dispose() => GDI32.DeleteDC(this);

    #region Transfer

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL BitBlt(
        HDC hdcDest, int xDest, int yDest, int w, int h,
        int xSrc, int ySrc, TernaryRasterOperations rop)
        => GDI32.BitBlt(hdcDest, xDest, yDest, w, h, this, xSrc, ySrc, rop);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL PatBlt(int x, int y, int w, int h, TernaryRasterOperations rop)
        => GDI32.PatBlt(this, x, y, w, h, rop);

    #endregion

    #region Settings

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BackgroundMode SetBackgroundMode(BackgroundMode mode)
        => GDI32.SetBkMode(this, mode);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL MoveToEx(int x, int y, out POINT lpPoint)
        => GDI32.MoveToEx(this, x, y, out lpPoint);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL MoveToEx(int x, int y) => GDI32.MoveToEx(this, x, y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly COLORREF SetTextColor(COLORREF crColor)
        => GDI32.SetTextColor(this, crColor);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly HGDIOBJ SelectObject(HGDIOBJ obj)
        => GDI32.SelectObject(this, obj);

    #endregion

    #region Draw

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL Rectangle(int left, int top, int right, int bottom)
        => GDI32.Rectangle(this, left, top, right, bottom);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL LineTo(int x, int y) => GDI32.LineTo(this, x, y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL Ellipse(int left, int top, int right, int bottom)
        => GDI32.Ellipse(this, left, top, right, bottom);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL TextOutW(int x, int y, char* lpString, int len)
        => GDI32.TextOutW(this, x, y, lpString, len);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL GetTextExtentPoint32W(char* lpString, int len, out SIZE lpSize)
        => GDI32.GetTextExtentPoint32W(this, lpString, len, out lpSize);

#if ManagedStrings
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL TextOutW(int x, int y, string lpString, int len)
        => GDI32.TextOutW(this, x, y, lpString, len);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly BOOL GetTextExtentPoint32W(string lpString, int len, out SIZE lpSize)
        => GDI32.GetTextExtentPoint32W(this, lpString, len, out lpSize);
#endif

    #endregion
}