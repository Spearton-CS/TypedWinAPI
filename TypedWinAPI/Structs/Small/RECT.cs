using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI;

partial struct RECT
{
    /// <summary>
    /// <see cref="left"/> and <see cref="top"/> as <see cref="POINT"/>
    /// </summary>
    [FieldOffset(0)] public readonly POINT Location;
    /// <summary>
    /// <see cref="left"/>
    /// </summary>
    [FieldOffset(0)] public readonly int X;
    /// <summary>
    /// <see cref="top"/>
    /// </summary>
    [FieldOffset(4)] public readonly int Y;

    /// <summary>
    /// <see cref="right"/> - <see cref="left"/>
    /// </summary>
    public readonly int Width
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => right - left;
    }
    /// <summary>
    /// <see cref="bottom"/> - <see cref="top"/>
    /// </summary>
    public readonly int Height
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => bottom - top;
    }
    /// <summary>
    /// Construct of <see cref="SIZE"/> using <see cref="Width"/> and <see cref="Height"/>
    /// </summary>
    public readonly SIZE Size
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(Width, Height);
    }

    /// <summary>
    /// Creates a new <see cref="RECT"/> from the specified position and dimensions.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RECT FromXYWH(int x, int y, int width, int height) => new(x, y, x + width, y + height);
    /// <summary>
    /// Deconstructs tthis <see cref="RECT"/> into its X, Y, Width, and Height components.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void ToXYWH(out int x, out int y, out int width, out int height)
    {
        x = X; y = Y;
        width = Width; height = Height;
    }
    /// <summary>
    /// Deconstructs this <see cref="RECT"/> into its left, top, right and bottom components.
    /// </summary>
    /// <param name="left"></param>
    /// <param name="top"></param>
    /// <param name="right"></param>
    /// <param name="bottom"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out int left, out int top, out int right, out int bottom)
    {
        left = this.left; top = this.top;
        right = this.right; bottom = this.bottom;
    }
}