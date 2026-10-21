using System.Buffers.Text;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI;

/// <summary>
/// Represents a Win32 1-byte boolean value.
/// </summary>
/// <remarks>
/// In native Windows API, <c>BOOLEAN</c> is a 8-bit integer where 0 is <c>FALSE</c> 
/// and any non-zero value is <c>TRUE</c>. This structure ensures correct marshaling 
/// and provides seamless integration with .NET <see cref="bool"/>.
/// </remarks>
[
#if ManagedStrings
    DebuggerDisplay("{ToString(),nq}"),
#endif
    StructLayout(LayoutKind.Explicit, Size = 1)
]
public readonly struct BOOLEAN :
#if ManagedStrings
    IFormattable, ISpanFormattable, IUtf8SpanFormattable,
    IParsable<BOOLEAN>, ISpanParsable<BOOLEAN>, IUtf8SpanParsable<BOOLEAN>,
#endif
    IEqualityOperators<BOOLEAN, BOOLEAN, bool>, IEquatable<BOOLEAN>,
    IEqualityOperators<BOOLEAN, bool, bool>, IEquatable<bool>
{
    #region Construction

    /// <summary> Initializes a new instance with a raw unsigned sbyteeger value. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public BOOLEAN(byte raw) => RawUnsigned = raw;
    /// <summary> Initializes a new instance with a raw signed sbyteeger value. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public BOOLEAN(sbyte raw) => RawSigned = raw;

    #endregion

    #region Fields

    /// <summary> The raw unsigned 32-bit representation of the boolean value. </summary>
    [FieldOffset(0)] public readonly byte RawUnsigned;
    /// <summary> The raw signed 32-bit representation of the boolean value. </summary>
    [FieldOffset(0)] public readonly sbyte RawSigned;

    #endregion

    #region Math

    /// <summary>
    /// Win32 constant for TRUE (1)
    /// </summary>
    public static BOOLEAN True
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(1);
    }
    /// <summary>
    /// Win32 constant for FALSE (0)
    /// </summary>
    public static BOOLEAN False
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(0);
    }

    #endregion

    #region Logical operators

    /// <summary> Returns true if the <see cref="BOOLEAN"/> represents a non-zero value. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(BOOLEAN win32) => (bool)win32;
    /// <summary> Returns true if the <see cref="BOOLEAN"/> represents a zero value. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(BOOLEAN win32) => !(bool)win32;

    #endregion

    #region Equality

#if ManagedObjects
    /// <summary> Compares this instance to a specified object. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override readonly bool Equals([NotNullWhen(true)] object? obj)
        => obj is BOOLEAN win32 ? this == win32 : obj is bool dotnet && this == dotnet;
#endif

    /// <summary> Compares this instance to another <see cref="BOOLEAN"/>. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(BOOLEAN other) => this == other;
    /// <summary> Compares two <see cref="BOOLEAN"/> values for equality. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(BOOLEAN a, BOOLEAN b) => (bool)a == (bool)b;
    /// <summary> Compares two <see cref="BOOLEAN"/> values for inequality. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(BOOLEAN a, BOOLEAN b) => (bool)a != (bool)b;

    /// <summary> Compares this instance to a standard .NET <see cref="bool"/>. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(bool other) => this == other;
    /// <summary> Compares a <see cref="BOOLEAN"/> with a <see cref="bool"/> for equality. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(BOOLEAN a, bool b) => (bool)a == b;
    /// <summary> Compares a <see cref="BOOLEAN"/> with a <see cref="bool"/> for inequality. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(BOOLEAN a, bool b) => (bool)a != b;

    /// <summary> Returns the hash code for this instance. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override int GetHashCode() => ((bool)this).GetHashCode();

    #endregion

