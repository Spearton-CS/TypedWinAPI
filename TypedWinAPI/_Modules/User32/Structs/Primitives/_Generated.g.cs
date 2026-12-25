#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.User32;

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 HotKey
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct HotKey :
	IEqualityOperators<HotKey, HotKey, bool>, IEquatable<HotKey>
{
	#region Construct

	public HotKey(
	uint Raw
	)
	{
		this.Raw = Raw;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly uint Raw;

	[FieldOffset(0)] public readonly byte VirtualKeyRaw;

	[FieldOffset(0)] public readonly VirtualKey VirtualKey;

	[FieldOffset(1)] public readonly SetHotKeyModifier Modifier;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is HotKey other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(HotKey other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(HotKey a, HotKey b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(HotKey a, HotKey b)
	{
		return
		!(a.Raw == b.Raw)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	HotKey
	{
		Raw: {{Raw}},

		VirtualKeyRaw: {{VirtualKeyRaw}},

		VirtualKey: {{VirtualKey}},

		Modifier: {{Modifier}}
	}
	""";

	#endregion
#endif
}

#nullable disable


