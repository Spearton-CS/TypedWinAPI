using System.Runtime.CompilerServices;
using System.Security.AccessControl;

namespace TypedWinAPI.GDIPlus;

partial struct Color : IEquatable<uint>, IEquatable<GDI32.Color>
{
    public Color() => Argb = 0;
    public Color(uint argb) => Argb = argb;
    public Color(byte b, byte g, byte r, byte a)
    {
        B = b; G = g; R = r; A = a;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out byte b, out byte g, out byte r, out byte a)
    {
        b = B; g = G; r = R; a = A;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color FromAbgr(uint abgr) => new(
        (abgr & 0xFF00FF00) |
        ((abgr & 0x00FF0000) >> 16) |
        ((abgr & 0x000000FF) << 16));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color FromRgba(uint rgba) => new(
        (rgba >> 8) |
        (rgba << 24));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color FromBgra(uint bgra) => new(
        (bgra << 24) |
        (bgra >> 8));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToAbgr() =>
        (Argb & 0xFF00FF00) |
        ((Argb & 0x00FF0000) >> 16) |
        ((Argb & 0x000000FF) << 16);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToRgba() =>
        (Argb << 8) | A;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToBgra() =>
        ((uint)B << 24) |
        ((uint)G << 16) |
        ((uint)R << 8) |
        A;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(uint other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Color a, uint b) => a.Argb == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Color a, uint b) => a.Argb != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(GDI32.Color other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Color a, GDI32.Color b) => a.Argb == b.ToArgb();
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Color a, GDI32.Color b) => a.Argb != b.ToArgb();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(Color color) => color.Argb;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Color(uint argb) => new(argb);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator GDI32.Color(Color color) => new(color.ToRgba());
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Color(GDI32.Color color) => new(color.ToArgb());
}