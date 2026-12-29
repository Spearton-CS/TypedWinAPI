using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI;

partial struct Rectangle32
{
    /// <summary>
    /// <see cref="Left"/> and <see cref="Top"/> as <see cref="Point32"/>
    /// </summary>
    [FieldOffset(0)] public readonly Point32 Location;
    /// <summary>
    /// <see cref="Left"/>
    /// </summary>
    [FieldOffset(0)] public readonly int X;
    /// <summary>
    /// <see cref="Top"/>
    /// </summary>
    [FieldOffset(4)] public readonly int Y;

    /// <summary>
    /// <see cref="Right"/> - <see cref="Left"/>
    /// </summary>
    public readonly int Width
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Right - Left;
    }
    /// <summary>
    /// <see cref="Bottom"/> - <see cref="Top"/>
    /// </summary>
    public readonly int Height
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Bottom - Top;
    }
    /// <summary>
    /// Construct of <see cref="Size32"/> using <see cref="Width"/> and <see cref="Height"/>
    /// </summary>
    public readonly Size32 Size
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(Width, Height);
    }

    /// <summary>
    /// Creates a new <see cref="Rectangle32"/> from the specified position and dimensions.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rectangle32 FromXYWH(int x, int y, int width, int height) => new(x, y, x + width, y + height);
    /// <summary>
    /// Deconstructs tthis <see cref="Rectangle32"/> into its X, Y, Width, and Height components.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void ToXYWH(out int x, out int y, out int width, out int height)
    {
        x = X; y = Y;
        width = Width; height = Height;
    }
    /// <summary>
    /// Deconstructs this <see cref="Rectangle32"/> into its left, top, right and bottom components.
    /// </summary>
    /// <param name="left"></param>
    /// <param name="top"></param>
    /// <param name="right"></param>
    /// <param name="bottom"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out int left, out int top, out int right, out int bottom)
    {
        left = this.Left; top = this.Top;
        right = this.Right; bottom = this.Bottom;
    }
}