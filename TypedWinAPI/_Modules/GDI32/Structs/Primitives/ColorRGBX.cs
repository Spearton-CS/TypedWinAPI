using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace TypedWinAPI.GDI32;

partial struct ColorBGRX : IEquatable<uint>, IEqualityOperators<ColorBGRX, uint, bool>, IEquatable<ColorRGBX32>, IEqualityOperators<ColorBGRX, ColorRGBX32, bool>
{
    public ColorBGRX(byte r, byte g, byte b, byte x = 0)
    {
        R = r;
        G = g;
        B = b;
        X = x;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out byte b, out byte g, out byte r)
    {
        b = B; g = G; r = R;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out byte b, out byte g, out byte r, out byte x)
    {
        b = B; g = G; r = R; x = X;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ColorBGRX WithoutX() => new(Raw & 0x00FFFFFF);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ColorBGRX WithX(byte x) => new(Raw | ((uint)x << 24));

    #region From

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value">0xXXBBGGRR</param>
    /// <param name="keepX"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ColorBGRX FromRGBX(uint value, [ConstantExpected] bool keepX = false)
        => new(keepX
            ? BinaryPrimitives.ReverseEndianness(value << 8) | (value & 0xFF000000)
            : BinaryPrimitives.ReverseEndianness(value << 8));

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value">0xBBGGRRXX</param>
    /// <param name="keepX"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ColorBGRX FromXRGB(uint value, [ConstantExpected] bool keepX = false)
        => new(BinaryPrimitives.ReverseEndianness(keepX
            ? value
            : (value & 0xFFFFFF00)));

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value">0xRRGGBBXX</param>
    /// <param name="keepX"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ColorBGRX FromXBGR(uint value, [ConstantExpected] bool keepX = false)
        => new(keepX
            ? (value >> 8) | (value << 24)
            : (value >> 8));

    #endregion

    #region To

    /// <summary>
    /// 
    /// </summary>
    /// <param name="keepX"></param>
    /// <returns>0xXXBBGGRR</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToRGBX([ConstantExpected] bool keepX = false)
        => keepX
        ? BinaryPrimitives.ReverseEndianness(Raw << 8) | (Raw & 0xFF000000)
        : BinaryPrimitives.ReverseEndianness(Raw << 8);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="keepX"></param>
    /// <returns>0xBBGGRRXX</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToXRGB([ConstantExpected] bool keepX = false)
        => BinaryPrimitives.ReverseEndianness(keepX
        ? Raw
        : (Raw & 0x00FFFFFF));

    /// <summary>
    /// 
    /// </summary>
    /// <param name="keepX"></param>
    /// <returns>0xRRGGBBXX</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToXBGR([ConstantExpected] bool keepX = false)
        => keepX
        ? (Raw << 8) | (Raw >> 24)
        : (Raw << 8);

    #endregion

    #region Equality

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(uint raw) => this == raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ColorBGRX a, uint b) => a.Raw == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ColorBGRX a, uint b) => a.Raw != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(ColorRGBX32 cref) => this == cref;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ColorBGRX a, ColorRGBX32 b) => a.Raw == b.ToBGRX(true);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ColorBGRX a, ColorRGBX32 b) => a.Raw != b.ToBGRX(true);

    #endregion

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(ColorBGRX quad) => quad.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ColorBGRX(uint raw) => new(raw);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ColorRGBX32(ColorBGRX quad) => ColorRGBX32.FromBGRX(quad.Raw, true);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ColorBGRX(ColorRGBX32 cref) => FromRGBX(cref.Raw, true);

    #endregion
}