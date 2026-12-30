#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.GDIPlus;

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 GpGraphicsContainer
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct GpGraphicsContainer :
	IEqualityOperators<GpGraphicsContainer, GpGraphicsContainer, bool>, IEquatable<GpGraphicsContainer>
{
	#region Construct

	public GpGraphicsContainer(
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
	public readonly override bool Equals(object? obj) => obj is GpGraphicsContainer other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GpGraphicsContainer other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GpGraphicsContainer a, GpGraphicsContainer b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GpGraphicsContainer a, GpGraphicsContainer b)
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
	GpGraphicsContainer
	{
		Raw: {{Raw}}
	}
	""";

	#endregion
#endif
}

#nullable disable


