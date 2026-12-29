using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace TypedWinAPI.GDI32;

partial struct RGBQUAD : IEquatable<uint>, IEqualityOperators<RGBQUAD, uint, bool>, IEquatable<ColorRGBX>, IEqualityOperators<RGBQUAD, ColorRGBX, bool>
{
    public RGBQUAD(byte r, byte g, byte b, byte x = 0)
    {
        rgbRed = r;
        rgbGreen = g;
        rgbBlue = b;
        rgbReserved = x;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out byte b, out byte g, out byte r)
    {
        b = rgbBlue; g = rgbGreen; r = rgbRed;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out byte b, out byte g, out byte r, out byte x)
    {
        b = rgbBlue; g = rgbGreen; r = rgbRed; x = rgbReserved;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly RGBQUAD WithoutX() => new(Raw & 0x00FFFFFF);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly RGBQUAD WithX(byte x) => new(Raw | ((uint)x << 24));

    #region From

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value">0xXXBBGGRR</param>
    /// <param name="keepX"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static RGBQUAD FromRGBX(uint value, [ConstantExpected] bool keepX = false)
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
    public static RGBQUAD FromXRGB(uint value, [ConstantExpected] bool keepX = false)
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
    public static RGBQUAD FromXBGR(uint value, [ConstantExpected] bool keepX = false)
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
    public static bool operator ==(RGBQUAD a, uint b) => a.Raw == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(RGBQUAD a, uint b) => a.Raw != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(ColorRGBX cref) => this == cref;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(RGBQUAD a, ColorRGBX b) => a.Raw == b.ToBGRX(true);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(RGBQUAD a, ColorRGBX b) => a.Raw != b.ToBGRX(true);

    #endregion

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(RGBQUAD quad) => quad.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator RGBQUAD(uint raw) => new(raw);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ColorRGBX(RGBQUAD quad) => ColorRGBX.FromBGRX(quad.Raw, true);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator RGBQUAD(ColorRGBX cref) => FromRGBX(cref.Raw, true);

    #endregion
}