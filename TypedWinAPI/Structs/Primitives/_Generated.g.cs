#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI;

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 HResult
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct HResult :
	IEqualityOperators<HResult, HResult, bool>, IEquatable<HResult>
{

	#region Fields

	[FieldOffset(0)] public readonly int SignedValue;

	[FieldOffset(0)] public readonly uint UnsignedValue;

	#endregion

}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 Point32
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct Point32 :
	IEqualityOperators<Point32, Point32, bool>, IEquatable<Point32>
{
	#region Construct

	public Point32(
	int X,
	int Y
	)
	{
		this.X = X;

		this.Y = Y;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly int X;

	[FieldOffset(4)] public readonly int Y;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is Point32 other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Point32 other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Point32 a, Point32 b)
	{
		return
		a.X == b.X &&

		a.Y == b.Y
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Point32 a, Point32 b)
	{
		return
		!(a.X == b.X) &&

		!(a.Y == b.Y)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	Point32
	{
		X: {{X}},

		Y: {{Y}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 Size32
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct Size32 :
	IEqualityOperators<Size32, Size32, bool>, IEquatable<Size32>
{
	#region Construct

	public Size32(
	int Width,
	int Height
	)
	{
		this.Width = Width;

		this.Height = Height;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly int Width;

	[FieldOffset(4)] public readonly int Height;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is Size32 other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Size32 other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Size32 a, Size32 b)
	{
		return
		a.Width == b.Width &&

		a.Height == b.Height
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Size32 a, Size32 b)
	{
		return
		!(a.Width == b.Width) &&

		!(a.Height == b.Height)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	Size32
	{
		Width: {{Width}},

		Height: {{Height}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 Point16
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct Point16 :
	IEqualityOperators<Point16, Point16, bool>, IEquatable<Point16>
{
	#region Construct

	public Point16(
	short X,
	short Y
	)
	{
		this.X = X;

		this.Y = Y;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly short X;

	[FieldOffset(2)] public readonly short Y;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is Point16 other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Point16 other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Point16 a, Point16 b)
	{
		return
		a.X == b.X &&

		a.Y == b.Y
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Point16 a, Point16 b)
	{
		return
		!(a.X == b.X) &&

		!(a.Y == b.Y)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	Point16
	{
		X: {{X}},

		Y: {{Y}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// RGBX (0xXXBBGGRR) color format
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct ColorRGBX :
	IEqualityOperators<ColorRGBX, ColorRGBX, bool>, IEquatable<ColorRGBX>
{
	#region Construct

	public ColorRGBX(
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
	public readonly override bool Equals(object? obj) => obj is ColorRGBX other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ColorRGBX other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ColorRGBX a, ColorRGBX b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ColorRGBX a, ColorRGBX b)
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
	ColorRGBX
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
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 WParam
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct WParam :
	IEqualityOperators<WParam, WParam, bool>, IEquatable<WParam>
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
	public readonly override bool Equals(object? obj) => obj is WParam other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(WParam other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(WParam a, WParam b)
	{
		return
		a.SignedValue == b.SignedValue
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(WParam a, WParam b)
	{
		return
		!(a.SignedValue == b.SignedValue)
;
	}

	#endregion
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 LResult
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct LResult :
	IEqualityOperators<LResult, LResult, bool>, IEquatable<LResult>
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
	public readonly override bool Equals(object? obj) => obj is LResult other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(LResult other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(LResult a, LResult b)
	{
		return
		a.SignedValue == b.SignedValue
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(LResult a, LResult b)
	{
		return
		!(a.SignedValue == b.SignedValue)
;
	}

	#endregion
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 LParam
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct LParam :
	IEqualityOperators<LParam, LParam, bool>, IEquatable<LParam>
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
	public readonly override bool Equals(object? obj) => obj is LParam other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(LParam other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(LParam a, LParam b)
	{
		return
		a.SignedValue == b.SignedValue
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(LParam a, LParam b)
	{
		return
		!(a.SignedValue == b.SignedValue)
;
	}

	#endregion
}

#nullable disable


