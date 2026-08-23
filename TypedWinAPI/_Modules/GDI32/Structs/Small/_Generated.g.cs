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
int Type,
int Width,
int Height,
int WidthBytes,
ushort Planes,
BitDepth BitsPixel,
void* Bits
	)
	{
		this.Type = Type;

		this.Width = Width;

		this.Height = Height;

		this.WidthBytes = WidthBytes;

		this.Planes = Planes;

		this.BitsPixel = BitsPixel;

		this.Bits = Bits;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public int Type;

	[FieldOffset(4)] public int Width;

	[FieldOffset(8)] public int Height;

	[FieldOffset(12)] public int WidthBytes;

	[FieldOffset(16)] public ushort Planes;

	[FieldOffset(18)] public BitDepth BitsPixel;

	[FieldOffset(24)] public void* Bits;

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
		a.Type == b.Type &&

		a.Width == b.Width &&

		a.Height == b.Height &&

		a.WidthBytes == b.WidthBytes &&

		a.Planes == b.Planes &&

		a.BitsPixel == b.BitsPixel &&

		a.Bits == b.Bits
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Bitmap a, Bitmap b)
	{
		return
		!(a.Type == b.Type) ||

		!(a.Width == b.Width) ||

		!(a.Height == b.Height) ||

		!(a.WidthBytes == b.WidthBytes) ||

		!(a.Planes == b.Planes) ||

		!(a.BitsPixel == b.BitsPixel) ||

		!(a.Bits == b.Bits)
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
		Type: {{Type}},

		Width: {{Width}},

		Height: {{Height}},

		WidthBytes: {{WidthBytes}},

		Planes: {{Planes}},

		BitsPixel: {{BitsPixel}},

		Bits: {{(ulong)Bits:X16}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 40. Abstraction over Win32 BitmapInfoHeader
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct BitmapInfoHeader :
	IEqualityOperators<BitmapInfoHeader, BitmapInfoHeader, bool>, IEquatable<BitmapInfoHeader>
{
	#region Construct

	public BitmapInfoHeader(
int SizeOf,
int Width,
int Height,
short Planes,
BitCount BitCount,
Compression Compression,
int SizeImage,
int XPelsPerMeter,
int YPelsPerMeter,
int UsedColor,
int ImportantColor
	)
	{
		this.SizeOf = SizeOf;

		this.Width = Width;

		this.Height = Height;

		this.Planes = Planes;

		this.BitCount = BitCount;

		this.Compression = Compression;

		this.SizeImage = SizeImage;

		this.XPelsPerMeter = XPelsPerMeter;

		this.YPelsPerMeter = YPelsPerMeter;

		this.UsedColor = UsedColor;

		this.ImportantColor = ImportantColor;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public int SizeOf;

	[FieldOffset(4)] public int Width;

	[FieldOffset(8)] public int Height;

	[FieldOffset(12)] public short Planes;

	[FieldOffset(14)] public BitCount BitCount;

	[FieldOffset(16)] public Compression Compression;

	[FieldOffset(20)] public int SizeImage;

	[FieldOffset(24)] public int XPelsPerMeter;

	[FieldOffset(28)] public int YPelsPerMeter;

	[FieldOffset(32)] public int UsedColor;

	[FieldOffset(36)] public int ImportantColor;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is BitmapInfoHeader other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(BitmapInfoHeader other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(BitmapInfoHeader a, BitmapInfoHeader b)
	{
		return
		a.SizeOf == b.SizeOf &&

		a.Width == b.Width &&

		a.Height == b.Height &&

		a.Planes == b.Planes &&

		a.BitCount == b.BitCount &&

		a.Compression == b.Compression &&

		a.SizeImage == b.SizeImage &&

		a.XPelsPerMeter == b.XPelsPerMeter &&

		a.YPelsPerMeter == b.YPelsPerMeter &&

		a.UsedColor == b.UsedColor &&

		a.ImportantColor == b.ImportantColor
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(BitmapInfoHeader a, BitmapInfoHeader b)
	{
		return
		!(a.SizeOf == b.SizeOf) ||

		!(a.Width == b.Width) ||

		!(a.Height == b.Height) ||

		!(a.Planes == b.Planes) ||

		!(a.BitCount == b.BitCount) ||

		!(a.Compression == b.Compression) ||

		!(a.SizeImage == b.SizeImage) ||

		!(a.XPelsPerMeter == b.XPelsPerMeter) ||

		!(a.YPelsPerMeter == b.YPelsPerMeter) ||

		!(a.UsedColor == b.UsedColor) ||

		!(a.ImportantColor == b.ImportantColor)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	BitmapInfoHeader
	{
		SizeOf: {{SizeOf}},

		Width: {{Width}},

		Height: {{Height}},

		Planes: {{Planes}},

		BitCount: {{BitCount}},

		Compression: {{Compression}},

		SizeImage: {{SizeImage}},

		XPelsPerMeter: {{XPelsPerMeter}},

		YPelsPerMeter: {{YPelsPerMeter}},

		UsedColor: {{UsedColor}},

		ImportantColor: {{ImportantColor}}
	}
	""";

	#endregion
#endif
}
#nullable disable