#if ManagedStrings
    #region Format and Parse

    /// <summary> Returns the string representation of the boolean value. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override string ToString() => ((bool)this).ToString();
    /// <summary>
    /// Returns the string representation of the boolean value.
    /// </summary>
    /// <param name="provider"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly string ToString(IFormatProvider? provider) => ((bool)this).ToString(provider);

    /// <summary>
    /// Writes the string representation of the boolean value sbyteo <see cref="Span{T}"/> in UTF-16
    /// </summary>
    /// <param name="destination"></param>
    /// <param name="written"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryFormat(Span<char> destination, scoped out int written)
        => ((bool)this).TryFormat(destination, out written);
    /// <summary>
    /// Writes the string representation of the boolean value sbyteo <see cref="Span{T}"/> in UTF-8
    /// </summary>
    /// <param name="destination"></param>
    /// <param name="written"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryFormat(Span<byte> destination, scoped out int written)
        => Utf8Formatter.TryFormat(this, destination, out written);

    /// <summary>
    /// Parses the string representation of the boolean value, can throw an exception.
    /// </summary>
    /// <param name="s"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="FormatException"></exception>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOLEAN Parse(string s) => bool.Parse(s);
    /// <summary>
    /// Trying to parse the string representation of the boolean value, can throw and exception
    /// </summary>
    /// <param name="s"></param>
    /// <param name="result"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="FormatException"></exception>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string? s, scoped out BOOLEAN result)
    {
        if (bool.TryParse(s, out bool dotnetResult))
        {
            result = dotnetResult;
            return true;
        }
        else
        {
            result = false;
            return false;
        }
    }

    /// <summary>
    /// Parses the string representation of the boolean value, can throw an exception.
    /// </summary>
    /// <param name="s"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="FormatException"></exception>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOLEAN Parse(ReadOnlySpan<char> s) => bool.Parse(s);
    /// <summary>
    /// Trying to parse the string representation of the boolean value, can throw and exception
    /// </summary>
    /// <param name="s"></param>
    /// <param name="result"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="FormatException"></exception>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, scoped out BOOLEAN result)
    {
        if (bool.TryParse(s, out bool dotnetResult))
        {
            result = dotnetResult;
            return true;
        }
        else
        {
            result = false;
            return false;
        }
    }

    /// <summary>
    /// Parses the string representation of the boolean value, can throw an exception.
    /// </summary>
    /// <param name="s"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="FormatException"></exception>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOLEAN Parse(ReadOnlySpan<byte> s)
    {
        if (TryParse(s, out BOOLEAN result))
            return result;
        else
            throw new FormatException("Valid values: true and false (any case)");
    }
    /// <summary>
    /// Trying to parse the string representation of the boolean value, can throw and exception
    /// </summary>
    /// <param name="s"></param>
    /// <param name="result"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="FormatException"></exception>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, scoped out BOOLEAN result)
    {
        if (Utf8Parser.TryParse(s, out bool dotnetResult, out _))
        {
            result = dotnetResult;
            return true;
        }
        else
        {
            result = false;
            return false;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly string IFormattable.ToString([ConstantExpected] string? format, IFormatProvider? provider) => ((bool)this).ToString(provider);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly bool ISpanFormattable.TryFormat(Span<char> destination, scoped out int written, ReadOnlySpan<char> format, IFormatProvider? provider)
        => TryFormat(destination, out written);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly bool IUtf8SpanFormattable.TryFormat(Span<byte> destination, scoped out int written, ReadOnlySpan<char> format, IFormatProvider? provider)
        => TryFormat(destination, out written);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static BOOLEAN IParsable<BOOLEAN>.Parse(string s, IFormatProvider? provider) => Parse(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool IParsable<BOOLEAN>.TryParse(string? s, IFormatProvider? provider, scoped out BOOLEAN result) => TryParse(s, out result);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static BOOLEAN ISpanParsable<BOOLEAN>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool ISpanParsable<BOOLEAN>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out BOOLEAN result) => TryParse(s, out result);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static BOOLEAN IUtf8SpanParsable<BOOLEAN>.Parse(ReadOnlySpan<byte> s, IFormatProvider? provider) => Parse(s);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool IUtf8SpanParsable<BOOLEAN>.TryParse(ReadOnlySpan<byte> s, IFormatProvider? provider, scoped out BOOLEAN result) => TryParse(s, out result);

    #endregion
#endif

    #region Cast

    /// <summary> Implicitly converts a <see cref="BOOLEAN"/> to a .NET <see cref="bool"/>. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator bool(BOOLEAN win32) => win32.RawUnsigned != 0;
    /// <summary> Implicitly converts a .NET <see cref="bool"/> to a <see cref="BOOLEAN"/>. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator BOOLEAN(bool dotnet) => new(dotnet ? (byte)1 : (byte)0);

    /// <summary> Implicitly converts a <see cref="BOOLEAN"/> to a <see cref="BOOL"/>. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator BOOL(BOOLEAN u1) => u1 ? BOOL.True : BOOL.False;
    /// <summary> Implicitly converts a <see cref="BOOL"/> to a <see cref="BOOLEAN"/>. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator BOOLEAN(BOOL u32) => u32 ? BOOLEAN.True : BOOLEAN.False;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator byte(BOOLEAN win32) => win32.RawUnsigned;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator BOOLEAN(byte raw) => new(raw);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator sbyte(BOOLEAN win32) => win32.RawSigned;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator BOOLEAN(sbyte raw) => new(raw);

    #endregion
}