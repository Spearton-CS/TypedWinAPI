#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.MSimg32;

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 BLENDFUNCTION
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct BLENDFUNCTION :
	IEqualityOperators<BLENDFUNCTION, BLENDFUNCTION, bool>, IEquatable<BLENDFUNCTION>
{

	#region Fields

	[FieldOffset(0)] public readonly int SignedRaw;

	[FieldOffset(0)] public readonly uint UnsignedRaw;

	[FieldOffset(0)] public readonly BlendOp BlendOp;

	[FieldOffset(1)] public readonly byte BlendFlags;

	[FieldOffset(2)] public readonly byte SourceConstantAlpha;

	[FieldOffset(3)] public readonly AlphaFormat AlphaFormat;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is BLENDFUNCTION other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(BLENDFUNCTION other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(BLENDFUNCTION a, BLENDFUNCTION b)
	{
		return
		a.SignedRaw == b.SignedRaw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(BLENDFUNCTION a, BLENDFUNCTION b)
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
	BLENDFUNCTION
	{
		SignedRaw: {{SignedRaw}},

		UnsignedRaw: {{UnsignedRaw}},

		BlendOp: {{BlendOp}},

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
public unsafe readonly partial struct GRADIENT_RECT :
	IEqualityOperators<GRADIENT_RECT, GRADIENT_RECT, bool>, IEquatable<GRADIENT_RECT>
{
	#region Construct

	public GRADIENT_RECT(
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
	public readonly override bool Equals(object? obj) => obj is GRADIENT_RECT other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GRADIENT_RECT other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GRADIENT_RECT a, GRADIENT_RECT b)
	{
		return
		a.UpperLeft == b.UpperLeft &&

		a.LowerRight == b.LowerRight
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GRADIENT_RECT a, GRADIENT_RECT b)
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
	GRADIENT_RECT
	{
		UpperLeft: {{UpperLeft}},

		LowerRight: {{LowerRight}}
	}
	""";

	#endregion
#endif
}

#nullable disable


