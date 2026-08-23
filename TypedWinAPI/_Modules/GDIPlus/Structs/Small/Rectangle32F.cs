using System.Runtime.CompilerServices;
using System.Numerics;

using TupleI = (int X, int Y, int Width, int Height);
using TupleF = (float X, float Y, float Width, float Height);

namespace TypedWinAPI.GDIPlus;

[SkipLocalsInit]
partial struct Rectangle32F :
    IEquatable<Rectangle32>, IEqualityOperators<Rectangle32F, Rectangle32, bool>,
    IEquatable<TupleF>, IEqualityOperators<Rectangle32F, TupleF, bool>,
    IEquatable<TupleI>, IEqualityOperators<Rectangle32F, TupleI, bool>
{
    #region Constructor & Deconstructor

    public Rectangle32F()
    {
        X = 0; Y = 0; Width = 0; Height = 0;
    }
    public Rectangle32F(float x, float y, float w, float h)
    {
        X = x; Y = y; Width = w; Height = h;
    }
    public Rectangle32F(Point32F l, float w, float h)
    {
        Location = l; Width = w; Height = h;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out float x, out float y, out float w, out float h)
    {
        x = X; y = Y; w = Width; h = Height;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out Point32F l, out float w, out float h)
    {
        l = Location; w = Width; h = Height;
    }

    #endregion

    #region Equality

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(Rectangle32 other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Rectangle32F a, Rectangle32 b) => a.X == b.X && a.Y == b.Y && a.Width == b.Width && a.Height == b.Height;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Rectangle32F a, Rectangle32 b) => a.X != b.X || a.Y != b.Y || a.Width != b.Width || a.Height != b.Height;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(TupleF other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Rectangle32F a, TupleF b) => a.X == b.X && a.Y == b.Y && a.Width == b.Width && a.Height == b.Height;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Rectangle32F a, TupleF b) => a.X != b.X || a.Y != b.Y || a.Width != b.Width || a.Height != b.Height;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(TupleI other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Rectangle32F a, TupleI b) => a.X == b.X && a.Y == b.Y && a.Width == b.Width && a.Height == b.Height;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Rectangle32F a, TupleI b) => a.X != b.X || a.Y != b.Y || a.Width != b.Width || a.Height != b.Height;

    #endregion

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Rectangle32F(Rectangle32 rect) => new(rect.Location, rect.Width, rect.Height);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Rectangle32(Rectangle32F rect) => new((int)rect.X, (int)rect.Y, (int)(rect.X + rect.Width), (int)(rect.Y + rect.Height));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Rectangle32F(TupleF tuple) => new(tuple.X, tuple.Y, tuple.Width, tuple.Height);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TupleF(Rectangle32F rect) => (rect.X, rect.Y, rect.Width, rect.Height);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Rectangle32F(TupleI tuple) => new(tuple.X, tuple.Y, tuple.Width, tuple.Height);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TupleI(Rectangle32F rect) => ((int)rect.X, (int)rect.Y, (int)rect.Width, (int)rect.Height);

    #endregion
}