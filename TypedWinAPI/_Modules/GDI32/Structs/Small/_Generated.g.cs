#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.GDI32;

/// <summary>
/// Blittable (unmanaged) struct with size 32. WinAPI: BITMAP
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
BitDepth BitDepth,
void* Bits
	)
	{
		this.Type = Type;

		this.Width = Width;

		this.Height = Height;

		this.WidthBytes = WidthBytes;

		this.Planes = Planes;

		this.BitDepth = BitDepth;

		this.Bits = Bits;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public int Type;

	[FieldOffset(4)] public int Width;

	[FieldOffset(8)] public int Height;

	[FieldOffset(12)] public int WidthBytes;

	[FieldOffset(16)] public ushort Planes;

	[FieldOffset(18)] public BitDepth BitDepth;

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

		a.BitDepth == b.BitDepth &&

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

		!(a.BitDepth == b.BitDepth) ||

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

		BitDepth: {{BitDepth}},

		Bits: {{(ulong)Bits:X16}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 40. WinAPI: BITMAPINFOHEADER
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct BitmapInfoHeader :
	IEqualityOperators<BitmapInfoHeader, BitmapInfoHeader, bool>, IEquatable<BitmapInfoHeader>
{
	#region Construct

	public BitmapInfoHeader(
uint Size,
int Width,
int Height,
ushort Planes,
BitDepth BitDepth,
BitmapCompression Compression,
uint ImageSize,
int PixelsPerMeterX,
int PixelsPerMeterY,
uint ColorsUsed,
uint ColorsImportant
	)
	{
		this.Size = Size;

		this.Width = Width;

		this.Height = Height;

		this.Planes = Planes;

		this.BitDepth = BitDepth;

		this.Compression = Compression;

		this.ImageSize = ImageSize;

		this.PixelsPerMeterX = PixelsPerMeterX;

		this.PixelsPerMeterY = PixelsPerMeterY;

		this.ColorsUsed = ColorsUsed;

		this.ColorsImportant = ColorsImportant;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public uint Size;

	[FieldOffset(4)] public int Width;

	[FieldOffset(8)] public int Height;

	[FieldOffset(12)] public ushort Planes;

	[FieldOffset(14)] public BitDepth BitDepth;

	[FieldOffset(16)] public BitmapCompression Compression;

	[FieldOffset(20)] public uint ImageSize;

	[FieldOffset(24)] public int PixelsPerMeterX;

	[FieldOffset(28)] public int PixelsPerMeterY;

	[FieldOffset(32)] public uint ColorsUsed;

	[FieldOffset(36)] public uint ColorsImportant;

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
		a.Size == b.Size &&

		a.Width == b.Width &&

		a.Height == b.Height &&

		a.Planes == b.Planes &&

		a.BitDepth == b.BitDepth &&

		a.Compression == b.Compression &&

		a.ImageSize == b.ImageSize &&

		a.PixelsPerMeterX == b.PixelsPerMeterX &&

		a.PixelsPerMeterY == b.PixelsPerMeterY &&

		a.ColorsUsed == b.ColorsUsed &&

		a.ColorsImportant == b.ColorsImportant
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(BitmapInfoHeader a, BitmapInfoHeader b)
	{
		return
		!(a.Size == b.Size) ||

		!(a.Width == b.Width) ||

		!(a.Height == b.Height) ||

		!(a.Planes == b.Planes) ||

		!(a.BitDepth == b.BitDepth) ||

		!(a.Compression == b.Compression) ||

		!(a.ImageSize == b.ImageSize) ||

		!(a.PixelsPerMeterX == b.PixelsPerMeterX) ||

		!(a.PixelsPerMeterY == b.PixelsPerMeterY) ||

		!(a.ColorsUsed == b.ColorsUsed) ||

		!(a.ColorsImportant == b.ColorsImportant)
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
		Size: {{Size}},

		Width: {{Width}},

		Height: {{Height}},

		Planes: {{Planes}},

		BitDepth: {{BitDepth}},

		Compression: {{Compression}},

		ImageSize: {{ImageSize}},

		PixelsPerMeterX: {{PixelsPerMeterX}},

		PixelsPerMeterY: {{PixelsPerMeterY}},

		ColorsUsed: {{ColorsUsed}},

		ColorsImportant: {{ColorsImportant}}
	}
	""";

	#endregion
#endif
}
#nullable disable


