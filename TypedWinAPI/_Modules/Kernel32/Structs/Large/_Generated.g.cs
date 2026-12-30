#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Kernel32;

/// <summary>
/// Blittable (unmanaged) struct with size 80. WinAPI: VideoModeInfo
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 80)]
public unsafe partial struct VideoModeInfo
{

	#region Fields

	[FieldOffset(0)] public uint Length;

	[FieldOffset(4)] public VideoDisplayMode ModeIndex;

	[FieldOffset(8)] public uint VisibleScreenWidth;

	[FieldOffset(12)] public uint VisibleScreenHeight;

	[FieldOffset(16)] public uint ScreenStride;

	[FieldOffset(20)] public uint NumberOfColorPlanes;

	[FieldOffset(24)] public uint BitsPerPlane;

	[FieldOffset(28)] public uint Frequency;

	[FieldOffset(32)] public uint XMillimeter;

	[FieldOffset(36)] public uint YMillimeter;

	[FieldOffset(40)] public uint NumberOfRedBits;

	[FieldOffset(44)] public uint NumberOfGreenBits;

	[FieldOffset(48)] public uint NumberOfBlueBits;

	[FieldOffset(52)] public uint RedMask;

	[FieldOffset(56)] public uint GreenMask;

	[FieldOffset(60)] public uint BlueMask;

	[FieldOffset(64)] public VideoModeAttributeFlags AttributeFlags;

	[FieldOffset(68)] public uint VideoMemoryBitmapWidth;

	[FieldOffset(72)] public uint VideoMemoryBitmapHeight;

