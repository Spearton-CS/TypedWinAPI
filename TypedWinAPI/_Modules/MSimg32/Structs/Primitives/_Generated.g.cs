#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.MSimg32;

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 BlendFunction
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct BlendFunction :
	IEqualityOperators<BlendFunction, BlendFunction, bool>, IEquatable<BlendFunction>
{

	#region Fields

	[FieldOffset(0)] public readonly int SignedRaw;

	[FieldOffset(0)] public readonly uint UnsignedRaw;

	[FieldOffset(0)] public readonly BlendOperation BlendOperation;

	[FieldOffset(1)] public readonly byte BlendFlags;

	[FieldOffset(2)] public readonly byte SourceConstantAlpha;

	[FieldOffset(3)] public readonly AlphaFormat AlphaFormat;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is BlendFunction other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(BlendFunction other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(BlendFunction a, BlendFunction b)
	{
		return
		a.SignedRaw == b.SignedRaw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(BlendFunction a, BlendFunction b)
	{
		return
		!(a.SignedRaw == b.SignedRaw)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	BlendFunction
	{
		SignedRaw: {{SignedRaw}},

		UnsignedRaw: {{UnsignedRaw}},

		BlendOperation: {{BlendOperation}},

		BlendFlags: {{BlendFlags}},

		SourceConstantAlpha: {{SourceConstantAlpha}},

		AlphaFormat: {{AlphaFormat}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Specifies the index of two vertices in the pVertex array in the GradientFill function.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct GradientRectangle :
	IEqualityOperators<GradientRectangle, GradientRectangle, bool>, IEquatable<GradientRectangle>
{
	#region Construct

	public GradientRectangle(
	uint UpperLeft,
	uint LowerRight
	)
	{
		this.UpperLeft = UpperLeft;

		this.LowerRight = LowerRight;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly uint UpperLeft;

	[FieldOffset(4)] public readonly uint LowerRight;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is GradientRectangle other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GradientRectangle other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GradientRectangle a, GradientRectangle b)
	{
		return
		a.UpperLeft == b.UpperLeft &&

		a.LowerRight == b.LowerRight
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GradientRectangle a, GradientRectangle b)
	{
		return
		!(a.UpperLeft == b.UpperLeft) &&

		!(a.LowerRight == b.LowerRight)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	GradientRectangle
	{
		UpperLeft: {{UpperLeft}},

		LowerRight: {{LowerRight}}
	}
	""";

	#endregion
#endif
}

#nullable disable


