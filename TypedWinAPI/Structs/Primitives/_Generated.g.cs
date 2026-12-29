#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI;

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 HRESULT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct HRESULT :
	IEqualityOperators<HRESULT, HRESULT, bool>, IEquatable<HRESULT>
{

	#region Fields

	[FieldOffset(0)] public readonly int SignedValue;

	[FieldOffset(0)] public readonly uint UnsignedValue;

	#endregion

}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 POINT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct POINT :
	IEqualityOperators<POINT, POINT, bool>, IEquatable<POINT>
{
	#region Construct

	public POINT(
	int x,
	int y
	)
	{
		this.x = x;

		this.y = y;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly int x;

	[FieldOffset(4)] public readonly int y;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is POINT other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(POINT other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(POINT a, POINT b)
	{
		return
		a.x == b.x &&

		a.y == b.y
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(POINT a, POINT b)
	{
		return
		!(a.x == b.x) &&

		!(a.y == b.y)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	POINT
	{
		x: {{x}},

		y: {{y}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 SIZE
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct SIZE :
	IEqualityOperators<SIZE, SIZE, bool>, IEquatable<SIZE>
{
	#region Construct

	public SIZE(
	int cx,
	int cy
	)
	{
		this.cx = cx;

		this.cy = cy;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly int cx;

	[FieldOffset(4)] public readonly int cy;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is SIZE other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(SIZE other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(SIZE a, SIZE b)
	{
		return
		a.cx == b.cx &&

		a.cy == b.cy
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(SIZE a, SIZE b)
	{
		return
		!(a.cx == b.cx) &&

		!(a.cy == b.cy)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	SIZE
	{
		cx: {{cx}},

		cy: {{cy}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 POINTS
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct POINTS :
	IEqualityOperators<POINTS, POINTS, bool>, IEquatable<POINTS>
{
	#region Construct

	public POINTS(
	short x,
	short y
	)
	{
		this.x = x;

		this.y = y;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly short x;

	[FieldOffset(2)] public readonly short y;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is POINTS other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(POINTS other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(POINTS a, POINTS b)
	{
		return
		a.x == b.x &&

		a.y == b.y
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(POINTS a, POINTS b)
	{
		return
		!(a.x == b.x) &&

		!(a.y == b.y)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	POINTS
	{
		x: {{x}},

		y: {{y}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// RGBX (0xXXBBGGRR) color format
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct COLORREF :
	IEqualityOperators<COLORREF, COLORREF, bool>, IEquatable<COLORREF>
{
	#region Construct

	public COLORREF(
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
	public readonly override bool Equals(object? obj) => obj is COLORREF other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(COLORREF other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(COLORREF a, COLORREF b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(COLORREF a, COLORREF b)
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
	COLORREF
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
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 WPARAM
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct WPARAM :
	IEqualityOperators<WPARAM, WPARAM, bool>, IEquatable<WPARAM>
{

	#region Fields

	[FieldOffset(0)] public readonly long SignedValue;

	[FieldOffset(0)] public readonly ulong UnsignedValue;

	[FieldOffset(0)] public readonly void* PointerValue;

	[FieldOffset(0)] public readonly Handle HandleValue;

	[FieldOffset(0)] public readonly Handle16 Handle16Value;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is WPARAM other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(WPARAM other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(WPARAM a, WPARAM b)
	{
		return
		a.SignedValue == b.SignedValue
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(WPARAM a, WPARAM b)
	{
		return
		!(a.SignedValue == b.SignedValue)
;
	}

	#endregion
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 LRESULT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct LRESULT :
	IEqualityOperators<LRESULT, LRESULT, bool>, IEquatable<LRESULT>
{

	#region Fields

	[FieldOffset(0)] public readonly long SignedValue;

	[FieldOffset(0)] public readonly ulong UnsignedValue;

	[FieldOffset(0)] public readonly void* PointerValue;

	[FieldOffset(0)] public readonly Handle HandleValue;

	[FieldOffset(0)] public readonly Handle16 Handle16Value;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is LRESULT other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(LRESULT other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(LRESULT a, LRESULT b)
	{
		return
		a.SignedValue == b.SignedValue
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(LRESULT a, LRESULT b)
	{
		return
		!(a.SignedValue == b.SignedValue)
;
	}

	#endregion
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 LPARAM
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct LPARAM :
	IEqualityOperators<LPARAM, LPARAM, bool>, IEquatable<LPARAM>
{

	#region Fields

	[FieldOffset(0)] public readonly long SignedValue;

	[FieldOffset(0)] public readonly ulong UnsignedValue;

	[FieldOffset(0)] public readonly void* PointerValue;

	[FieldOffset(0)] public readonly Handle HandleValue;

	[FieldOffset(0)] public readonly Handle16 Handle16Value;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is LPARAM other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(LPARAM other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(LPARAM a, LPARAM b)
	{
		return
		a.SignedValue == b.SignedValue
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(LPARAM a, LPARAM b)
	{
		return
		!(a.SignedValue == b.SignedValue)
;
	}

	#endregion
}

#nullable disable


