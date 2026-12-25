#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.GDIPlus;

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 GraphicsContainer
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct GraphicsContainer :
	IEqualityOperators<GraphicsContainer, GraphicsContainer, bool>, IEquatable<GraphicsContainer>
{
	#region Construct

	public GraphicsContainer(
	uint Raw
	)
	{
		this.Raw = Raw;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly uint Raw;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is GraphicsContainer other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GraphicsContainer other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GraphicsContainer a, GraphicsContainer b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GraphicsContainer a, GraphicsContainer b)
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
	GraphicsContainer
	{
		Raw: {{Raw}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 PointF
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct PointF :
	IEqualityOperators<PointF, PointF, bool>, IEquatable<PointF>
{
	#region Construct

	public PointF(
	float X,
	float Y
	)
	{
		this.X = X;

		this.Y = Y;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly float X;

	[FieldOffset(4)] public readonly float Y;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PointF other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(PointF other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(PointF a, PointF b)
	{
		return
		a.X == b.X &&

		a.Y == b.Y
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(PointF a, PointF b)
	{
		return
		!(a.X == b.X) &&

		!(a.Y == b.Y)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	PointF
	{
		X: {{X}},

		Y: {{Y}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 SizeF
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct SizeF :
	IEqualityOperators<SizeF, SizeF, bool>, IEquatable<SizeF>
{
	#region Construct

	public SizeF(
	float Width,
	float Height
	)
	{
		this.Width = Width;

		this.Height = Height;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly float Width;

	[FieldOffset(4)] public readonly float Height;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is SizeF other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(SizeF other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(SizeF a, SizeF b)
	{
		return
		a.Width == b.Width &&

		a.Height == b.Height
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(SizeF a, SizeF b)
	{
		return
		!(a.Width == b.Width) &&

		!(a.Height == b.Height)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	SizeF
	{
		Width: {{Width}},

		Height: {{Height}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 ARGB
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct ARGB :
	IEqualityOperators<ARGB, ARGB, bool>, IEquatable<ARGB>
{
	#region Construct

	public ARGB(
	uint Raw
	)
	{
		this.Raw = Raw;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly uint Raw;

	[FieldOffset(0)] public readonly byte B;

	[FieldOffset(1)] public readonly byte G;

	[FieldOffset(2)] public readonly byte R;

	[FieldOffset(3)] public readonly byte A;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is ARGB other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ARGB other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ARGB a, ARGB b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ARGB a, ARGB b)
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
	ARGB
	{
		Raw: {{Raw}},

		B: {{B}},

		G: {{G}},

		R: {{R}},

		A: {{A}}
	}
	""";

	#endregion
#endif
}

#nullable disable


