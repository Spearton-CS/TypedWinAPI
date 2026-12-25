#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI;

/// <summary>
/// Blittable (unmanaged) small struct with size 16. Abstraction over Win32 RECT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public unsafe readonly partial struct RECT :
	IEqualityOperators<RECT, RECT, bool>, IEquatable<RECT>
{
	#region Construct

	public RECT(
int left,
int top,
int right,
int bottom
	)
	{
		this.left = left;

		this.top = top;

		this.right = right;

		this.bottom = bottom;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly int left;

	[FieldOffset(4)] public readonly int top;

	[FieldOffset(8)] public readonly int right;

	[FieldOffset(12)] public readonly int bottom;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is RECT other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(RECT other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(RECT a, RECT b)
	{
		return
		a.left == b.left &&

		a.top == b.top &&

		a.right == b.right &&

		a.bottom == b.bottom
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(RECT a, RECT b)
	{
		return
		!(a.left == b.left) ||

		!(a.top == b.top) ||

		!(a.right == b.right) ||

		!(a.bottom == b.bottom)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	RECT
	{
		left: {{left}},

		top: {{top}},

		right: {{right}},

		bottom: {{bottom}}
	}
	""";

	#endregion
#endif
}
#nullable disable


