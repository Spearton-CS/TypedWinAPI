using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace TypedWinAPI.GDIPlus;

partial struct ColorBGRA : IEquatable<uint>, IEqualityOperators<ColorBGRA, uint, bool>, IEquatable<ColorRGBX>, IEqualityOperators<ColorBGRA, ColorRGBX, bool>, IEquatable<GDI32.ColorBGRX>, IEqualityOperators<ColorBGRA, GDI32.ColorBGRX, bool>
{
    public ColorBGRA(byte b, byte g, byte r, byte a)
    {
        B = b; G = g; R = r; A = a;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out byte b, out byte g, out byte r)
    {
        b = B; g = G; r = R;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out byte b, out byte g, out byte r, out byte a)
    {
        b = B; g = G; r = R; a = A;
    }

    #region From

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value">0xXXBBGGRR</param>
    /// <param name="keepA"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ColorBGRA FromRGBX(uint value, [ConstantExpected] bool keepA = false)
        => new(keepA
            ? BinaryPrimitives.ReverseEndianness(value << 8) | (value & 0xFF000000)
            : BinaryPrimitives.ReverseEndianness(value << 8));

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value">0xBBGGRRXX</param>
    /// <param name="keepA"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ColorBGRA FromXRGB(uint value, [ConstantExpected] bool keepA = false)
        => new(BinaryPrimitives.ReverseEndianness(keepA
            ? value
            : (value & 0xFFFFFF00)));

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value">0xRRGGBBXX</param>
    /// <param name="keepA"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ColorBGRA FromXBGR(uint value, [ConstantExpected] bool keepA = false)
        => new(keepA
            ? (value >> 8) | (value << 24)
            : (value >> 8));

    #endregion

    #region To

    /// <summary>
    /// 
    /// </summary>
    /// <param name="keepA"></param>
    /// <returns>0xXXBBGGRR</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToRGBX([ConstantExpected] bool keepA = false)
        => keepA
        ? BinaryPrimitives.ReverseEndianness(Raw << 8) | (Raw & 0xFF000000)
        : BinaryPrimitives.ReverseEndianness(Raw << 8);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="keepA"></param>
    /// <returns>0xBBGGRRXX</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToXRGB([ConstantExpected] bool keepA = false)
        => BinaryPrimitives.ReverseEndianness(keepA
        ? Raw
        : (Raw & 0x00FFFFFF));

    /// <summary>
    /// 
    /// </summary>
    /// <param name="keepA"></param>
    /// <returns>0xRRGGBBXX</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToXBGR([ConstantExpected] bool keepA = false)
        => keepA
        ? (Raw << 8) | (Raw >> 24)
        : (Raw << 8);

    #endregion

    #region Equality

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(uint raw) => this == raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ColorBGRA a, uint b) => a.Raw == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ColorBGRA a, uint b) => a.Raw != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(ColorRGBX cref) => this == cref;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ColorBGRA a, ColorRGBX b) => a.Raw == b.ToXRGB(true);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ColorBGRA a, ColorRGBX b) => a.Raw != b.ToXRGB(true);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(GDI32.ColorBGRX quad) => this == quad;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ColorBGRA a, GDI32.ColorBGRX b) => a.Raw == b.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ColorBGRA a, GDI32.ColorBGRX b) => a.Raw != b.Raw;

    #endregion

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(ColorBGRA color) => color.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ColorBGRA(uint argb) => new(argb);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ColorRGBX(ColorBGRA color) => new(color.ToRGBX(true));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ColorBGRA(ColorRGBX color) => new(color.ToXRGB(true));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator GDI32.ColorBGRX(ColorBGRA color) => new(color.Raw);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ColorBGRA(GDI32.ColorBGRX quad) => new(quad.Raw);

    #endregion
}