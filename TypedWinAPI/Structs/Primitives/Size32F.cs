using System.Numerics;
using System.Runtime.CompilerServices;

namespace TypedWinAPI;

partial struct Size32F
    : IEquatable<Size32>, IEqualityOperators<Size32F, Size32, bool>
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Size32 other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Size32F left, Size32 right) => left.Width == right.Width && left.Height == right.Height;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Size32F left, Size32 right) => left.Width != right.Width || left.Height != right.Height;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Size32F(Size32 sz) => new(sz.Width, sz.Height);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Size32(Size32F sz) => new((int)sz.Width, (int)sz.Height);
}