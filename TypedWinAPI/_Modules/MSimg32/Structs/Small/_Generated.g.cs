#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.MSimg32;

/// <summary>
/// Specifies the index of three vertices in the pVertex array in the GradientFill function.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 12)]
public unsafe partial struct GRADIENT_TRIANGLE :
	IEqualityOperators<GRADIENT_TRIANGLE, GRADIENT_TRIANGLE, bool>, IEquatable<GRADIENT_TRIANGLE>
{
	#region Construct

	public GRADIENT_TRIANGLE(
uint Vertex1,
uint Vertex2,
uint Vertex3
	)
	{
		this.Vertex1 = Vertex1;

		this.Vertex2 = Vertex2;

		this.Vertex3 = Vertex3;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public uint Vertex1;

	[FieldOffset(4)] public uint Vertex2;

	[FieldOffset(8)] public uint Vertex3;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is GRADIENT_TRIANGLE other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GRADIENT_TRIANGLE other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GRADIENT_TRIANGLE a, GRADIENT_TRIANGLE b)
	{
		return
		a.Vertex1 == b.Vertex1 &&

		a.Vertex2 == b.Vertex2 &&

		a.Vertex3 == b.Vertex3
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GRADIENT_TRIANGLE a, GRADIENT_TRIANGLE b)
	{
		return
		!(a.Vertex1 == b.Vertex1) ||

		!(a.Vertex2 == b.Vertex2) ||

		!(a.Vertex3 == b.Vertex3)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	GRADIENT_TRIANGLE
	{
		Vertex1: {{Vertex1}},

		Vertex2: {{Vertex2}},

		Vertex3: {{Vertex3}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Contains color information and position information for GradientFill.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public unsafe partial struct TRIVERTEX :
	IEqualityOperators<TRIVERTEX, TRIVERTEX, bool>, IEquatable<TRIVERTEX>
{
	#region Construct

	public TRIVERTEX(
int x,
int y,
ushort Red,
ushort Green,
ushort Blue,
ushort Alpha
	)
	{
		this.x = x;

		this.y = y;

		this.Red = Red;

		this.Green = Green;

		this.Blue = Blue;

		this.Alpha = Alpha;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public int x;

	[FieldOffset(4)] public int y;

	[FieldOffset(8)] public ushort Red;

	[FieldOffset(10)] public ushort Green;

	[FieldOffset(12)] public ushort Blue;

	[FieldOffset(14)] public ushort Alpha;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is TRIVERTEX other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(TRIVERTEX other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(TRIVERTEX a, TRIVERTEX b)
	{
		return
		a.x == b.x &&

		a.y == b.y &&

		a.Red == b.Red &&

		a.Green == b.Green &&

		a.Blue == b.Blue &&

		a.Alpha == b.Alpha
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(TRIVERTEX a, TRIVERTEX b)
	{
		return
		!(a.x == b.x) ||

		!(a.y == b.y) ||

		!(a.Red == b.Red) ||

		!(a.Green == b.Green) ||

		!(a.Blue == b.Blue) ||

		!(a.Alpha == b.Alpha)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	TRIVERTEX
	{
		x: {{x}},

		y: {{y}},

		Red: {{Red}},

		Green: {{Green}},

		Blue: {{Blue}},

		Alpha: {{Alpha}}
	}
	""";

	#endregion
#endif
}
#nullable disable


