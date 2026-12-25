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
public unsafe readonly partial struct RGBQUAD :
	IEqualityOperators<RGBQUAD, RGBQUAD, bool>, IEquatable<RGBQUAD>
{
	#region Construct

	public RGBQUAD(
	uint Raw
	)
	{
		this.Raw = Raw;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly uint Raw;

	[FieldOffset(0)] public readonly byte rgbBlue;

	[FieldOffset(1)] public readonly byte rgbGreen;

	[FieldOffset(2)] public readonly byte rgbRed;

	[FieldOffset(3)] public readonly byte rgbReserved;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is RGBQUAD other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(RGBQUAD other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(RGBQUAD a, RGBQUAD b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(RGBQUAD a, RGBQUAD b)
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
	RGBQUAD
	{
		Raw: {{Raw}},

		rgbBlue: {{rgbBlue}},

		rgbGreen: {{rgbGreen}},

		rgbRed: {{rgbRed}},

		rgbReserved: {{rgbReserved}}
	}
	""";

	#endregion
#endif
}

#nullable disable