	[FieldOffset(76)] public uint DriverSpecificAttributeFlags;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is VideoModeInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in VideoModeInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in VideoModeInfo a, scoped in VideoModeInfo b)
	{
		return
		a.Length == b.Length &&

		a.ModeIndex == b.ModeIndex &&

		a.VisibleScreenWidth == b.VisibleScreenWidth &&

		a.VisibleScreenHeight == b.VisibleScreenHeight &&

		a.ScreenStride == b.ScreenStride &&

		a.NumberOfColorPlanes == b.NumberOfColorPlanes &&

		a.BitsPerPlane == b.BitsPerPlane &&

		a.Frequency == b.Frequency &&

		a.XMillimeter == b.XMillimeter &&

		a.YMillimeter == b.YMillimeter &&

		a.NumberOfRedBits == b.NumberOfRedBits &&

		a.NumberOfGreenBits == b.NumberOfGreenBits &&

		a.NumberOfBlueBits == b.NumberOfBlueBits &&

		a.RedMask == b.RedMask &&

		a.GreenMask == b.GreenMask &&

		a.BlueMask == b.BlueMask &&

		a.AttributeFlags == b.AttributeFlags &&

		a.VideoMemoryBitmapWidth == b.VideoMemoryBitmapWidth &&

		a.VideoMemoryBitmapHeight == b.VideoMemoryBitmapHeight &&

		a.DriverSpecificAttributeFlags == b.DriverSpecificAttributeFlags
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in VideoModeInfo a, scoped in VideoModeInfo b)
	{
		return
		!(a.Length == b.Length) ||

		!(a.ModeIndex == b.ModeIndex) ||

		!(a.VisibleScreenWidth == b.VisibleScreenWidth) ||

		!(a.VisibleScreenHeight == b.VisibleScreenHeight) ||

		!(a.ScreenStride == b.ScreenStride) ||

		!(a.NumberOfColorPlanes == b.NumberOfColorPlanes) ||

		!(a.BitsPerPlane == b.BitsPerPlane) ||

		!(a.Frequency == b.Frequency) ||

		!(a.XMillimeter == b.XMillimeter) ||

		!(a.YMillimeter == b.YMillimeter) ||

		!(a.NumberOfRedBits == b.NumberOfRedBits) ||

		!(a.NumberOfGreenBits == b.NumberOfGreenBits) ||

		!(a.NumberOfBlueBits == b.NumberOfBlueBits) ||

		!(a.RedMask == b.RedMask) ||

		!(a.GreenMask == b.GreenMask) ||

		!(a.BlueMask == b.BlueMask) ||

		!(a.AttributeFlags == b.AttributeFlags) ||

		!(a.VideoMemoryBitmapWidth == b.VideoMemoryBitmapWidth) ||

		!(a.VideoMemoryBitmapHeight == b.VideoMemoryBitmapHeight) ||

		!(a.DriverSpecificAttributeFlags == b.DriverSpecificAttributeFlags)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	VideoModeInfo
	{
		Length: {{Length}},

		ModeIndex: {{ModeIndex}},

		VisibleScreenWidth: {{VisibleScreenWidth}},

		VisibleScreenHeight: {{VisibleScreenHeight}},

		ScreenStride: {{ScreenStride}},

		NumberOfColorPlanes: {{NumberOfColorPlanes}},

		BitsPerPlane: {{BitsPerPlane}},

		Frequency: {{Frequency}},

		XMillimeter: {{XMillimeter}},

		YMillimeter: {{YMillimeter}},

		NumberOfRedBits: {{NumberOfRedBits}},

		NumberOfGreenBits: {{NumberOfGreenBits}},

		NumberOfBlueBits: {{NumberOfBlueBits}},

		RedMask: {{RedMask}},

		GreenMask: {{GreenMask}},

		BlueMask: {{BlueMask}},

		AttributeFlags: {{AttributeFlags}},

		VideoMemoryBitmapWidth: {{VideoMemoryBitmapWidth}},

		VideoMemoryBitmapHeight: {{VideoMemoryBitmapHeight}},

		DriverSpecificAttributeFlags: {{DriverSpecificAttributeFlags}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 40. WinAPI: DriveLayoutInfoGpt
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct DriveLayoutInfoGpt
{
	#region Construct

	public DriveLayoutInfoGpt(
Guid DiskId,
long StartingUsableOffset,
long UsableLength,
uint MaxPartitionCount
	)
	{
		this.DiskId = DiskId;

		this.StartingUsableOffset = StartingUsableOffset;

		this.UsableLength = UsableLength;

		this.MaxPartitionCount = MaxPartitionCount;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public Guid DiskId;

	[FieldOffset(16)] public long StartingUsableOffset;

	[FieldOffset(24)] public long UsableLength;

	[FieldOffset(32)] public uint MaxPartitionCount;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is DriveLayoutInfoGpt other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in DriveLayoutInfoGpt other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in DriveLayoutInfoGpt a, scoped in DriveLayoutInfoGpt b)
	{
		return
		a.DiskId == b.DiskId &&

		a.StartingUsableOffset == b.StartingUsableOffset &&

		a.UsableLength == b.UsableLength &&

		a.MaxPartitionCount == b.MaxPartitionCount
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in DriveLayoutInfoGpt a, scoped in DriveLayoutInfoGpt b)
	{
		return
		!(a.DiskId == b.DiskId) ||

		!(a.StartingUsableOffset == b.StartingUsableOffset) ||

		!(a.UsableLength == b.UsableLength) ||

		!(a.MaxPartitionCount == b.MaxPartitionCount)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	DriveLayoutInfoGpt
	{
		DiskId: {{DiskId}},

		StartingUsableOffset: {{StartingUsableOffset}},

		UsableLength: {{UsableLength}},

		MaxPartitionCount: {{MaxPartitionCount}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 8. WinAPI: DriveLayoutInfoMbr
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe partial struct DriveLayoutInfoMbr
{
	#region Construct

	public DriveLayoutInfoMbr(
uint Signature,
uint CheckSum
	)
	{
		this.Signature = Signature;

		this.CheckSum = CheckSum;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public uint Signature;

	[FieldOffset(4)] public uint CheckSum;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is DriveLayoutInfoMbr other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in DriveLayoutInfoMbr other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in DriveLayoutInfoMbr a, scoped in DriveLayoutInfoMbr b)
	{
		return
		a.Signature == b.Signature &&

		a.CheckSum == b.CheckSum
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in DriveLayoutInfoMbr a, scoped in DriveLayoutInfoMbr b)
	{
		return
		!(a.Signature == b.Signature) ||

		!(a.CheckSum == b.CheckSum)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	DriveLayoutInfoMbr
	{
		Signature: {{Signature}},

		CheckSum: {{CheckSum}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 192. WinAPI: DriveLayoutInfoEx
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 192)]
public unsafe partial struct DriveLayoutInfoEx
{

	#region Fields

	[FieldOffset(0)] public PartitionStyle PartitionStyle;

	[FieldOffset(4)] public uint PartitionCount;

	[FieldOffset(8)] public DriveLayoutInfoMbr Mbr;

	[FieldOffset(8)] public DriveLayoutInfoGpt Gpt;

	[FieldOffset(48)] public PartitionInfoEx PartitionEntry;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is DriveLayoutInfoEx other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in DriveLayoutInfoEx other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in DriveLayoutInfoEx a, scoped in DriveLayoutInfoEx b)
	{
		return
		a.PartitionStyle == b.PartitionStyle &&

		a.PartitionCount == b.PartitionCount &&

		a.Gpt == b.Gpt &&

		a.PartitionEntry == b.PartitionEntry
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in DriveLayoutInfoEx a, scoped in DriveLayoutInfoEx b)
	{
		return
		!(a.PartitionStyle == b.PartitionStyle) ||

		!(a.PartitionCount == b.PartitionCount) ||

		!(a.Gpt == b.Gpt) ||

		!(a.PartitionEntry == b.PartitionEntry)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	DriveLayoutInfoEx
	{
		PartitionStyle: {{PartitionStyle}},

		PartitionCount: {{PartitionCount}},

		Mbr: {{Mbr}},

		Gpt: {{Gpt}},

		PartitionEntry: {{PartitionEntry}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 112. WinAPI: PartitionInfoGpt
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 112)]
public unsafe partial struct PartitionInfoGpt
{

	#region Fields

	[FieldOffset(0)] public Guid PartitionType;

	[FieldOffset(16)] public Guid PartitionId;

	[FieldOffset(32)] public PartitionAttributes Attributes;

	[FieldOffset(40)] public fixed char Name[72];

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PartitionInfoGpt other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PartitionInfoGpt other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PartitionInfoGpt a, scoped in PartitionInfoGpt b)
	{
		return
		a.PartitionType == b.PartitionType &&

		a.PartitionId == b.PartitionId &&

		a.Attributes == b.Attributes &&

		MemoryMarshal.CreateReadOnlySpan< char>(in a.Name[0], 72).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.Name[0], 72))
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in PartitionInfoGpt a, scoped in PartitionInfoGpt b)
	{
		return
		!(a.PartitionType == b.PartitionType) ||

		!(a.PartitionId == b.PartitionId) ||

		!(a.Attributes == b.Attributes) ||

		!(MemoryMarshal.CreateReadOnlySpan< char>(in a.Name[0], 72).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.Name[0], 72)))
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	PartitionInfoGpt
	{
		PartitionType: {{PartitionType}},

		PartitionId: {{PartitionId}},

		Attributes: {{Attributes}},

		Name: {{"fixed char[72]"}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 24. WinAPI: PartitionInfoMbr
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct PartitionInfoMbr
{
	#region Construct

	public PartitionInfoMbr(
PartitionType PartitionType,
Bool8 BootIndicator,
Bool8 RecognizedPartition,
uint HiddenSectors,
Guid PartitionId
	)
	{
		this.PartitionType = PartitionType;

		this.BootIndicator = BootIndicator;

		this.RecognizedPartition = RecognizedPartition;

		this.HiddenSectors = HiddenSectors;

		this.PartitionId = PartitionId;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public PartitionType PartitionType;

	[FieldOffset(1)] public Bool8 BootIndicator;

	[FieldOffset(2)] public Bool8 RecognizedPartition;

	[FieldOffset(4)] public uint HiddenSectors;

	[FieldOffset(8)] public Guid PartitionId;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PartitionInfoMbr other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PartitionInfoMbr other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PartitionInfoMbr a, scoped in PartitionInfoMbr b)
	{
		return
		a.PartitionType == b.PartitionType &&

		a.BootIndicator == b.BootIndicator &&

		a.RecognizedPartition == b.RecognizedPartition &&

		a.HiddenSectors == b.HiddenSectors &&

		a.PartitionId == b.PartitionId
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in PartitionInfoMbr a, scoped in PartitionInfoMbr b)
	{
		return
		!(a.PartitionType == b.PartitionType) ||

		!(a.BootIndicator == b.BootIndicator) ||

		!(a.RecognizedPartition == b.RecognizedPartition) ||

		!(a.HiddenSectors == b.HiddenSectors) ||

		!(a.PartitionId == b.PartitionId)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	PartitionInfoMbr
	{
		PartitionType: {{PartitionType}},

		BootIndicator: {{BootIndicator}},

		RecognizedPartition: {{RecognizedPartition}},

		HiddenSectors: {{HiddenSectors}},

		PartitionId: {{PartitionId}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 144. WinAPI: PartitionInfoEx
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 144)]
public unsafe partial struct PartitionInfoEx
{

	#region Fields

	[FieldOffset(0)] public PartitionStyle PartitionStyle;

	[FieldOffset(8)] public long StartingOffset;

	[FieldOffset(16)] public long PartitionLength;

	[FieldOffset(24)] public uint PartitionNumber;

	[FieldOffset(28)] public Bool8 RewritePartition;

	[FieldOffset(29)] public Bool8 IsServicePartition;

	[FieldOffset(32)] public PartitionInfoMbr Mbr;

	[FieldOffset(32)] public PartitionInfoGpt Gpt;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PartitionInfoEx other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PartitionInfoEx other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PartitionInfoEx a, scoped in PartitionInfoEx b)
	{
		return
		a.PartitionStyle == b.PartitionStyle &&

		a.StartingOffset == b.StartingOffset &&

		a.PartitionLength == b.PartitionLength &&

		a.PartitionNumber == b.PartitionNumber &&

		a.RewritePartition == b.RewritePartition &&

		a.IsServicePartition == b.IsServicePartition &&

		a.Gpt == b.Gpt
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in PartitionInfoEx a, scoped in PartitionInfoEx b)
	{
		return
		!(a.PartitionStyle == b.PartitionStyle) ||

		!(a.StartingOffset == b.StartingOffset) ||

		!(a.PartitionLength == b.PartitionLength) ||

		!(a.PartitionNumber == b.PartitionNumber) ||

		!(a.RewritePartition == b.RewritePartition) ||

		!(a.IsServicePartition == b.IsServicePartition) ||

		!(a.Gpt == b.Gpt)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	PartitionInfoEx
	{
		PartitionStyle: {{PartitionStyle}},

		StartingOffset: {{StartingOffset}},

		PartitionLength: {{PartitionLength}},

		PartitionNumber: {{PartitionNumber}},

		RewritePartition: {{RewritePartition}},

		IsServicePartition: {{IsServicePartition}},

		Mbr: {{Mbr}},

		Gpt: {{Gpt}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 592. Contains file information returned by FindFirstFileW / FindNextFileW. WinAPI: FindData
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 592)]
public unsafe partial struct FindData
{

	#region Fields

	[FieldOffset(0)] public FileAttributes FileAttributes;

	[FieldOffset(4)] public FileTime CreationTime;

	[FieldOffset(12)] public FileTime LastAccessTime;

	[FieldOffset(20)] public FileTime LastWriteTime;

	[FieldOffset(28)] public uint FileSizeHigh;

	[FieldOffset(32)] public uint FileSizeLow;

	[FieldOffset(36)] public uint Reserved0;

	[FieldOffset(40)] public uint Reserved1;

	[FieldOffset(44)] public fixed char FileName[520];

	[FieldOffset(564)] public fixed char AlternateFileName[28];

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is FindData other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in FindData other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in FindData a, scoped in FindData b)
	{
		return
		a.FileAttributes == b.FileAttributes &&

		a.CreationTime == b.CreationTime &&

		a.LastAccessTime == b.LastAccessTime &&

		a.LastWriteTime == b.LastWriteTime &&

		a.FileSizeHigh == b.FileSizeHigh &&

		a.FileSizeLow == b.FileSizeLow &&

		a.Reserved0 == b.Reserved0 &&

		a.Reserved1 == b.Reserved1 &&

		MemoryMarshal.CreateReadOnlySpan< char>(in a.FileName[0], 520).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.FileName[0], 520)) &&

		MemoryMarshal.CreateReadOnlySpan< char>(in a.AlternateFileName[0], 28).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.AlternateFileName[0], 28))
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in FindData a, scoped in FindData b)
	{
		return
		!(a.FileAttributes == b.FileAttributes) ||

		!(a.CreationTime == b.CreationTime) ||

		!(a.LastAccessTime == b.LastAccessTime) ||

		!(a.LastWriteTime == b.LastWriteTime) ||

		!(a.FileSizeHigh == b.FileSizeHigh) ||

		!(a.FileSizeLow == b.FileSizeLow) ||

		!(a.Reserved0 == b.Reserved0) ||

		!(a.Reserved1 == b.Reserved1) ||

		!(MemoryMarshal.CreateReadOnlySpan< char>(in a.FileName[0], 520).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.FileName[0], 520))) ||

		!(MemoryMarshal.CreateReadOnlySpan< char>(in a.AlternateFileName[0], 28).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.AlternateFileName[0], 28)))
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	FindData
	{
		FileAttributes: {{FileAttributes}},

		CreationTime: {{CreationTime}},

		LastAccessTime: {{LastAccessTime}},

		LastWriteTime: {{LastWriteTime}},

		FileSizeHigh: {{FileSizeHigh}},

		FileSizeLow: {{FileSizeLow}},

		Reserved0: {{Reserved0}},

		Reserved1: {{Reserved1}},

		FileName: {{"fixed char[520]"}},

		AlternateFileName: {{"fixed char[28]"}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 104. Specifies window station, desktop, standard handles, and appearance for CreateProcessW. WinAPI: StartupInfo
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 104)]
public unsafe partial struct StartupInfo
{
	#region Construct

	public StartupInfo(
uint Size,
char* Reserved,
char* Desktop,
char* Title,
uint X,
uint Y,
uint XSize,
uint YSize,
uint XCountChars,
uint YCountChars,
uint FillAttribute,
StartupInfoFlags Flags,
ushort ShowWindow,
ushort Reserved2Size,
byte* Reserved2,
FileHandle StdInput,
FileHandle StdOutput,
FileHandle StdError
	)
	{
		this.Size = Size;

		this.Reserved = Reserved;

		this.Desktop = Desktop;

		this.Title = Title;

		this.X = X;

		this.Y = Y;

		this.XSize = XSize;

		this.YSize = YSize;

		this.XCountChars = XCountChars;

		this.YCountChars = YCountChars;

		this.FillAttribute = FillAttribute;

		this.Flags = Flags;

		this.ShowWindow = ShowWindow;

		this.Reserved2Size = Reserved2Size;

		this.Reserved2 = Reserved2;

		this.StdInput = StdInput;

		this.StdOutput = StdOutput;

		this.StdError = StdError;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public uint Size;

	[FieldOffset(8)] public char* Reserved;

	[FieldOffset(16)] public char* Desktop;

	[FieldOffset(24)] public char* Title;

	[FieldOffset(32)] public uint X;

	[FieldOffset(36)] public uint Y;

	[FieldOffset(40)] public uint XSize;

	[FieldOffset(44)] public uint YSize;

	[FieldOffset(48)] public uint XCountChars;

	[FieldOffset(52)] public uint YCountChars;

	[FieldOffset(56)] public uint FillAttribute;

	[FieldOffset(60)] public StartupInfoFlags Flags;

	[FieldOffset(64)] public ushort ShowWindow;

	[FieldOffset(66)] public ushort Reserved2Size;

	[FieldOffset(72)] public byte* Reserved2;

	[FieldOffset(80)] public FileHandle StdInput;

	[FieldOffset(88)] public FileHandle StdOutput;

	[FieldOffset(96)] public FileHandle StdError;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is StartupInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in StartupInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in StartupInfo a, scoped in StartupInfo b)
	{
		return
		a.Size == b.Size &&

		a.Reserved == b.Reserved &&

		a.Desktop == b.Desktop &&

		a.Title == b.Title &&

		a.X == b.X &&

		a.Y == b.Y &&

		a.XSize == b.XSize &&

		a.YSize == b.YSize &&

		a.XCountChars == b.XCountChars &&

		a.YCountChars == b.YCountChars &&

		a.FillAttribute == b.FillAttribute &&

		a.Flags == b.Flags &&

		a.ShowWindow == b.ShowWindow &&

		a.Reserved2Size == b.Reserved2Size &&

		a.Reserved2 == b.Reserved2 &&

		a.StdInput == b.StdInput &&

		a.StdOutput == b.StdOutput &&

		a.StdError == b.StdError
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in StartupInfo a, scoped in StartupInfo b)
	{
		return
		!(a.Size == b.Size) ||

		!(a.Reserved == b.Reserved) ||

		!(a.Desktop == b.Desktop) ||

		!(a.Title == b.Title) ||

		!(a.X == b.X) ||

		!(a.Y == b.Y) ||

		!(a.XSize == b.XSize) ||

		!(a.YSize == b.YSize) ||

		!(a.XCountChars == b.XCountChars) ||

		!(a.YCountChars == b.YCountChars) ||

		!(a.FillAttribute == b.FillAttribute) ||

		!(a.Flags == b.Flags) ||

		!(a.ShowWindow == b.ShowWindow) ||

		!(a.Reserved2Size == b.Reserved2Size) ||

		!(a.Reserved2 == b.Reserved2) ||

		!(a.StdInput == b.StdInput) ||

		!(a.StdOutput == b.StdOutput) ||

		!(a.StdError == b.StdError)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	StartupInfo
	{
		Size: {{Size}},

		Reserved: {{(ulong)Reserved:X16}},

		Desktop: {{(ulong)Desktop:X16}},

		Title: {{(ulong)Title:X16}},

		X: {{X}},

		Y: {{Y}},

		XSize: {{XSize}},

		YSize: {{YSize}},

		XCountChars: {{XCountChars}},

		YCountChars: {{YCountChars}},

		FillAttribute: {{FillAttribute}},

		Flags: {{Flags}},

		ShowWindow: {{ShowWindow}},

		Reserved2Size: {{Reserved2Size}},

		Reserved2: {{(ulong)Reserved2:X16}},

		StdInput: {{StdInput}},

		StdOutput: {{StdOutput}},

		StdError: {{StdError}}
	}
	""";

	#endregion
#endif
}
#nullable disable


