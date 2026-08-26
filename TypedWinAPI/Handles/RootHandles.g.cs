#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

namespace TypedWinAPI;

/// <summary>
/// Handle to loaded module (.DLL or .EXE)
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8),
	DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
	DebuggerStepThrough,
	SkipLocalsInit]
public unsafe readonly partial struct ModuleHandle :
	IEqualityOperators<ModuleHandle, ModuleHandle, bool>, IEquatable<ModuleHandle>,
	IEqualityOperators<ModuleHandle, Handle, bool>, IEquatable<Handle>,
    IEqualityOperators<ModuleHandle, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<ModuleHandle, long, bool>, IEquatable<long>,

#if ManagedObjects
	IComparable,
#endif

#if ManagedStrings
	IParsable<ModuleHandle>, ISpanParsable<ModuleHandle>, IUtf8SpanParsable<ModuleHandle>,
	IFormattable, ISpanFormattable, IUtf8SpanFormattable,
#endif

	IComparisonOperators<ModuleHandle, ModuleHandle, bool>, IComparable<ModuleHandle>,
	IComparisonOperators<ModuleHandle, Handle, bool>, IComparable<Handle>,
    IComparisonOperators<ModuleHandle, ulong, bool>, IComparable<ulong>,
    IComparisonOperators<ModuleHandle, long, bool>, IComparable<long>
{
	#region Construct

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ModuleHandle() => PointerValue = null;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ModuleHandle(void* ptr) => PointerValue = ptr;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ModuleHandle(ulong unsig) => UnsignedValue = unsig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ModuleHandle(long sig) => SignedValue = sig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ModuleHandle(Handle @base) => PointerValue = @base.PointerValue;

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly void* PointerValue;

	[FieldOffset(0)] public readonly ulong UnsignedValue;

	[FieldOffset(0)] public readonly long SignedValue;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is ModuleHandle other)
			return this == other;
		else if (obj is Handle @Handle)
			return this == @Handle;
		else if (obj is ulong unsig)
			return this == unsig;
		else if (obj is long sig)
			return this == sig;
		else
			return false;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ModuleHandle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Handle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ulong other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(long other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(void* other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ModuleHandle a, ModuleHandle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ModuleHandle a, ModuleHandle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ModuleHandle a, Handle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ModuleHandle a, Handle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ModuleHandle a, void* b) => a.PointerValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ModuleHandle a, void* b) => a.PointerValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ModuleHandle a, ulong b) => a.UnsignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ModuleHandle a, ulong b) => a.UnsignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ModuleHandle a, long b) => a.SignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ModuleHandle a, long b) => a.SignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override int GetHashCode() => UnsignedValue.GetHashCode();

	#endregion

	#region Comparability

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(object? obj)
	{
		if (obj is ModuleHandle other)
			return CompareTo(other);
		else if (obj is Handle @Handle)
			return CompareTo(@Handle);
		else if (obj is ulong unsig)
			return CompareTo(unsig);
		else if (obj is long sig)
			return CompareTo(sig);
		else
			return 0;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(ModuleHandle other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(Handle other) => UnsignedValue.CompareTo(other.UnsignedValue);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(ulong other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(long other) => SignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(void* other) => UnsignedValue.CompareTo((ulong)other);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(ModuleHandle a, ModuleHandle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(ModuleHandle a, ModuleHandle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(ModuleHandle a, ModuleHandle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(ModuleHandle a, ModuleHandle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(ModuleHandle a, Handle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(ModuleHandle a, Handle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(ModuleHandle a, Handle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(ModuleHandle a, Handle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(ModuleHandle a, void* b) => a.PointerValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(ModuleHandle a, void* b) => a.PointerValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(ModuleHandle a, void* b) => a.PointerValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(ModuleHandle a, void* b) => a.PointerValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(ModuleHandle a, ulong b) => a.UnsignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(ModuleHandle a, ulong b) => a.UnsignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(ModuleHandle a, ulong b) => a.UnsignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(ModuleHandle a, ulong b) => a.UnsignedValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(ModuleHandle a, long b) => a.SignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(ModuleHandle a, long b) => a.SignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(ModuleHandle a, long b) => a.SignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(ModuleHandle a, long b) => a.SignedValue >= b;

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
    public static ModuleHandle Parse(string s, IFormatProvider? provider = null) => (ModuleHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out ModuleHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<ModuleHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ModuleHandle Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (ModuleHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out ModuleHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<ModuleHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ModuleHandle Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (ModuleHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out ModuleHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<ModuleHandle, ulong>(ref result));
    }

	#endregion
#endif

	#region Cast

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator ModuleHandle(Handle @base) => new(@base);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ModuleHandle(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ModuleHandle(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ModuleHandle(long sig) => new(sig);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Handle(ModuleHandle self) => new(self.PointerValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator void*(ModuleHandle h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(ModuleHandle h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(ModuleHandle h) => h.SignedValue;

	#endregion
}
/// <summary>
/// Handle to loaded instance (main .EXE)
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8),
	DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
	DebuggerStepThrough,
	SkipLocalsInit]
public unsafe readonly partial struct InstanceHandle :
	IEqualityOperators<InstanceHandle, InstanceHandle, bool>, IEquatable<InstanceHandle>,
	IEqualityOperators<InstanceHandle, ModuleHandle, bool>, IEquatable<ModuleHandle>,
	IEqualityOperators<InstanceHandle, Handle, bool>, IEquatable<Handle>,
    IEqualityOperators<InstanceHandle, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<InstanceHandle, long, bool>, IEquatable<long>,

#if ManagedObjects
	IComparable,
#endif

#if ManagedStrings
	IParsable<InstanceHandle>, ISpanParsable<InstanceHandle>, IUtf8SpanParsable<InstanceHandle>,
	IFormattable, ISpanFormattable, IUtf8SpanFormattable,
#endif

	IComparisonOperators<InstanceHandle, InstanceHandle, bool>, IComparable<InstanceHandle>,
	IComparisonOperators<InstanceHandle, ModuleHandle, bool>, IComparable<ModuleHandle>,
	IComparisonOperators<InstanceHandle, Handle, bool>, IComparable<Handle>,
    IComparisonOperators<InstanceHandle, ulong, bool>, IComparable<ulong>,
    IComparisonOperators<InstanceHandle, long, bool>, IComparable<long>
{
	#region Construct

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public InstanceHandle() => PointerValue = null;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public InstanceHandle(void* ptr) => PointerValue = ptr;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public InstanceHandle(ulong unsig) => UnsignedValue = unsig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public InstanceHandle(long sig) => SignedValue = sig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public InstanceHandle(ModuleHandle @base) => PointerValue = @base.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public InstanceHandle(Handle @base) => PointerValue = @base.PointerValue;

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly void* PointerValue;

	[FieldOffset(0)] public readonly ulong UnsignedValue;

	[FieldOffset(0)] public readonly long SignedValue;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is InstanceHandle other)
			return this == other;
		else if (obj is ModuleHandle @ModuleHandle)
			return this == @ModuleHandle;
		else if (obj is Handle @Handle)
			return this == @Handle;
		else if (obj is ulong unsig)
			return this == unsig;
		else if (obj is long sig)
			return this == sig;
		else
			return false;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(InstanceHandle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ModuleHandle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Handle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ulong other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(long other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(void* other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(InstanceHandle a, InstanceHandle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(InstanceHandle a, InstanceHandle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(InstanceHandle a, ModuleHandle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(InstanceHandle a, ModuleHandle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(InstanceHandle a, Handle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(InstanceHandle a, Handle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(InstanceHandle a, void* b) => a.PointerValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(InstanceHandle a, void* b) => a.PointerValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(InstanceHandle a, ulong b) => a.UnsignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(InstanceHandle a, ulong b) => a.UnsignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(InstanceHandle a, long b) => a.SignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(InstanceHandle a, long b) => a.SignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override int GetHashCode() => UnsignedValue.GetHashCode();

	#endregion

	#region Comparability

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(object? obj)
	{
		if (obj is InstanceHandle other)
			return CompareTo(other);
		else if (obj is ModuleHandle @ModuleHandle)
			return CompareTo(@ModuleHandle);
		else if (obj is Handle @Handle)
			return CompareTo(@Handle);
		else if (obj is ulong unsig)
			return CompareTo(unsig);
		else if (obj is long sig)
			return CompareTo(sig);
		else
			return 0;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(InstanceHandle other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(ModuleHandle other) => UnsignedValue.CompareTo(other.UnsignedValue);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(Handle other) => UnsignedValue.CompareTo(other.UnsignedValue);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(ulong other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(long other) => SignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(void* other) => UnsignedValue.CompareTo((ulong)other);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(InstanceHandle a, InstanceHandle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(InstanceHandle a, InstanceHandle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(InstanceHandle a, InstanceHandle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(InstanceHandle a, InstanceHandle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(InstanceHandle a, ModuleHandle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(InstanceHandle a, ModuleHandle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(InstanceHandle a, ModuleHandle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(InstanceHandle a, ModuleHandle b) => a.PointerValue >= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(InstanceHandle a, Handle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(InstanceHandle a, Handle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(InstanceHandle a, Handle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(InstanceHandle a, Handle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(InstanceHandle a, void* b) => a.PointerValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(InstanceHandle a, void* b) => a.PointerValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(InstanceHandle a, void* b) => a.PointerValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(InstanceHandle a, void* b) => a.PointerValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(InstanceHandle a, ulong b) => a.UnsignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(InstanceHandle a, ulong b) => a.UnsignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(InstanceHandle a, ulong b) => a.UnsignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(InstanceHandle a, ulong b) => a.UnsignedValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(InstanceHandle a, long b) => a.SignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(InstanceHandle a, long b) => a.SignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(InstanceHandle a, long b) => a.SignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(InstanceHandle a, long b) => a.SignedValue >= b;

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
    public static InstanceHandle Parse(string s, IFormatProvider? provider = null) => (InstanceHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out InstanceHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<InstanceHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InstanceHandle Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (InstanceHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out InstanceHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<InstanceHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InstanceHandle Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (InstanceHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out InstanceHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<InstanceHandle, ulong>(ref result));
    }

	#endregion
#endif

	#region Cast

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator InstanceHandle(ModuleHandle @base) => new(@base);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator InstanceHandle(Handle @base) => new(@base);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator InstanceHandle(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator InstanceHandle(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator InstanceHandle(long sig) => new(sig);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator ModuleHandle(InstanceHandle self) => new(self.PointerValue);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Handle(InstanceHandle self) => new(self.PointerValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator void*(InstanceHandle h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(InstanceHandle h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(InstanceHandle h) => h.SignedValue;

	#endregion
}
/// <summary>
/// Handle to global heap
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8),
	DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
	DebuggerStepThrough,
	SkipLocalsInit]
public unsafe readonly partial struct GlobalHeapHandle :
	IEqualityOperators<GlobalHeapHandle, GlobalHeapHandle, bool>, IEquatable<GlobalHeapHandle>,
	IEqualityOperators<GlobalHeapHandle, Handle, bool>, IEquatable<Handle>,
    IEqualityOperators<GlobalHeapHandle, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<GlobalHeapHandle, long, bool>, IEquatable<long>,

#if ManagedObjects
	IComparable,
#endif

#if ManagedStrings
	IParsable<GlobalHeapHandle>, ISpanParsable<GlobalHeapHandle>, IUtf8SpanParsable<GlobalHeapHandle>,
	IFormattable, ISpanFormattable, IUtf8SpanFormattable,
#endif

	IComparisonOperators<GlobalHeapHandle, GlobalHeapHandle, bool>, IComparable<GlobalHeapHandle>,
	IComparisonOperators<GlobalHeapHandle, Handle, bool>, IComparable<Handle>,
    IComparisonOperators<GlobalHeapHandle, ulong, bool>, IComparable<ulong>,
    IComparisonOperators<GlobalHeapHandle, long, bool>, IComparable<long>
{
	#region Construct

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public GlobalHeapHandle() => PointerValue = null;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public GlobalHeapHandle(void* ptr) => PointerValue = ptr;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public GlobalHeapHandle(ulong unsig) => UnsignedValue = unsig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public GlobalHeapHandle(long sig) => SignedValue = sig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public GlobalHeapHandle(Handle @base) => PointerValue = @base.PointerValue;

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly void* PointerValue;

	[FieldOffset(0)] public readonly ulong UnsignedValue;

	[FieldOffset(0)] public readonly long SignedValue;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is GlobalHeapHandle other)
			return this == other;
		else if (obj is Handle @Handle)
			return this == @Handle;
		else if (obj is ulong unsig)
			return this == unsig;
		else if (obj is long sig)
			return this == sig;
		else
			return false;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GlobalHeapHandle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Handle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ulong other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(long other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(void* other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GlobalHeapHandle a, GlobalHeapHandle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GlobalHeapHandle a, GlobalHeapHandle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GlobalHeapHandle a, Handle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GlobalHeapHandle a, Handle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GlobalHeapHandle a, void* b) => a.PointerValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GlobalHeapHandle a, void* b) => a.PointerValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GlobalHeapHandle a, ulong b) => a.UnsignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GlobalHeapHandle a, ulong b) => a.UnsignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GlobalHeapHandle a, long b) => a.SignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GlobalHeapHandle a, long b) => a.SignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override int GetHashCode() => UnsignedValue.GetHashCode();

	#endregion

	#region Comparability

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(object? obj)
	{
		if (obj is GlobalHeapHandle other)
			return CompareTo(other);
		else if (obj is Handle @Handle)
			return CompareTo(@Handle);
		else if (obj is ulong unsig)
			return CompareTo(unsig);
		else if (obj is long sig)
			return CompareTo(sig);
		else
			return 0;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(GlobalHeapHandle other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(Handle other) => UnsignedValue.CompareTo(other.UnsignedValue);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(ulong other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(long other) => SignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(void* other) => UnsignedValue.CompareTo((ulong)other);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(GlobalHeapHandle a, GlobalHeapHandle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(GlobalHeapHandle a, GlobalHeapHandle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(GlobalHeapHandle a, GlobalHeapHandle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(GlobalHeapHandle a, GlobalHeapHandle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(GlobalHeapHandle a, Handle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(GlobalHeapHandle a, Handle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(GlobalHeapHandle a, Handle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(GlobalHeapHandle a, Handle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(GlobalHeapHandle a, void* b) => a.PointerValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(GlobalHeapHandle a, void* b) => a.PointerValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(GlobalHeapHandle a, void* b) => a.PointerValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(GlobalHeapHandle a, void* b) => a.PointerValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(GlobalHeapHandle a, ulong b) => a.UnsignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(GlobalHeapHandle a, ulong b) => a.UnsignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(GlobalHeapHandle a, ulong b) => a.UnsignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(GlobalHeapHandle a, ulong b) => a.UnsignedValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(GlobalHeapHandle a, long b) => a.SignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(GlobalHeapHandle a, long b) => a.SignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(GlobalHeapHandle a, long b) => a.SignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(GlobalHeapHandle a, long b) => a.SignedValue >= b;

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
    public static GlobalHeapHandle Parse(string s, IFormatProvider? provider = null) => (GlobalHeapHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out GlobalHeapHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<GlobalHeapHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static GlobalHeapHandle Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (GlobalHeapHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out GlobalHeapHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<GlobalHeapHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static GlobalHeapHandle Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (GlobalHeapHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out GlobalHeapHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<GlobalHeapHandle, ulong>(ref result));
    }

	#endregion
#endif

	#region Cast

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator GlobalHeapHandle(Handle @base) => new(@base);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator GlobalHeapHandle(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator GlobalHeapHandle(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator GlobalHeapHandle(long sig) => new(sig);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Handle(GlobalHeapHandle self) => new(self.PointerValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator void*(GlobalHeapHandle h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(GlobalHeapHandle h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(GlobalHeapHandle h) => h.SignedValue;

	#endregion
}
/// <summary>
/// Handle to local heap
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8),
	DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
	DebuggerStepThrough,
	SkipLocalsInit]
public unsafe readonly partial struct LocalHeapHandle :
	IEqualityOperators<LocalHeapHandle, LocalHeapHandle, bool>, IEquatable<LocalHeapHandle>,
	IEqualityOperators<LocalHeapHandle, Handle, bool>, IEquatable<Handle>,
    IEqualityOperators<LocalHeapHandle, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<LocalHeapHandle, long, bool>, IEquatable<long>,

#if ManagedObjects
	IComparable,
#endif

#if ManagedStrings
	IParsable<LocalHeapHandle>, ISpanParsable<LocalHeapHandle>, IUtf8SpanParsable<LocalHeapHandle>,
	IFormattable, ISpanFormattable, IUtf8SpanFormattable,
#endif

	IComparisonOperators<LocalHeapHandle, LocalHeapHandle, bool>, IComparable<LocalHeapHandle>,
	IComparisonOperators<LocalHeapHandle, Handle, bool>, IComparable<Handle>,
    IComparisonOperators<LocalHeapHandle, ulong, bool>, IComparable<ulong>,
    IComparisonOperators<LocalHeapHandle, long, bool>, IComparable<long>
{
	#region Construct

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LocalHeapHandle() => PointerValue = null;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LocalHeapHandle(void* ptr) => PointerValue = ptr;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LocalHeapHandle(ulong unsig) => UnsignedValue = unsig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LocalHeapHandle(long sig) => SignedValue = sig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LocalHeapHandle(Handle @base) => PointerValue = @base.PointerValue;

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly void* PointerValue;

	[FieldOffset(0)] public readonly ulong UnsignedValue;

	[FieldOffset(0)] public readonly long SignedValue;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is LocalHeapHandle other)
			return this == other;
		else if (obj is Handle @Handle)
			return this == @Handle;
		else if (obj is ulong unsig)
			return this == unsig;
		else if (obj is long sig)
			return this == sig;
		else
			return false;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(LocalHeapHandle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Handle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ulong other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(long other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(void* other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(LocalHeapHandle a, LocalHeapHandle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(LocalHeapHandle a, LocalHeapHandle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(LocalHeapHandle a, Handle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(LocalHeapHandle a, Handle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(LocalHeapHandle a, void* b) => a.PointerValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(LocalHeapHandle a, void* b) => a.PointerValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(LocalHeapHandle a, ulong b) => a.UnsignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(LocalHeapHandle a, ulong b) => a.UnsignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(LocalHeapHandle a, long b) => a.SignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(LocalHeapHandle a, long b) => a.SignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override int GetHashCode() => UnsignedValue.GetHashCode();

	#endregion

	#region Comparability

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(object? obj)
	{
		if (obj is LocalHeapHandle other)
			return CompareTo(other);
		else if (obj is Handle @Handle)
			return CompareTo(@Handle);
		else if (obj is ulong unsig)
			return CompareTo(unsig);
		else if (obj is long sig)
			return CompareTo(sig);
		else
			return 0;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(LocalHeapHandle other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(Handle other) => UnsignedValue.CompareTo(other.UnsignedValue);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(ulong other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(long other) => SignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(void* other) => UnsignedValue.CompareTo((ulong)other);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(LocalHeapHandle a, LocalHeapHandle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(LocalHeapHandle a, LocalHeapHandle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(LocalHeapHandle a, LocalHeapHandle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(LocalHeapHandle a, LocalHeapHandle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(LocalHeapHandle a, Handle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(LocalHeapHandle a, Handle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(LocalHeapHandle a, Handle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(LocalHeapHandle a, Handle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(LocalHeapHandle a, void* b) => a.PointerValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(LocalHeapHandle a, void* b) => a.PointerValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(LocalHeapHandle a, void* b) => a.PointerValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(LocalHeapHandle a, void* b) => a.PointerValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(LocalHeapHandle a, ulong b) => a.UnsignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(LocalHeapHandle a, ulong b) => a.UnsignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(LocalHeapHandle a, ulong b) => a.UnsignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(LocalHeapHandle a, ulong b) => a.UnsignedValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(LocalHeapHandle a, long b) => a.SignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(LocalHeapHandle a, long b) => a.SignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(LocalHeapHandle a, long b) => a.SignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(LocalHeapHandle a, long b) => a.SignedValue >= b;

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
    public static LocalHeapHandle Parse(string s, IFormatProvider? provider = null) => (LocalHeapHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out LocalHeapHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<LocalHeapHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static LocalHeapHandle Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (LocalHeapHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out LocalHeapHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<LocalHeapHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static LocalHeapHandle Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (LocalHeapHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out LocalHeapHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<LocalHeapHandle, ulong>(ref result));
    }

	#endregion
#endif

	#region Cast

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator LocalHeapHandle(Handle @base) => new(@base);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator LocalHeapHandle(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator LocalHeapHandle(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator LocalHeapHandle(long sig) => new(sig);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Handle(LocalHeapHandle self) => new(self.PointerValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator void*(LocalHeapHandle h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(LocalHeapHandle h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(LocalHeapHandle h) => h.SignedValue;

	#endregion
}
/// <summary>
/// Handle to registry key
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8),
	DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
	DebuggerStepThrough,
	SkipLocalsInit]
public unsafe readonly partial struct KeyHandle :
	IEqualityOperators<KeyHandle, KeyHandle, bool>, IEquatable<KeyHandle>,
	IEqualityOperators<KeyHandle, Handle, bool>, IEquatable<Handle>,
    IEqualityOperators<KeyHandle, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<KeyHandle, long, bool>, IEquatable<long>,

#if ManagedObjects
	IComparable,
#endif

#if ManagedStrings
	IParsable<KeyHandle>, ISpanParsable<KeyHandle>, IUtf8SpanParsable<KeyHandle>,
	IFormattable, ISpanFormattable, IUtf8SpanFormattable,
#endif

	IComparisonOperators<KeyHandle, KeyHandle, bool>, IComparable<KeyHandle>,
	IComparisonOperators<KeyHandle, Handle, bool>, IComparable<Handle>,
    IComparisonOperators<KeyHandle, ulong, bool>, IComparable<ulong>,
    IComparisonOperators<KeyHandle, long, bool>, IComparable<long>
{
	#region Construct

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public KeyHandle() => PointerValue = null;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public KeyHandle(void* ptr) => PointerValue = ptr;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public KeyHandle(ulong unsig) => UnsignedValue = unsig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public KeyHandle(long sig) => SignedValue = sig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public KeyHandle(Handle @base) => PointerValue = @base.PointerValue;

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly void* PointerValue;

	[FieldOffset(0)] public readonly ulong UnsignedValue;

	[FieldOffset(0)] public readonly long SignedValue;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is KeyHandle other)
			return this == other;
		else if (obj is Handle @Handle)
			return this == @Handle;
		else if (obj is ulong unsig)
			return this == unsig;
		else if (obj is long sig)
			return this == sig;
		else
			return false;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(KeyHandle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Handle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ulong other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(long other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(void* other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(KeyHandle a, KeyHandle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(KeyHandle a, KeyHandle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(KeyHandle a, Handle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(KeyHandle a, Handle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(KeyHandle a, void* b) => a.PointerValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(KeyHandle a, void* b) => a.PointerValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(KeyHandle a, ulong b) => a.UnsignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(KeyHandle a, ulong b) => a.UnsignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(KeyHandle a, long b) => a.SignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(KeyHandle a, long b) => a.SignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override int GetHashCode() => UnsignedValue.GetHashCode();

	#endregion

	#region Comparability

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(object? obj)
	{
		if (obj is KeyHandle other)
			return CompareTo(other);
		else if (obj is Handle @Handle)
			return CompareTo(@Handle);
		else if (obj is ulong unsig)
			return CompareTo(unsig);
		else if (obj is long sig)
			return CompareTo(sig);
		else
			return 0;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(KeyHandle other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(Handle other) => UnsignedValue.CompareTo(other.UnsignedValue);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(ulong other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(long other) => SignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(void* other) => UnsignedValue.CompareTo((ulong)other);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(KeyHandle a, KeyHandle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(KeyHandle a, KeyHandle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(KeyHandle a, KeyHandle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(KeyHandle a, KeyHandle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(KeyHandle a, Handle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(KeyHandle a, Handle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(KeyHandle a, Handle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(KeyHandle a, Handle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(KeyHandle a, void* b) => a.PointerValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(KeyHandle a, void* b) => a.PointerValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(KeyHandle a, void* b) => a.PointerValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(KeyHandle a, void* b) => a.PointerValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(KeyHandle a, ulong b) => a.UnsignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(KeyHandle a, ulong b) => a.UnsignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(KeyHandle a, ulong b) => a.UnsignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(KeyHandle a, ulong b) => a.UnsignedValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(KeyHandle a, long b) => a.SignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(KeyHandle a, long b) => a.SignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(KeyHandle a, long b) => a.SignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(KeyHandle a, long b) => a.SignedValue >= b;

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
    public static KeyHandle Parse(string s, IFormatProvider? provider = null) => (KeyHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out KeyHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<KeyHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static KeyHandle Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (KeyHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out KeyHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<KeyHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static KeyHandle Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (KeyHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out KeyHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<KeyHandle, ulong>(ref result));
    }

	#endregion
#endif

	#region Cast

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator KeyHandle(Handle @base) => new(@base);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator KeyHandle(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator KeyHandle(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator KeyHandle(long sig) => new(sig);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Handle(KeyHandle self) => new(self.PointerValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator void*(KeyHandle h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(KeyHandle h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(KeyHandle h) => h.SignedValue;

	#endregion
}
/// <summary>
/// Handle to resource of module
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8),
	DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
	DebuggerStepThrough,
	SkipLocalsInit]
public unsafe readonly partial struct ResourceHandle :
	IEqualityOperators<ResourceHandle, ResourceHandle, bool>, IEquatable<ResourceHandle>,
	IEqualityOperators<ResourceHandle, Handle, bool>, IEquatable<Handle>,
    IEqualityOperators<ResourceHandle, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<ResourceHandle, long, bool>, IEquatable<long>,

#if ManagedObjects
	IComparable,
#endif

#if ManagedStrings
	IParsable<ResourceHandle>, ISpanParsable<ResourceHandle>, IUtf8SpanParsable<ResourceHandle>,
	IFormattable, ISpanFormattable, IUtf8SpanFormattable,
#endif

	IComparisonOperators<ResourceHandle, ResourceHandle, bool>, IComparable<ResourceHandle>,
	IComparisonOperators<ResourceHandle, Handle, bool>, IComparable<Handle>,
    IComparisonOperators<ResourceHandle, ulong, bool>, IComparable<ulong>,
    IComparisonOperators<ResourceHandle, long, bool>, IComparable<long>
{
	#region Construct

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ResourceHandle() => PointerValue = null;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ResourceHandle(void* ptr) => PointerValue = ptr;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ResourceHandle(ulong unsig) => UnsignedValue = unsig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ResourceHandle(long sig) => SignedValue = sig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public ResourceHandle(Handle @base) => PointerValue = @base.PointerValue;

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly void* PointerValue;

	[FieldOffset(0)] public readonly ulong UnsignedValue;

	[FieldOffset(0)] public readonly long SignedValue;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is ResourceHandle other)
			return this == other;
		else if (obj is Handle @Handle)
			return this == @Handle;
		else if (obj is ulong unsig)
			return this == unsig;
		else if (obj is long sig)
			return this == sig;
		else
			return false;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ResourceHandle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Handle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ulong other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(long other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(void* other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ResourceHandle a, ResourceHandle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ResourceHandle a, ResourceHandle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ResourceHandle a, Handle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ResourceHandle a, Handle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ResourceHandle a, void* b) => a.PointerValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ResourceHandle a, void* b) => a.PointerValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ResourceHandle a, ulong b) => a.UnsignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ResourceHandle a, ulong b) => a.UnsignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ResourceHandle a, long b) => a.SignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ResourceHandle a, long b) => a.SignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override int GetHashCode() => UnsignedValue.GetHashCode();

	#endregion

	#region Comparability

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(object? obj)
	{
		if (obj is ResourceHandle other)
			return CompareTo(other);
		else if (obj is Handle @Handle)
			return CompareTo(@Handle);
		else if (obj is ulong unsig)
			return CompareTo(unsig);
		else if (obj is long sig)
			return CompareTo(sig);
		else
			return 0;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(ResourceHandle other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(Handle other) => UnsignedValue.CompareTo(other.UnsignedValue);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(ulong other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(long other) => SignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(void* other) => UnsignedValue.CompareTo((ulong)other);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(ResourceHandle a, ResourceHandle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(ResourceHandle a, ResourceHandle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(ResourceHandle a, ResourceHandle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(ResourceHandle a, ResourceHandle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(ResourceHandle a, Handle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(ResourceHandle a, Handle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(ResourceHandle a, Handle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(ResourceHandle a, Handle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(ResourceHandle a, void* b) => a.PointerValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(ResourceHandle a, void* b) => a.PointerValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(ResourceHandle a, void* b) => a.PointerValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(ResourceHandle a, void* b) => a.PointerValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(ResourceHandle a, ulong b) => a.UnsignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(ResourceHandle a, ulong b) => a.UnsignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(ResourceHandle a, ulong b) => a.UnsignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(ResourceHandle a, ulong b) => a.UnsignedValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(ResourceHandle a, long b) => a.SignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(ResourceHandle a, long b) => a.SignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(ResourceHandle a, long b) => a.SignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(ResourceHandle a, long b) => a.SignedValue >= b;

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
    public static ResourceHandle Parse(string s, IFormatProvider? provider = null) => (ResourceHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out ResourceHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<ResourceHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ResourceHandle Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (ResourceHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out ResourceHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<ResourceHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ResourceHandle Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (ResourceHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out ResourceHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<ResourceHandle, ulong>(ref result));
    }

	#endregion
#endif

	#region Cast

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator ResourceHandle(Handle @base) => new(@base);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ResourceHandle(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ResourceHandle(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ResourceHandle(long sig) => new(sig);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Handle(ResourceHandle self) => new(self.PointerValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator void*(ResourceHandle h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(ResourceHandle h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(ResourceHandle h) => h.SignedValue;

	#endregion
}
/// <summary>
/// Struct over <see cref="ulong"/>, or <see cref="ulong"/> or <see langword="void"/>*. Abstraction over Win32 DeviceContextHandle
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8),
	DebuggerDisplay("{UnsignedValue.ToString(\"X16\"),nq}"),
	DebuggerStepThrough,
	SkipLocalsInit]
public unsafe readonly partial struct DeviceContextHandle :
	IEqualityOperators<DeviceContextHandle, DeviceContextHandle, bool>, IEquatable<DeviceContextHandle>,
	IEqualityOperators<DeviceContextHandle, Handle, bool>, IEquatable<Handle>,
    IEqualityOperators<DeviceContextHandle, ulong, bool>, IEquatable<ulong>,
    IEqualityOperators<DeviceContextHandle, long, bool>, IEquatable<long>,

#if ManagedObjects
	IComparable,
#endif

#if ManagedStrings
	IParsable<DeviceContextHandle>, ISpanParsable<DeviceContextHandle>, IUtf8SpanParsable<DeviceContextHandle>,
	IFormattable, ISpanFormattable, IUtf8SpanFormattable,
#endif

	IComparisonOperators<DeviceContextHandle, DeviceContextHandle, bool>, IComparable<DeviceContextHandle>,
	IComparisonOperators<DeviceContextHandle, Handle, bool>, IComparable<Handle>,
    IComparisonOperators<DeviceContextHandle, ulong, bool>, IComparable<ulong>,
    IComparisonOperators<DeviceContextHandle, long, bool>, IComparable<long>
{
	#region Construct

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public DeviceContextHandle() => PointerValue = null;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public DeviceContextHandle(void* ptr) => PointerValue = ptr;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public DeviceContextHandle(ulong unsig) => UnsignedValue = unsig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public DeviceContextHandle(long sig) => SignedValue = sig;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public DeviceContextHandle(Handle @base) => PointerValue = @base.PointerValue;

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly void* PointerValue;

	[FieldOffset(0)] public readonly ulong UnsignedValue;

	[FieldOffset(0)] public readonly long SignedValue;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals([NotNullWhen(true)] object? obj)
	{
		if (obj is DeviceContextHandle other)
			return this == other;
		else if (obj is Handle @Handle)
			return this == @Handle;
		else if (obj is ulong unsig)
			return this == unsig;
		else if (obj is long sig)
			return this == sig;
		else
			return false;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(DeviceContextHandle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Handle other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ulong other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(long other) => this == other;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(void* other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(DeviceContextHandle a, DeviceContextHandle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(DeviceContextHandle a, DeviceContextHandle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(DeviceContextHandle a, Handle b) => a.PointerValue == b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(DeviceContextHandle a, Handle b) => a.PointerValue != b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(DeviceContextHandle a, void* b) => a.PointerValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(DeviceContextHandle a, void* b) => a.PointerValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(DeviceContextHandle a, ulong b) => a.UnsignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(DeviceContextHandle a, ulong b) => a.UnsignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(DeviceContextHandle a, long b) => a.SignedValue == b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(DeviceContextHandle a, long b) => a.SignedValue != b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override int GetHashCode() => UnsignedValue.GetHashCode();

	#endregion

	#region Comparability

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(object? obj)
	{
		if (obj is DeviceContextHandle other)
			return CompareTo(other);
		else if (obj is Handle @Handle)
			return CompareTo(@Handle);
		else if (obj is ulong unsig)
			return CompareTo(unsig);
		else if (obj is long sig)
			return CompareTo(sig);
		else
			return 0;
	}
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(DeviceContextHandle other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(Handle other) => UnsignedValue.CompareTo(other.UnsignedValue);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(ulong other) => UnsignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(long other) => SignedValue.CompareTo(other);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly int CompareTo(void* other) => UnsignedValue.CompareTo((ulong)other);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(DeviceContextHandle a, DeviceContextHandle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(DeviceContextHandle a, DeviceContextHandle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(DeviceContextHandle a, DeviceContextHandle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(DeviceContextHandle a, DeviceContextHandle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(DeviceContextHandle a, Handle b) => a.PointerValue < b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(DeviceContextHandle a, Handle b) => a.PointerValue > b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(DeviceContextHandle a, Handle b) => a.PointerValue <= b.PointerValue;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(DeviceContextHandle a, Handle b) => a.PointerValue >= b.PointerValue;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(DeviceContextHandle a, void* b) => a.PointerValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(DeviceContextHandle a, void* b) => a.PointerValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(DeviceContextHandle a, void* b) => a.PointerValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(DeviceContextHandle a, void* b) => a.PointerValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(DeviceContextHandle a, ulong b) => a.UnsignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(DeviceContextHandle a, ulong b) => a.UnsignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(DeviceContextHandle a, ulong b) => a.UnsignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(DeviceContextHandle a, ulong b) => a.UnsignedValue >= b;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <(DeviceContextHandle a, long b) => a.SignedValue < b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >(DeviceContextHandle a, long b) => a.SignedValue > b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator <=(DeviceContextHandle a, long b) => a.SignedValue <= b;
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator >=(DeviceContextHandle a, long b) => a.SignedValue >= b;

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
    public static DeviceContextHandle Parse(string s, IFormatProvider? provider = null) => (DeviceContextHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(string s, IFormatProvider? provider, scoped out DeviceContextHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<DeviceContextHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DeviceContextHandle Parse(ReadOnlySpan<char> s, IFormatProvider? provider = null) => (DeviceContextHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, scoped out DeviceContextHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<DeviceContextHandle, ulong>(ref result));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static DeviceContextHandle Parse(ReadOnlySpan<byte> s, IFormatProvider? provider = null) => (DeviceContextHandle)ulong.Parse(s, provider);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> s, IFormatProvider provider, scoped out DeviceContextHandle result)
    {
        Unsafe.SkipInit(out result);
        return ulong.TryParse(s, provider, out Unsafe.As<DeviceContextHandle, ulong>(ref result));
    }

	#endregion
#endif

	#region Cast

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static explicit operator DeviceContextHandle(Handle @base) => new(@base);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator DeviceContextHandle(void* ptr) => new(ptr);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator DeviceContextHandle(ulong unsig) => new(unsig);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator DeviceContextHandle(long sig) => new(sig);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static implicit operator Handle(DeviceContextHandle self) => new(self.PointerValue);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator void*(DeviceContextHandle h) => h.PointerValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(DeviceContextHandle h) => h.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(DeviceContextHandle h) => h.SignedValue;

	#endregion
}
#nullable disable
