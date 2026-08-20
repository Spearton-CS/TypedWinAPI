#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

namespace TypedWinAPI.GDI32;

/// <summary>
/// RGBX (0xXXBBGGRR) color format
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct ColorRef :
	IEqualityOperators<ColorRef, ColorRef, bool>, IEquatable<ColorRef>
{
	#region Construct

	public ColorRef(
	uint Raw
	)
	{
		this.Raw = Raw;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly uint Raw;

	[FieldOffset(0)] public readonly byte R;

	[FieldOffset(1)] public readonly byte G;

	[FieldOffset(2)] public readonly byte B;

	[FieldOffset(3)] public readonly byte X;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is ColorRef other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ColorRef other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ColorRef a, ColorRef b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ColorRef a, ColorRef b)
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
	ColorRef
	{
		Raw: {{Raw}},

		R: {{R}},

		G: {{G}},

		B: {{B}},

		X: {{X}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// BGRX (0xXXRRGGBB) color format
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct RGBQuad :
	IEqualityOperators<RGBQuad, RGBQuad, bool>, IEquatable<RGBQuad>
{
	#region Construct

	public RGBQuad(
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

	[FieldOffset(3)] public readonly byte X;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is RGBQuad other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(RGBQuad other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(RGBQuad a, RGBQuad b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(RGBQuad a, RGBQuad b)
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
	RGBQuad
	{
		Raw: {{Raw}},

		B: {{B}},

		G: {{G}},

		R: {{R}},

		X: {{X}}
	}
	""";

	#endregion
#endif
}

#nullable disable

