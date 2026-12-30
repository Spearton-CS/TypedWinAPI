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
public unsafe partial struct GradientTriangle :
	IEqualityOperators<GradientTriangle, GradientTriangle, bool>, IEquatable<GradientTriangle>
{
	#region Construct

	public GradientTriangle(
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
	public readonly override bool Equals(object? obj) => obj is GradientTriangle other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GradientTriangle other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GradientTriangle a, GradientTriangle b)
	{
		return
		a.Vertex1 == b.Vertex1 &&

		a.Vertex2 == b.Vertex2 &&

		a.Vertex3 == b.Vertex3
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GradientTriangle a, GradientTriangle b)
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
	GradientTriangle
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
public unsafe partial struct TriangleVertex :
	IEqualityOperators<TriangleVertex, TriangleVertex, bool>, IEquatable<TriangleVertex>
{
	#region Construct

	public TriangleVertex(
int X,
int Y,
ushort R,
ushort G,
ushort B,
ushort A
	)
	{
		this.X = X;

		this.Y = Y;

		this.R = R;

		this.G = G;

		this.B = B;

		this.A = A;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public int X;

	[FieldOffset(4)] public int Y;

	[FieldOffset(8)] public ushort R;

	[FieldOffset(10)] public ushort G;

	[FieldOffset(12)] public ushort B;

	[FieldOffset(14)] public ushort A;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is TriangleVertex other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(TriangleVertex other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(TriangleVertex a, TriangleVertex b)
	{
		return
		a.X == b.X &&

		a.Y == b.Y &&

		a.R == b.R &&

		a.G == b.G &&

		a.B == b.B &&

		a.A == b.A
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(TriangleVertex a, TriangleVertex b)
	{
		return
		!(a.X == b.X) ||

		!(a.Y == b.Y) ||

		!(a.R == b.R) ||

		!(a.G == b.G) ||

		!(a.B == b.B) ||

		!(a.A == b.A)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	TriangleVertex
	{
		X: {{X}},

		Y: {{Y}},

		R: {{R}},

		G: {{G}},

		B: {{B}},

		A: {{A}}
	}
	""";

	#endregion
#endif
}
#nullable disable


