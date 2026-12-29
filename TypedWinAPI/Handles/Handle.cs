using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI;

/// <summary>
/// Struct over <see cref="ulong"/> or <see cref="long"/> or <see langword="void"/>*. Abstraction over every Handle.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8),
    DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
    DebuggerStepThrough,
    SkipLocalsInit]
public unsafe readonly struct Handle :
    IEqualityOperators<Handle, Handle, bool>, IEquatable<Handle>,
    IEqualityOperators<Handle, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<Handle, long, bool>, IEquatable<long>,

#if ManagedObjects
    IComparable,
#endif
    IComparisonOperators<Handle, Handle, bool>, IComparable<Handle>,
    IComparisonOperators<Handle, ulong, bool>, IComparable<ulong>,
    IComparisonOperators<Handle, long, bool>, IComparable<long>,

#if ManagedStrings
    IParsable<Handle>, ISpanParsable<Handle>, IUtf8SpanParsable<Handle>,
    IFormattable, ISpanFormattable, IUtf8SpanFormattable,
#endif

    IMinMaxValue<Handle>,
    IShiftOperators<Handle, int, Handle>,
    IBitwiseOperators<Handle, Handle, Handle>,
    IBitwiseOperators<Handle, ulong, Handle>,
    IBitwiseOperators<Handle, long, Handle>
{
    #region Construct

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Handle() => PointerValue = null;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Handle(void* ptr) => PointerValue = ptr;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Handle(ulong unsig) => UnsignedValue = unsig;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Handle(long sig) => SignedValue = sig;

    #endregion

    #region Fields

    [FieldOffset(0)] public readonly void* PointerValue;

    [FieldOffset(0)] public readonly ulong UnsignedValue;

    [FieldOffset(0)] public readonly long SignedValue;

    #endregion

    #region Math

    public static Handle MinValue
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(ulong.MinValue);
    }
    public static Handle MaxValue
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(ulong.MaxValue);
    }

    public static Handle Zero
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(0);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator <<(Handle a, int shift) => (Handle)(a.UnsignedValue << shift);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator >>(Handle a, int shift) => (Handle)(a.UnsignedValue >> shift);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator >>>(Handle a, int shift) => (Handle)(a.UnsignedValue >>> shift);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator &(Handle a, Handle b) => (Handle)(a.UnsignedValue & b.UnsignedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator |(Handle a, Handle b) => (Handle)(a.UnsignedValue | b.UnsignedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator ^(Handle a, Handle b) => (Handle)(a.UnsignedValue ^ b.UnsignedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator ~(Handle a) => (Handle)~a.UnsignedValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator &(Handle a, ulong b) => (Handle)(a.UnsignedValue & b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator |(Handle a, ulong b) => (Handle)(a.UnsignedValue | b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator ^(Handle a, ulong b) => (Handle)(a.UnsignedValue ^ b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator &(Handle a, long b) => (Handle)(a.SignedValue & b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator |(Handle a, long b) => (Handle)(a.SignedValue | b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator ^(Handle a, long b) => (Handle)(a.SignedValue ^ b);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator &(Handle a, void* b) => (Handle)(a.UnsignedValue & (ulong)b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator |(Handle a, void* b) => (Handle)(a.UnsignedValue | (ulong)b);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle operator ^(Handle a, void* b) => (Handle)(a.UnsignedValue ^ (ulong)b);

    #endregion

    #region Equality

#if ManagedObjects
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override bool Equals([NotNullWhen(true)] object? obj)
        => obj is Handle h ? this == h
            : obj is ulong unsig ? this == unsig
                : obj is long sig && this == sig;
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(Handle other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(ulong other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(long other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(void* other) => this == other;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Handle a, Handle b) => a.PointerValue == b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Handle a, Handle b) => a.PointerValue != b.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Handle a, ulong b) => a.UnsignedValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Handle a, ulong b) => a.UnsignedValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Handle a, long b) => a.SignedValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Handle a, long b) => a.SignedValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Handle a, void* b) => a.PointerValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Handle a, void* b) => a.PointerValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override int GetHashCode() => UnsignedValue.GetHashCode();

    #endregion

    #region Comparability

#if ManagedObjects
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(object? obj)
        => obj is Handle h ? CompareTo(h)
            : obj is ulong unsig ? CompareTo(unsig)
                : obj is long sig ? CompareTo(sig)
                    : 0;
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(Handle other) => UnsignedValue.CompareTo(other.UnsignedValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(ulong other) => UnsignedValue.CompareTo(other);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(long other) => SignedValue.CompareTo(other);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(void* other) => UnsignedValue.CompareTo((ulong)other);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Handle a, Handle b) => a.PointerValue < b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Handle a, Handle b) => a.PointerValue > b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Handle a, Handle b) => a.PointerValue <= b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Handle a, Handle b) => a.PointerValue >= b.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Handle a, ulong b) => a.UnsignedValue < b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Handle a, ulong b) => a.UnsignedValue > b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Handle a, ulong b) => a.UnsignedValue <= b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Handle a, ulong b) => a.UnsignedValue >= b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Handle a, long b) => a.SignedValue < b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Handle a, long b) => a.SignedValue > b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Handle a, long b) => a.SignedValue <= b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Handle a, long b) => a.SignedValue >= b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Handle a, void* b) => a.PointerValue < b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Handle a, void* b) => a.PointerValue > b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Handle a, void* b) => a.PointerValue <= b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Handle a, void* b) => a.PointerValue >= b;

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
    public static Handle Parse(string s, IFormatProvider? provider = null) => (Handle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out Handle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<Handle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (Handle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out Handle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<Handle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Handle Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (Handle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out Handle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<Handle, ulong>(ref result));
    }

    #endregion
#endif

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Handle(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Handle(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Handle(long sig) => new(sig);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator void*(Handle h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(Handle h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(Handle h) => h.SignedValue;

    #endregion
}