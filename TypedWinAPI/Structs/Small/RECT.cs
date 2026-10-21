using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI;

partial struct RECT
{
    [FieldOffset(0)] public readonly POINT Location;
    [FieldOffset(0)] public readonly int X;
    [FieldOffset(4)] public readonly int Y;

    /// <summary> Gets the width of the rectangle (Right - Left). </summary>
    public readonly int Width
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => right - left;
    }
    /// <summary> Gets the height of the rectangle (Bottom - Top). </summary>
    public readonly int Height
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => bottom - top;
    }
    /// <summary> Gets the dimensions of the rectangle as a <see cref="SIZE"/>. </summary>
    public readonly SIZE Size
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(Width, Height);
    }

    /// <summary> Creates a new <see cref="Rectangle"/> from the specified position and dimensions. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RECT FromXYWH(int x, int y, int width, int height) => new(x, y, x + width, y + height);
    /// <summary> Deconstructs the rectangle into its X, Y, Width, and Height components. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void ToXYWH(out int x, out int y, out int width, out int height)
    {
        x = X; y = Y;
        width = Width; height = Height;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out int left, out int top, out int right, out int bottom)
    {
        left = this.left; top = this.top;
        right = this.right; bottom = this.bottom;
    }
}