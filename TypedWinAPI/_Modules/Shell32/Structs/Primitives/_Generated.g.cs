#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Shell32;

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 2. Abstraction over Win32 SHITEMID
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 2)]
public unsafe readonly partial struct SHITEMID :
	IEqualityOperators<SHITEMID, SHITEMID, bool>, IEquatable<SHITEMID>
{
	#region Construct

	public SHITEMID(
	ushort cb
	)
	{
		this.cb = cb;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly ushort cb;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is SHITEMID other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(SHITEMID other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(SHITEMID a, SHITEMID b)
	{
		return
		a.cb == b.cb
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(SHITEMID a, SHITEMID b)
	{
		return
		!(a.cb == b.cb)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	SHITEMID
	{
		cb: {{cb}}
	}
	""";

	#endregion
#endif
}

#nullable disable


