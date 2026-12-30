#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Shell32;

/// <summary>
/// Blittable (unmanaged) variable-length header with size 2. Followed in memory by raw item ID bytes. WinAPI: SHITEMID
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 2)]
public unsafe readonly partial struct ShellItemId :
	IEqualityOperators<ShellItemId, ShellItemId, bool>, IEquatable<ShellItemId>
{
	#region Construct

	public ShellItemId(
	ushort Size
	)
	{
		this.Size = Size;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly ushort Size;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is ShellItemId other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ShellItemId other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ShellItemId a, ShellItemId b)
	{
		return
		a.Size == b.Size
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ShellItemId a, ShellItemId b)
	{
		return
		!(a.Size == b.Size)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	ShellItemId
	{
		Size: {{Size}}
	}
	""";

	#endregion
#endif
}

#nullable disable


