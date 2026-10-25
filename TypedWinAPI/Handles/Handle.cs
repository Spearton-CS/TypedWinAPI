using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI;

/// <summary>
/// Struct over <see cref="ulong"/> or <see cref="long"/> or <see langword="void"/>*. Abstraction over every HANDLE.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8),
    DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
    DebuggerStepThrough,
    SkipLocalsInit]
public unsafe readonly struct HANDLE :
    IEqualityOperators<HANDLE, HANDLE, bool>, IEquatable<HANDLE>,
    IEqualityOperators<HANDLE, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<HANDLE, long, bool>, IEquatable<long>,

#if ManagedObjects
    IComparable,
#endif
    IComparisonOperators<HANDLE, HANDLE, bool>, IComparable<HANDLE>,
    IComparisonOperators<HANDLE, ulong, bool>, IComparable<ulong>,
    IComparisonOperators<HANDLE, long, bool>, IComparable<long>,

#if ManagedStrings
    IParsable<HANDLE>, ISpanParsable<HANDLE>, IUtf8SpanParsable<HANDLE>,
    IFormattable, ISpanFormattable, IUtf8SpanFormattable,
#endif

    IMinMaxValue<HANDLE>,
    IShiftOperators<HANDLE, int, HANDLE>,
    IBitwiseOperators<HANDLE, HANDLE, HANDLE>,
    IBitwiseOperators<HANDLE, ulong, HANDLE>,
    IBitwiseOperators<HANDLE, long, HANDLE>
{
    #region Construct

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public HANDLE() => PointerValue = null;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public HANDLE(void* ptr) => PointerValue = ptr;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public HANDLE(ulong unsig) => UnsignedValue = unsig;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public HANDLE(long sig) => SignedValue = sig;

    #endregion

    #region Fields

    [FieldOffset(0)] public readonly void* PointerValue;

    [FieldOffset(0)] public readonly ulong UnsignedValue;

    [FieldOffset(0)] public readonly long SignedValue;

    #endregion

    #region Math

    public static HANDLE MinValue
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(ulong.MinValue);
    }
    public static HANDLE MaxValue
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(ulong.MaxValue);
    }

    public static HANDLE Zero
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(0);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator <<(HANDLE a, int shift) => (HANDLE)(a.UnsignedValue << shift);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator >>(HANDLE a, int shift) => (HANDLE)(a.UnsignedValue >> shift);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator >>>(HANDLE a, int shift) => (HANDLE)(a.UnsignedValue >>> shift);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator &(HANDLE a, HANDLE b) => (HANDLE)(a.UnsignedValue & b.UnsignedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator |(HANDLE a, HANDLE b) => (HANDLE)(a.UnsignedValue | b.UnsignedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator ^(HANDLE a, HANDLE b) => (HANDLE)(a.UnsignedValue ^ b.UnsignedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator ~(HANDLE a) => (HANDLE)~a.UnsignedValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator &(HANDLE a, ulong b) => (HANDLE)(a.UnsignedValue & b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator |(HANDLE a, ulong b) => (HANDLE)(a.UnsignedValue | b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator ^(HANDLE a, ulong b) => (HANDLE)(a.UnsignedValue ^ b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator &(HANDLE a, long b) => (HANDLE)(a.SignedValue & b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator |(HANDLE a, long b) => (HANDLE)(a.SignedValue | b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator ^(HANDLE a, long b) => (HANDLE)(a.SignedValue ^ b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator &(HANDLE a, void* b) => (HANDLE)(a.UnsignedValue & (ulong)b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator |(HANDLE a, void* b) => (HANDLE)(a.UnsignedValue | (ulong)b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE operator ^(HANDLE a, void* b) => (HANDLE)(a.UnsignedValue ^ (ulong)b);

    #endregion

    #region Equality

#if ManagedObjects
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override bool Equals([NotNullWhen(true)] object? obj)
        => obj is HANDLE h ? this == h
            : obj is ulong unsig ? this == unsig
                : obj is long sig && this == sig;
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(HANDLE other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(ulong other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(long other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(void* other) => this == other;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(HANDLE a, HANDLE b) => a.PointerValue == b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(HANDLE a, HANDLE b) => a.PointerValue != b.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(HANDLE a, ulong b) => a.UnsignedValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(HANDLE a, ulong b) => a.UnsignedValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(HANDLE a, long b) => a.SignedValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(HANDLE a, long b) => a.SignedValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(HANDLE a, void* b) => a.PointerValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(HANDLE a, void* b) => a.PointerValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override int GetHashCode() => UnsignedValue.GetHashCode();

    #endregion

    #region Comparability

#if ManagedObjects
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(object? obj)
        => obj is HANDLE h ? CompareTo(h)
            : obj is ulong unsig ? CompareTo(unsig)
                : obj is long sig ? CompareTo(sig)
                    : 0;
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(HANDLE other) => UnsignedValue.CompareTo(other.UnsignedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(ulong other) => UnsignedValue.CompareTo(other);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(long other) => SignedValue.CompareTo(other);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(void* other) => UnsignedValue.CompareTo((ulong)other);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(HANDLE a, HANDLE b) => a.PointerValue < b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(HANDLE a, HANDLE b) => a.PointerValue > b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(HANDLE a, HANDLE b) => a.PointerValue <= b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(HANDLE a, HANDLE b) => a.PointerValue >= b.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(HANDLE a, ulong b) => a.UnsignedValue < b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(HANDLE a, ulong b) => a.UnsignedValue > b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(HANDLE a, ulong b) => a.UnsignedValue <= b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(HANDLE a, ulong b) => a.UnsignedValue >= b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(HANDLE a, long b) => a.SignedValue < b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(HANDLE a, long b) => a.SignedValue > b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(HANDLE a, long b) => a.SignedValue <= b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(HANDLE a, long b) => a.SignedValue >= b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(HANDLE a, void* b) => a.PointerValue < b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(HANDLE a, void* b) => a.PointerValue > b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(HANDLE a, void* b) => a.PointerValue <= b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(HANDLE a, void* b) => a.PointerValue >= b;

    #endregion

#if ManagedStrings
    #region Format and Parse

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override string ToString() => UnsignedValue.ToString("X16");
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly string ToString(string? format, IFormatProvider? provider = null) => UnsignedValue.ToString(format, provider);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryFormat(Span<char> destination, scoped out int written, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        => UnsignedValue.TryFormat(destination, out written, format, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryFormat(Span<byte> destination, scoped out int written, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
        => UnsignedValue.TryFormat(destination, out written, format, provider);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE Parse(string s, IFormatProvider? provider = null) => (HANDLE)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out HANDLE result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<HANDLE, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (HANDLE)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out HANDLE result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<HANDLE, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static HANDLE Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (HANDLE)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out HANDLE result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<HANDLE, ulong>(ref result));
    }

    #endregion
#endif

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator HANDLE(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator HANDLE(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator HANDLE(long sig) => new(sig);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator void*(HANDLE h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(HANDLE h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(HANDLE h) => h.SignedValue;

    #endregion
}