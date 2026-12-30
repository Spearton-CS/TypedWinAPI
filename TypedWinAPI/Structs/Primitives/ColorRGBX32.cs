using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace TypedWinAPI;

partial struct ColorRGBX32
{
    public ColorRGBX32(byte r, byte g, byte b, byte x = 0)
    {
        R = r;
        G = g;
        B = b;
        X = x;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out byte r, out byte g, out byte b)
    {
        r = R; g = G; b = B;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Deconstruct(out byte r, out byte g, out byte b, out byte x)
    {
        r = R; g = G; b = B; x = X;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ColorRGBX32 WithoutX() => new(Raw & 0x00FFFFFF);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ColorRGBX32 WithX(byte x) => new(Raw | ((uint)x << 24));

    #region From

    /// <summary>
    /// 
    /// <param name="value">0xXXRRGGBB</param>
    /// <param name="keepX"></param>
    /// <returns></returns>
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ColorRGBX32 FromBGRX(uint value, [ConstantExpected] bool keepX = false)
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
    public static ColorRGBX32 FromXRGB(uint value, [ConstantExpected] bool keepX = false)
        => new(keepX
            ? (value >> 8) | (value << 24)
            : (value >> 8));

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value">0xRRGGBBXX</param>
    /// <param name="keepX"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ColorRGBX32 FromXBGR(uint value, [ConstantExpected] bool keepX = false)
        => new(keepX
            ? BinaryPrimitives.ReverseEndianness(value)
            : BinaryPrimitives.ReverseEndianness(value) & 0x00FFFFFF);

    #endregion

    #region To

    /// <summary>
    /// 
    /// </summary>
    /// <returns>0xXXRRGGBB</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToBGRX([ConstantExpected] bool keepX = false)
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
        => keepX
            ? (Raw << 8) | (Raw >> 24)
            : (Raw << 8);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="keepX"></param>
    /// <returns>0xRRGGBBXX</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly uint ToXBGR([ConstantExpected] bool keepX = false)
        => keepX
        ? BinaryPrimitives.ReverseEndianness(Raw)
        : BinaryPrimitives.ReverseEndianness(Raw) & 0xFFFFFF00;

    #endregion

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(ColorRGBX32 cref) => cref.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ColorRGBX32(uint raw) => new(raw);

    #endregion
}