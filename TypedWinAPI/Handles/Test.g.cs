#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI;

/*
delegate* unmanaged<int*, int*, void>
delegate* unmanaged<int*, ref int, void>
delegate* unmanaged<ref int, int*, void>
delegate* unmanaged<ref int, ref int, void>
*/

/// <summary>
/// FunctionHandle with 2 params, returns void.
/// <![CDATA[delegate* unmanaged<int*, int*, void>]]> is a base delegate
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8),
    DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
    DebuggerStepThrough,
    SkipLocalsInit]
public unsafe readonly struct TestFunctionHandle :
    IEqualityOperators<TestFunctionHandle, TestFunctionHandle, bool>, IEquatable<TestFunctionHandle>,
    IEqualityOperators<TestFunctionHandle, FunctionHandle, bool>, IEquatable<FunctionHandle>,
    IEqualityOperators<TestFunctionHandle, Handle, bool>, IEquatable<Handle>,
    IEqualityOperators<TestFunctionHandle, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<TestFunctionHandle, long, bool>, IEquatable<long>

#if ManagedStrings
    ,IParsable<TestFunctionHandle>, ISpanParsable<TestFunctionHandle>, IUtf8SpanParsable<TestFunctionHandle>,
    IFormattable, ISpanFormattable, IUtf8SpanFormattable
