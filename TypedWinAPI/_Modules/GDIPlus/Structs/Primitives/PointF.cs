using System.Numerics;
using System.Runtime.CompilerServices;

using TupleF = (float X, float Y);
using TupleI = (int X, int Y);

namespace TypedWinAPI.GDIPlus;

partial struct PointF :
    IEquatable<POINT>, IEqualityOperators<PointF, POINT, bool>,
    IEquatable<TupleF>, IEqualityOperators<PointF, TupleF, bool>,
    IEquatable<TupleI>, IEqualityOperators<PointF, TupleI, bool>
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out float x, out float y)
    {
        x = X; y = Y;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(POINT other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(PointF a, POINT b) => a.X == b.x && a.Y == b.y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(PointF a, POINT b) => a.X != b.x || a.Y != b.y;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(TupleF other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(PointF a, TupleF b) => a.X == b.X && a.Y == b.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(PointF a, TupleF b) => a.X != b.X || a.Y != b.Y;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(TupleI other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(PointF a, TupleI b) => a.X == b.X && a.Y == b.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(PointF a, TupleI b) => a.X != b.X || a.Y != b.Y;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator PointF(POINT pt) => new(pt.x, pt.y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator POINT(PointF pt) => new((int)pt.X, (int)pt.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator PointF(TupleF tuple) => new(tuple.X, tuple.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TupleF(PointF pt) => (pt.X, pt.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator PointF(TupleI tuple) => new(tuple.X, tuple.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TupleI(PointF pt) => ((int)pt.X, (int)pt.Y);
}