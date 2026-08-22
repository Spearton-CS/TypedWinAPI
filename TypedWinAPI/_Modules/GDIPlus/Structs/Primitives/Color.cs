using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

using RGBQuad = TypedWinAPI.GDI32.RGBQuad;

namespace TypedWinAPI.GDIPlus;

partial struct Color : IEquatable<uint>, IEqualityOperators<Color, uint, bool>, IEquatable<ColorRef>, IEqualityOperators<Color, ColorRef, bool>, IEquatable<RGBQuad>, IEqualityOperators<Color, RGBQuad, bool>
{
    public Color(byte b, byte g, byte r, byte a)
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
    public static RGBQuad FromRGBX(uint value, [ConstantExpected] bool keepA = false)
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
    public static RGBQuad FromXRGB(uint value, [ConstantExpected] bool keepA = false)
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
    public static RGBQuad FromXBGR(uint value, [ConstantExpected] bool keepA = false)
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
    public static bool operator ==(Color a, uint b) => a.Raw == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Color a, uint b) => a.Raw != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(ColorRef cref) => this == cref;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Color a, ColorRef b) => a.Raw == b.ToXRGB(true);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Color a, ColorRef b) => a.Raw != b.ToXRGB(true);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(RGBQuad quad) => this == quad;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Color a, RGBQuad b) => a.Raw == b.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Color a, RGBQuad b) => a.Raw != b.Raw;

    #endregion

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(Color color) => color.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Color(uint argb) => new(argb);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ColorRef(Color color) => new(color.ToRGBX(true));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Color(ColorRef color) => new(color.ToXRGB(true));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator RGBQuad(Color color) => new(color.Raw);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Color(RGBQuad quad) => new(quad.Raw);

    #endregion
}