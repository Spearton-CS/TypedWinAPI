using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI;

[StructLayout(LayoutKind.Explicit, Size = 8),
    DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
    DebuggerStepThrough,
    SkipLocalsInit]
public unsafe readonly struct FunctionHandle :
    IEqualityOperators<FunctionHandle, FunctionHandle, bool>, IEquatable<FunctionHandle>,
    IEqualityOperators<FunctionHandle, Handle, bool>, IEquatable<Handle>,
    IEqualityOperators<FunctionHandle, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<FunctionHandle, long, bool>, IEquatable<long>

#if ManagedStrings
    , IParsable<FunctionHandle>, ISpanParsable<FunctionHandle>, IUtf8SpanParsable<FunctionHandle>,
    IFormattable, ISpanFormattable, IUtf8SpanFormattable
#endif
{
    public static FunctionHandle Null
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => default;
    }

    #region Construct

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FunctionHandle() => PointerValue = null;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FunctionHandle(Handle handle) => HandleValue = handle;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FunctionHandle(void* ptr) => PointerValue = ptr;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FunctionHandle(ulong unsig) => UnsignedValue = unsig;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FunctionHandle(long sig) => SignedValue = sig;

    #endregion

    #region Fields

    [FieldOffset(0)] public readonly Handle HandleValue;

    [FieldOffset(0)] public readonly void* PointerValue;

    [FieldOffset(0)] public readonly ulong UnsignedValue;

    [FieldOffset(0)] public readonly long SignedValue;

    #endregion

    #region Equality

#if ManagedObjects
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override bool Equals([NotNullWhen(true)] object? obj)
        => obj is FunctionHandle fh ? this == fh
            : obj is Handle h ? this == h
                : obj is ulong unsig ? this == unsig
                    : obj is long sig && this == sig;
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(FunctionHandle other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(Handle other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(ulong other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(long other) => this == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(void* other) => this == other;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(FunctionHandle a, FunctionHandle b) => a.PointerValue == b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(FunctionHandle a, FunctionHandle b) => a.PointerValue != b.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(FunctionHandle a, Handle b) => a.PointerValue == b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(FunctionHandle a, Handle b) => a.PointerValue != b.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(FunctionHandle a, void* b) => a.PointerValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(FunctionHandle a, void* b) => a.PointerValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(FunctionHandle a, ulong b) => a.UnsignedValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(FunctionHandle a, ulong b) => a.UnsignedValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(FunctionHandle a, long b) => a.SignedValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(FunctionHandle a, long b) => a.SignedValue != b;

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
    public static FunctionHandle Parse(string s, IFormatProvider? provider = null) => (FunctionHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out FunctionHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<FunctionHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static FunctionHandle Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (FunctionHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out FunctionHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<FunctionHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static FunctionHandle Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (FunctionHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out FunctionHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<FunctionHandle, ulong>(ref result));
    }

    #endregion
#endif

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator FunctionHandle(Handle handle) => new(handle);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator FunctionHandle(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator FunctionHandle(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator FunctionHandle(long sig) => new(sig);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Handle(FunctionHandle h) => h.HandleValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator void*(FunctionHandle h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(FunctionHandle h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(FunctionHandle h) => h.SignedValue;

    #endregion
}