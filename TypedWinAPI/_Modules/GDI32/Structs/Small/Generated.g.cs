#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

namespace TypedWinAPI.GDI32;

/// <summary>
/// Blittable (unmanaged) small struct with size 32. Abstraction over Win32 Bitmap
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 32)]
public unsafe partial struct Bitmap :
	IEqualityOperators<Bitmap, Bitmap, bool>, IEquatable<Bitmap>
{
	#region Construct

	public Bitmap(
int bmType,
int bmWidth,
int bmHeight,
int bmWidthBytes,
ushort bmPlanes,
BitDepth bmBitsPixel,
void* bmBits
	)
	{
		this.bmType = bmType;

		this.bmWidth = bmWidth;

		this.bmHeight = bmHeight;

		this.bmWidthBytes = bmWidthBytes;

		this.bmPlanes = bmPlanes;

		this.bmBitsPixel = bmBitsPixel;

		this.bmBits = bmBits;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public int bmType;

	[FieldOffset(4)] public int bmWidth;

	[FieldOffset(8)] public int bmHeight;

	[FieldOffset(12)] public int bmWidthBytes;

	[FieldOffset(16)] public ushort bmPlanes;

	[FieldOffset(18)] public BitDepth bmBitsPixel;

	[FieldOffset(24)] public void* bmBits;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is Bitmap other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Bitmap other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Bitmap a, Bitmap b)
	{
		return
		a.bmType == b.bmType &&

		a.bmWidth == b.bmWidth &&

		a.bmHeight == b.bmHeight &&

		a.bmWidthBytes == b.bmWidthBytes &&

		a.bmPlanes == b.bmPlanes &&

		a.bmBitsPixel == b.bmBitsPixel &&

		a.bmBits == b.bmBits
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Bitmap a, Bitmap b)
	{
		return
		!(a.bmType == b.bmType) ||

		!(a.bmWidth == b.bmWidth) ||

		!(a.bmHeight == b.bmHeight) ||

		!(a.bmWidthBytes == b.bmWidthBytes) ||

		!(a.bmPlanes == b.bmPlanes) ||

		!(a.bmBitsPixel == b.bmBitsPixel) ||

		!(a.bmBits == b.bmBits)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	Bitmap
	{
		bmType: {{bmType}},

		bmWidth: {{bmWidth}},

		bmHeight: {{bmHeight}},

		bmWidthBytes: {{bmWidthBytes}},

		bmPlanes: {{bmPlanes}},

		bmBitsPixel: {{bmBitsPixel}},

		bmBits: {{(nuint)bmBits:X16}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 40. Abstraction over Win32 BitmapInfo
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct BitmapInfo :
	IEqualityOperators<BitmapInfo, BitmapInfo, bool>, IEquatable<BitmapInfo>
{
	#region Construct

	public BitmapInfo(
int biSize,
int biWidth,
int biHeight,
short biPlanes,
BitCount biBitCount,
Compression biCompression,
int biSizeImage,
int biXPelsPerMeter,
int biYPelsPerMeter,
int biClrUsed,
int biClrImportant
	)
	{
		this.biSize = biSize;

		this.biWidth = biWidth;

		this.biHeight = biHeight;

		this.biPlanes = biPlanes;

		this.biBitCount = biBitCount;

		this.biCompression = biCompression;

		this.biSizeImage = biSizeImage;

		this.biXPelsPerMeter = biXPelsPerMeter;

		this.biYPelsPerMeter = biYPelsPerMeter;

		this.biClrUsed = biClrUsed;

		this.biClrImportant = biClrImportant;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public int biSize;

	[FieldOffset(4)] public int biWidth;

	[FieldOffset(8)] public int biHeight;

	[FieldOffset(12)] public short biPlanes;

	[FieldOffset(14)] public BitCount biBitCount;

	[FieldOffset(16)] public Compression biCompression;

	[FieldOffset(20)] public int biSizeImage;

	[FieldOffset(24)] public int biXPelsPerMeter;

	[FieldOffset(28)] public int biYPelsPerMeter;

	[FieldOffset(32)] public int biClrUsed;

	[FieldOffset(36)] public int biClrImportant;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is BitmapInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(BitmapInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(BitmapInfo a, BitmapInfo b)
	{
		return
		a.biSize == b.biSize &&

		a.biWidth == b.biWidth &&

		a.biHeight == b.biHeight &&

		a.biPlanes == b.biPlanes &&

		a.biBitCount == b.biBitCount &&

		a.biCompression == b.biCompression &&

		a.biSizeImage == b.biSizeImage &&

		a.biXPelsPerMeter == b.biXPelsPerMeter &&

		a.biYPelsPerMeter == b.biYPelsPerMeter &&

		a.biClrUsed == b.biClrUsed &&

		a.biClrImportant == b.biClrImportant
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(BitmapInfo a, BitmapInfo b)
	{
		return
		!(a.biSize == b.biSize) ||

		!(a.biWidth == b.biWidth) ||

		!(a.biHeight == b.biHeight) ||

		!(a.biPlanes == b.biPlanes) ||

		!(a.biBitCount == b.biBitCount) ||

		!(a.biCompression == b.biCompression) ||

		!(a.biSizeImage == b.biSizeImage) ||

		!(a.biXPelsPerMeter == b.biXPelsPerMeter) ||

		!(a.biYPelsPerMeter == b.biYPelsPerMeter) ||

		!(a.biClrUsed == b.biClrUsed) ||

		!(a.biClrImportant == b.biClrImportant)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	BitmapInfo
	{
		biSize: {{biSize}},

		biWidth: {{biWidth}},

		biHeight: {{biHeight}},

		biPlanes: {{biPlanes}},

		biBitCount: {{biBitCount}},

		biCompression: {{biCompression}},

		biSizeImage: {{biSizeImage}},

		biXPelsPerMeter: {{biXPelsPerMeter}},

		biYPelsPerMeter: {{biYPelsPerMeter}},

		biClrUsed: {{biClrUsed}},

		biClrImportant: {{biClrImportant}}
	}
	""";

	#endregion
#endif
}
#nullable disable

