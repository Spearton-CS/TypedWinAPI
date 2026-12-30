using System.Runtime.CompilerServices;
using System.Numerics;

using TupleI = (int X, int Y, int Width, int Height);

namespace TypedWinAPI.GDIPlus;

[SkipLocalsInit]
partial struct GpRectangle32 :
    IEquatable<Rectangle32>, IEqualityOperators<GpRectangle32, Rectangle32, bool>,
    IEquatable<TupleI>, IEqualityOperators<GpRectangle32, TupleI, bool>
{
    #region Constructor & Deconstructor

    public GpRectangle32()
    {
        X = 0; Y = 0; Width = 0; Height = 0;
    }
    public GpRectangle32(int x, int y, int w, int h)
    {
        X = x; Y = y; Width = w; Height = h;
    }
    public GpRectangle32(Point32 l, int w, int h)
    {
        Location = l; Width = w; Height = h;
    }
    public GpRectangle32(Point32 l, Size32 s)
    {
        Location = l; Size = s;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out int x, out int y, out int w, out int h)
    {
        x = X; y = Y; w = Width; h = Height;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out Point32 l, out int w, out int h)
    {
        l = Location; w = Width; h = Height;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out Point32 l, out Size32 s)
    {
        l = Location; s = Size;
    }

    #endregion

    #region Equality

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(Rectangle32 other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(GpRectangle32 a, Rectangle32 b) => a.X == b.X && a.Y == b.Y && a.Width == b.Width && a.Height == b.Height;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(GpRectangle32 a, Rectangle32 b) => a.X != b.X || a.Y != b.Y || a.Width != b.Width || a.Height != b.Height;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(TupleI other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(GpRectangle32 a, TupleI b) => a.X == b.X && a.Y == b.Y && a.Width == b.Width && a.Height == b.Height;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(GpRectangle32 a, TupleI b) => a.X != b.X || a.Y != b.Y || a.Width != b.Width || a.Height != b.Height;

    #endregion

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator GpRectangle32(Rectangle32 rect) => new(rect.Location, rect.Width, rect.Height);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Rectangle32(GpRectangle32 rect) => new(rect.X, rect.Y, (rect.X + rect.Width), (rect.Y + rect.Height));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator GpRectangle32(TupleI tuple) => new(tuple.X, tuple.Y, tuple.Width, tuple.Height);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TupleI(GpRectangle32 rect) => (rect.X, rect.Y, rect.Width, rect.Height);

    #endregion
}