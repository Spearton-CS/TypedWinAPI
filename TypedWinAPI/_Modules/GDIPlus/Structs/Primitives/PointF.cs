using System.Runtime.CompilerServices;

using TupleF = (float X, float Y);
using TupleI = (int X, int Y);

namespace TypedWinAPI.GDIPlus;

partial struct PointF : IEquatable<User32.Point>, IEquatable<TupleF>, IEquatable<TupleI>
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out float x, out float y)
    {
        x = X; y = Y;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(User32.Point other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(PointF a, User32.Point b) => a.X == b.X && a.Y == b.Y;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(PointF a, User32.Point b) => a.X != b.X || a.Y != b.Y;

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
    public static implicit operator PointF(User32.Point pt) => new(pt.X, pt.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator User32.Point(PointF pt) => new((int)pt.X, (int)pt.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator PointF(TupleF tuple) => new(tuple.X, tuple.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TupleF(PointF pt) => (pt.X, pt.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator PointF(TupleI tuple) => new(tuple.X, tuple.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TupleI(PointF pt) => ((int)pt.X, (int)pt.Y);
}