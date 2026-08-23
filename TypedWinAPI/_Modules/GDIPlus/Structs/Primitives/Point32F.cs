using System.Numerics;
using System.Runtime.CompilerServices;

using TupleF = (float X, float Y);
using TupleI = (int X, int Y);

namespace TypedWinAPI.GDIPlus;

partial struct Point32F :
    IEquatable<Point32>, IEqualityOperators<Point32F, Point32, bool>,
    IEquatable<TupleF>, IEqualityOperators<Point32F, TupleF, bool>,
    IEquatable<TupleI>, IEqualityOperators<Point32F, TupleI, bool>
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out float x, out float y)
    {
        x = X; y = Y;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(Point32 other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Point32F a, Point32 b) => a.X == b.X && a.Y == b.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Point32F a, Point32 b) => a.X != b.X || a.Y != b.Y;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(TupleF other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Point32F a, TupleF b) => a.X == b.X && a.Y == b.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Point32F a, TupleF b) => a.X != b.X || a.Y != b.Y;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(TupleI other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Point32F a, TupleI b) => a.X == b.X && a.Y == b.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Point32F a, TupleI b) => a.X != b.X || a.Y != b.Y;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Point32F(Point32 pt) => new(pt.X, pt.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Point32(Point32F pt) => new((int)pt.X, (int)pt.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Point32F(TupleF tuple) => new(tuple.X, tuple.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TupleF(Point32F pt) => (pt.X, pt.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Point32F(TupleI tuple) => new(tuple.X, tuple.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TupleI(Point32F pt) => ((int)pt.X, (int)pt.Y);
}