#endif
{
    public static TestFunctionHandle Null
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => default;
    }

    #region Construct

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TestFunctionHandle() => PointerValue = null;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TestFunctionHandle(delegate* unmanaged<int*, int*, void> fptr) => PointerValue = fptr;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TestFunctionHandle(delegate* unmanaged<int*, ref int, void> fptr) => PointerValue = fptr;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TestFunctionHandle(delegate* unmanaged<ref int, int*, void> fptr) => PointerValue = fptr;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TestFunctionHandle(delegate* unmanaged<ref int, ref int, void> fptr) => PointerValue = fptr;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TestFunctionHandle(Handle handle) => HandleValue = handle;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TestFunctionHandle(void* ptr) => PointerValue = ptr;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TestFunctionHandle(ulong unsig) => UnsignedValue = unsig;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TestFunctionHandle(long sig) => SignedValue = sig;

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
        => obj is TestFunctionHandle fh ? this == fh
            : obj is FunctionHandle rawFh ? this == rawFh
                : obj is Handle h ? this == h
                    : obj is ulong unsig ? this == unsig
                        : obj is long sig && this == sig;
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(TestFunctionHandle other) => this == other;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(delegate* unmanaged<int*, int*, void> other) => this == other;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(delegate* unmanaged<int*, ref int, void> other) => this == other;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(delegate* unmanaged<ref int, int*, void> other) => this == other;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(delegate* unmanaged<ref int, ref int, void> other) => this == other;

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
    public static bool operator ==(TestFunctionHandle a, TestFunctionHandle b) => a.PointerValue == b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TestFunctionHandle a, TestFunctionHandle b) => a.PointerValue != b.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(TestFunctionHandle a, delegate* unmanaged<int*, int*, void> b) => a.PointerValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TestFunctionHandle a, delegate* unmanaged<int*, int*, void> b) => a.PointerValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(TestFunctionHandle a, delegate* unmanaged<int*, ref int, void> b) => a.PointerValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TestFunctionHandle a, delegate* unmanaged<int*, ref int, void> b) => a.PointerValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(TestFunctionHandle a, delegate* unmanaged<ref int, int*, void> b) => a.PointerValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TestFunctionHandle a, delegate* unmanaged<ref int, int*, void> b) => a.PointerValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(TestFunctionHandle a, delegate* unmanaged<ref int, ref int, void> b) => a.PointerValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TestFunctionHandle a, delegate* unmanaged<ref int, ref int, void> b) => a.PointerValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(TestFunctionHandle a, FunctionHandle b) => a.PointerValue == b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TestFunctionHandle a, FunctionHandle b) => a.PointerValue != b.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(TestFunctionHandle a, Handle b) => a.PointerValue == b.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TestFunctionHandle a, Handle b) => a.PointerValue != b.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(TestFunctionHandle a, void* b) => a.PointerValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TestFunctionHandle a, void* b) => a.PointerValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(TestFunctionHandle a, ulong b) => a.UnsignedValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TestFunctionHandle a, ulong b) => a.UnsignedValue != b;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(TestFunctionHandle a, long b) => a.SignedValue == b;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(TestFunctionHandle a, long b) => a.SignedValue != b;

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
    public static TestFunctionHandle Parse(string s, IFormatProvider? provider = null) => (TestFunctionHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out TestFunctionHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<TestFunctionHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TestFunctionHandle Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (TestFunctionHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out TestFunctionHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<TestFunctionHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TestFunctionHandle Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (TestFunctionHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out TestFunctionHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<TestFunctionHandle, ulong>(ref result));
    }

    #endregion
#endif

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator TestFunctionHandle(delegate* unmanaged<int*, int*, void> fptr) => new(fptr);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator TestFunctionHandle(delegate* unmanaged<int*, ref int, void> fptr) => new(fptr);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator TestFunctionHandle(delegate* unmanaged<ref int, int*, void> fptr) => new(fptr);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator TestFunctionHandle(delegate* unmanaged<ref int, ref int, void> fptr) => new(fptr);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TestFunctionHandle(FunctionHandle fh) => new(fh.PointerValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TestFunctionHandle(Handle h) => new(h);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TestFunctionHandle(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TestFunctionHandle(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator TestFunctionHandle(long sig) => new(sig);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator delegate* unmanaged<int*, int*, void>(TestFunctionHandle fh) => (delegate* unmanaged<int*, int*, void>)fh.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator delegate* unmanaged<int*, ref int, void>(TestFunctionHandle fh) => (delegate* unmanaged<int*, ref int, void>)fh.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator delegate* unmanaged<ref int, int*, void>(TestFunctionHandle fh) => (delegate* unmanaged<ref int, int*, void>)fh.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator delegate* unmanaged<ref int, ref int, void>(TestFunctionHandle fh) => (delegate* unmanaged<ref int, ref int, void>)fh.PointerValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator FunctionHandle(TestFunctionHandle h) => (FunctionHandle)h.HandleValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Handle(TestFunctionHandle h) => h.HandleValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator void*(TestFunctionHandle h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(TestFunctionHandle h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(TestFunctionHandle h) => h.SignedValue;

    #endregion

    #region Invoke

    /// <summary>
    /// Invokes the underlying function pointer.
    /// </summary>
    /// <param name="a">[Pointer] [Optional] [InOut] </param>
    /// <param name="b">[Pointer] [Optional] [InOut] </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Invoke(
        int* a,
        int* b
    ) => ((delegate* unmanaged<int*, int*, void>)PointerValue)(
        a,
        b
    );

    /// <summary>
    /// Invokes the underlying function pointer.
    /// </summary>
    /// <param name="a">[Pointer] [Optional] [InOut] </param>
    /// <param name="b">[Pointer] [Optional] [InOut] </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Invoke(
        int* a,
        scoped ref int b
    )
    {
        fixed (int* fixed_b = &b)
            Invoke(
                a,
                fixed_b
            );
    }

    /// <summary>
    /// Invokes the underlying function pointer.
    /// </summary>
    /// <param name="a">[Pointer] [Optional] [InOut] </param>
    /// <param name="b">[Pointer] [Optional] [InOut] </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Invoke(
        scoped ref int a,
        int* b
    )
    {
        fixed (int* fixed_a = &a)
            Invoke(
                fixed_a,
                b
            );
    }

    /// <summary>
    /// Invokes the underlying function pointer.
    /// </summary>
    /// <param name="a">[Pointer] [Optional] [InOut] </param>
    /// <param name="b">[Pointer] [Optional] [InOut] </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Invoke(
        scoped ref int a,
        scoped ref int b
    )
    {
        fixed (int* fixed_a = &a)
        fixed (int* fixed_b = &b)
            Invoke(
                fixed_a,
                fixed_b
            );
    }

    #endregion
}
#nullable disable


