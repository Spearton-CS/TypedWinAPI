#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.GDI32;

/// <summary>
/// BGRX (0xXXRRGGBB) color format
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct ColorBGRX :
	IEqualityOperators<ColorBGRX, ColorBGRX, bool>, IEquatable<ColorBGRX>
{
	#region Construct

	public ColorBGRX(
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
	public readonly override bool Equals(object? obj) => obj is ColorBGRX other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ColorBGRX other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ColorBGRX a, ColorBGRX b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ColorBGRX a, ColorBGRX b)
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
	ColorBGRX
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


