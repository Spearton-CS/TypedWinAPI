#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI;

/// <summary>
/// Blittable (unmanaged) small struct with size 16. Abstraction over Win32 Rectangle32
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public unsafe readonly partial struct Rectangle32 :
	IEqualityOperators<Rectangle32, Rectangle32, bool>, IEquatable<Rectangle32>
{
	#region Construct

	public Rectangle32(
int Left,
int Top,
int Right,
int Bottom
	)
	{
		this.Left = Left;

		this.Top = Top;

		this.Right = Right;

		this.Bottom = Bottom;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly int Left;

	[FieldOffset(4)] public readonly int Top;

	[FieldOffset(8)] public readonly int Right;

	[FieldOffset(12)] public readonly int Bottom;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is Rectangle32 other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Rectangle32 other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Rectangle32 a, Rectangle32 b)
	{
		return
		a.Left == b.Left &&

		a.Top == b.Top &&

		a.Right == b.Right &&

		a.Bottom == b.Bottom
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Rectangle32 a, Rectangle32 b)
	{
		return
		!(a.Left == b.Left) ||

		!(a.Top == b.Top) ||

		!(a.Right == b.Right) ||

		!(a.Bottom == b.Bottom)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	Rectangle32
	{
		Left: {{Left}},

		Top: {{Top}},

		Right: {{Right}},

		Bottom: {{Bottom}}
	}
	""";

	#endregion
#endif
}
#nullable disable


