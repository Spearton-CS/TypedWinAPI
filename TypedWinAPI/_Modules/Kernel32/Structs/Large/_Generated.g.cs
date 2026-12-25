#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Kernel32;

/// <summary>
/// Blittable (unmanaged) large struct with size 80. Abstraction over Win32 VIDEO_MODE_INFORMATION
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 80)]
public unsafe partial struct VIDEO_MODE_INFORMATION
{

	#region Fields

	[FieldOffset(0)] public uint Length;

	[FieldOffset(4)] public VideoDisplayMode ModeIndex;

	[FieldOffset(8)] public uint VisScreenWidth;

	[FieldOffset(12)] public uint VisScreenHeight;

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
	public readonly override bool Equals(object? obj) => obj is VIDEO_MODE_INFORMATION other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in VIDEO_MODE_INFORMATION other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in VIDEO_MODE_INFORMATION a, scoped in VIDEO_MODE_INFORMATION b)
	{
		return
		a.Length == b.Length &&

		a.ModeIndex == b.ModeIndex &&

		a.VisScreenWidth == b.VisScreenWidth &&

		a.VisScreenHeight == b.VisScreenHeight &&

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
	public static bool operator !=(scoped in VIDEO_MODE_INFORMATION a, scoped in VIDEO_MODE_INFORMATION b)
	{
		return
		!(a.Length == b.Length) ||

		!(a.ModeIndex == b.ModeIndex) ||

		!(a.VisScreenWidth == b.VisScreenWidth) ||

		!(a.VisScreenHeight == b.VisScreenHeight) ||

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
	VIDEO_MODE_INFORMATION
	{
		Length: {{Length}},

		ModeIndex: {{ModeIndex}},

		VisScreenWidth: {{VisScreenWidth}},

		VisScreenHeight: {{VisScreenHeight}},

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
/// Blittable (unmanaged) large struct with size 40. Abstraction over Win32 DRIVE_LAYOUT_INFORMATION_GPT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct DRIVE_LAYOUT_INFORMATION_GPT
{
	#region Construct

	public DRIVE_LAYOUT_INFORMATION_GPT(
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
	public readonly override bool Equals(object? obj) => obj is DRIVE_LAYOUT_INFORMATION_GPT other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in DRIVE_LAYOUT_INFORMATION_GPT other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in DRIVE_LAYOUT_INFORMATION_GPT a, scoped in DRIVE_LAYOUT_INFORMATION_GPT b)
	{
		return
		a.DiskId == b.DiskId &&

		a.StartingUsableOffset == b.StartingUsableOffset &&

		a.UsableLength == b.UsableLength &&

		a.MaxPartitionCount == b.MaxPartitionCount
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in DRIVE_LAYOUT_INFORMATION_GPT a, scoped in DRIVE_LAYOUT_INFORMATION_GPT b)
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
	DRIVE_LAYOUT_INFORMATION_GPT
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
/// Blittable (unmanaged) large struct with size 40. Abstraction over Win32 DRIVE_LAYOUT_INFORMATION_MBR
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct DRIVE_LAYOUT_INFORMATION_MBR
{
	#region Construct

	public DRIVE_LAYOUT_INFORMATION_MBR(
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
	public readonly override bool Equals(object? obj) => obj is DRIVE_LAYOUT_INFORMATION_MBR other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in DRIVE_LAYOUT_INFORMATION_MBR other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in DRIVE_LAYOUT_INFORMATION_MBR a, scoped in DRIVE_LAYOUT_INFORMATION_MBR b)
	{
		return
		a.Signature == b.Signature &&

		a.CheckSum == b.CheckSum
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in DRIVE_LAYOUT_INFORMATION_MBR a, scoped in DRIVE_LAYOUT_INFORMATION_MBR b)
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
	DRIVE_LAYOUT_INFORMATION_MBR
	{
		Signature: {{Signature}},

		CheckSum: {{CheckSum}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) large struct with size 192. Abstraction over Win32 DRIVE_LAYOUT_INFORMATION_EX
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 192)]
public unsafe partial struct DRIVE_LAYOUT_INFORMATION_EX
{

	#region Fields

	[FieldOffset(0)] public PartitionStyle PartitionStyle;

	[FieldOffset(4)] public uint PartitionCount;

	[FieldOffset(8)] public DRIVE_LAYOUT_INFORMATION_MBR Mbr;

	[FieldOffset(8)] public DRIVE_LAYOUT_INFORMATION_GPT Gpt;

	[FieldOffset(48)] public PARTITION_INFORMATION_EX PartitionEntry;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is DRIVE_LAYOUT_INFORMATION_EX other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in DRIVE_LAYOUT_INFORMATION_EX other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in DRIVE_LAYOUT_INFORMATION_EX a, scoped in DRIVE_LAYOUT_INFORMATION_EX b)
	{
		return
		a.PartitionStyle == b.PartitionStyle &&

		a.PartitionCount == b.PartitionCount &&

		a.Mbr == b.Mbr &&

		a.PartitionEntry == b.PartitionEntry
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in DRIVE_LAYOUT_INFORMATION_EX a, scoped in DRIVE_LAYOUT_INFORMATION_EX b)
	{
		return
		!(a.PartitionStyle == b.PartitionStyle) ||

		!(a.PartitionCount == b.PartitionCount) ||

		!(a.Mbr == b.Mbr) ||

		!(a.PartitionEntry == b.PartitionEntry)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	DRIVE_LAYOUT_INFORMATION_EX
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
/// Blittable (unmanaged) large struct with size 112. Abstraction over Win32 PARTITION_INFORMATION_GPT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 112)]
public unsafe partial struct PARTITION_INFORMATION_GPT
{

	#region Fields

	[FieldOffset(0)] public Guid PartitionType;

	[FieldOffset(16)] public Guid PartitionId;

	[FieldOffset(32)] public PartitionAttributes Attributes;

	[FieldOffset(40)] public fixed char Name[36];

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PARTITION_INFORMATION_GPT other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PARTITION_INFORMATION_GPT other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PARTITION_INFORMATION_GPT a, scoped in PARTITION_INFORMATION_GPT b)
	{
		return
		a.PartitionType == b.PartitionType &&

		a.PartitionId == b.PartitionId &&

		a.Attributes == b.Attributes &&

		MemoryMarshal.CreateReadOnlySpan< char>(in a.Name[0], 36).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.Name[0], 36))
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in PARTITION_INFORMATION_GPT a, scoped in PARTITION_INFORMATION_GPT b)
	{
		return
		!(a.PartitionType == b.PartitionType) ||

		!(a.PartitionId == b.PartitionId) ||

		!(a.Attributes == b.Attributes) ||

		!(MemoryMarshal.CreateReadOnlySpan< char>(in a.Name[0], 36).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.Name[0], 36)))
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	PARTITION_INFORMATION_GPT
	{
		PartitionType: {{PartitionType}},

		PartitionId: {{PartitionId}},

		Attributes: {{Attributes}},

		Name: {{"fixed char[36]"}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) large struct with size 112. Abstraction over Win32 PARTITION_INFORMATION_MBR
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 112)]
public unsafe partial struct PARTITION_INFORMATION_MBR
{
	#region Construct

	public PARTITION_INFORMATION_MBR(
PartitionType PartitionType,
BOOLEAN BootIndicator,
BOOLEAN RecognizedPartition,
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

	[FieldOffset(1)] public BOOLEAN BootIndicator;

	[FieldOffset(2)] public BOOLEAN RecognizedPartition;

	[FieldOffset(4)] public uint HiddenSectors;

	[FieldOffset(8)] public Guid PartitionId;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PARTITION_INFORMATION_MBR other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PARTITION_INFORMATION_MBR other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PARTITION_INFORMATION_MBR a, scoped in PARTITION_INFORMATION_MBR b)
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
	public static bool operator !=(scoped in PARTITION_INFORMATION_MBR a, scoped in PARTITION_INFORMATION_MBR b)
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
	PARTITION_INFORMATION_MBR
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
/// Blittable (unmanaged) large struct with size 144. Abstraction over Win32 PARTITION_INFORMATION_EX
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 144)]
public unsafe partial struct PARTITION_INFORMATION_EX
{

	#region Fields

	[FieldOffset(0)] public PartitionStyle PartitionStyle;

	[FieldOffset(8)] public long StartingOffset;

	[FieldOffset(16)] public long PartitionLength;

	[FieldOffset(24)] public uint PartitionNumber;

	[FieldOffset(28)] public BOOLEAN RewritePartition;

	[FieldOffset(32)] public PARTITION_INFORMATION_MBR Mbr;

	[FieldOffset(32)] public PARTITION_INFORMATION_GPT Gpt;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PARTITION_INFORMATION_EX other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PARTITION_INFORMATION_EX other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PARTITION_INFORMATION_EX a, scoped in PARTITION_INFORMATION_EX b)
	{
		return
		a.PartitionStyle == b.PartitionStyle &&

		a.StartingOffset == b.StartingOffset &&

		a.PartitionLength == b.PartitionLength &&

		a.PartitionNumber == b.PartitionNumber &&

		a.RewritePartition == b.RewritePartition &&

		a.Mbr == b.Mbr
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in PARTITION_INFORMATION_EX a, scoped in PARTITION_INFORMATION_EX b)
	{
		return
		!(a.PartitionStyle == b.PartitionStyle) ||

		!(a.StartingOffset == b.StartingOffset) ||

		!(a.PartitionLength == b.PartitionLength) ||

		!(a.PartitionNumber == b.PartitionNumber) ||

		!(a.RewritePartition == b.RewritePartition) ||

		!(a.Mbr == b.Mbr)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	PARTITION_INFORMATION_EX
	{
		PartitionStyle: {{PartitionStyle}},

		StartingOffset: {{StartingOffset}},

		PartitionLength: {{PartitionLength}},

		PartitionNumber: {{PartitionNumber}},

		RewritePartition: {{RewritePartition}},

		Mbr: {{Mbr}},

		Gpt: {{Gpt}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Contains information about the file that is found by the FindFirstFile or FindNextFile function.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 592)]
public unsafe partial struct WIN32_FIND_DATAW
{

	#region Fields

	[FieldOffset(0)] public FileAttributes dwFileAttributes;

	[FieldOffset(4)] public FILETIME ftCreationTime;

	[FieldOffset(12)] public FILETIME ftLastAccessTime;

	[FieldOffset(20)] public FILETIME ftLastWriteTime;

	[FieldOffset(28)] public uint nFileSizeHigh;

	[FieldOffset(32)] public uint nFileSizeLow;

	[FieldOffset(36)] public uint dwReserved0;

	[FieldOffset(40)] public uint dwReserved1;

	[FieldOffset(44)] public fixed char cFileName[520];

	[FieldOffset(564)] public fixed char cAlternateFileName[28];

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is WIN32_FIND_DATAW other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in WIN32_FIND_DATAW other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in WIN32_FIND_DATAW a, scoped in WIN32_FIND_DATAW b)
	{
		return
		a.dwFileAttributes == b.dwFileAttributes &&

		a.ftCreationTime == b.ftCreationTime &&

		a.ftLastAccessTime == b.ftLastAccessTime &&

		a.ftLastWriteTime == b.ftLastWriteTime &&

		a.nFileSizeHigh == b.nFileSizeHigh &&

		a.nFileSizeLow == b.nFileSizeLow &&

		a.dwReserved0 == b.dwReserved0 &&

		a.dwReserved1 == b.dwReserved1 &&

		MemoryMarshal.CreateReadOnlySpan< char>(in a.cFileName[0], 520).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.cFileName[0], 520)) &&

		MemoryMarshal.CreateReadOnlySpan< char>(in a.cAlternateFileName[0], 28).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.cAlternateFileName[0], 28))
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in WIN32_FIND_DATAW a, scoped in WIN32_FIND_DATAW b)
	{
		return
		!(a.dwFileAttributes == b.dwFileAttributes) ||

		!(a.ftCreationTime == b.ftCreationTime) ||

		!(a.ftLastAccessTime == b.ftLastAccessTime) ||

		!(a.ftLastWriteTime == b.ftLastWriteTime) ||

		!(a.nFileSizeHigh == b.nFileSizeHigh) ||

		!(a.nFileSizeLow == b.nFileSizeLow) ||

		!(a.dwReserved0 == b.dwReserved0) ||

		!(a.dwReserved1 == b.dwReserved1) ||

		!(MemoryMarshal.CreateReadOnlySpan< char>(in a.cFileName[0], 520).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.cFileName[0], 520))) ||

		!(MemoryMarshal.CreateReadOnlySpan< char>(in a.cAlternateFileName[0], 28).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.cAlternateFileName[0], 28)))
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	WIN32_FIND_DATAW
	{
		dwFileAttributes: {{dwFileAttributes}},

		ftCreationTime: {{ftCreationTime}},

		ftLastAccessTime: {{ftLastAccessTime}},

		ftLastWriteTime: {{ftLastWriteTime}},

		nFileSizeHigh: {{nFileSizeHigh}},

		nFileSizeLow: {{nFileSizeLow}},

		dwReserved0: {{dwReserved0}},

		dwReserved1: {{dwReserved1}},

		cFileName: {{"fixed char[520]"}},

		cAlternateFileName: {{"fixed char[28]"}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Specifies the window station, desktop, standard handles, and appearance of the main window for a process at creation time.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 104)]
public unsafe partial struct STARTUPINFOW
{
	#region Construct

	public STARTUPINFOW(
uint cb,
char* lpReserved,
char* lpDesktop,
char* lpTitle,
uint dwX,
uint dwY,
uint dwXSize,
uint dwYSize,
uint dwXCountChars,
uint dwYCountChars,
uint dwFillAttribute,
StartupInfoFlags dwFlags,
ushort wShowWindow,
ushort cbReserved2,
byte* lpReserved2,
FileHandle hStdInput,
FileHandle hStdOutput,
FileHandle hStdError
	)
	{
		this.cb = cb;

		this.lpReserved = lpReserved;

		this.lpDesktop = lpDesktop;

		this.lpTitle = lpTitle;

		this.dwX = dwX;

		this.dwY = dwY;

		this.dwXSize = dwXSize;

		this.dwYSize = dwYSize;

		this.dwXCountChars = dwXCountChars;

		this.dwYCountChars = dwYCountChars;

		this.dwFillAttribute = dwFillAttribute;

		this.dwFlags = dwFlags;

		this.wShowWindow = wShowWindow;

		this.cbReserved2 = cbReserved2;

		this.lpReserved2 = lpReserved2;

		this.hStdInput = hStdInput;

		this.hStdOutput = hStdOutput;

		this.hStdError = hStdError;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public uint cb;

	[FieldOffset(8)] public char* lpReserved;

	[FieldOffset(16)] public char* lpDesktop;

	[FieldOffset(24)] public char* lpTitle;

	[FieldOffset(32)] public uint dwX;

	[FieldOffset(36)] public uint dwY;

	[FieldOffset(40)] public uint dwXSize;

	[FieldOffset(44)] public uint dwYSize;

	[FieldOffset(48)] public uint dwXCountChars;

	[FieldOffset(52)] public uint dwYCountChars;

	[FieldOffset(56)] public uint dwFillAttribute;

	[FieldOffset(60)] public StartupInfoFlags dwFlags;

	[FieldOffset(64)] public ushort wShowWindow;

	[FieldOffset(66)] public ushort cbReserved2;

	[FieldOffset(72)] public byte* lpReserved2;

	[FieldOffset(80)] public FileHandle hStdInput;

	[FieldOffset(88)] public FileHandle hStdOutput;

	[FieldOffset(96)] public FileHandle hStdError;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is STARTUPINFOW other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in STARTUPINFOW other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in STARTUPINFOW a, scoped in STARTUPINFOW b)
	{
		return
		a.cb == b.cb &&

		a.lpReserved == b.lpReserved &&

		a.lpDesktop == b.lpDesktop &&

		a.lpTitle == b.lpTitle &&

		a.dwX == b.dwX &&

		a.dwY == b.dwY &&

		a.dwXSize == b.dwXSize &&

		a.dwYSize == b.dwYSize &&

		a.dwXCountChars == b.dwXCountChars &&

		a.dwYCountChars == b.dwYCountChars &&

		a.dwFillAttribute == b.dwFillAttribute &&

		a.dwFlags == b.dwFlags &&

		a.wShowWindow == b.wShowWindow &&

		a.cbReserved2 == b.cbReserved2 &&

		a.lpReserved2 == b.lpReserved2 &&

		a.hStdInput == b.hStdInput &&

		a.hStdOutput == b.hStdOutput &&

		a.hStdError == b.hStdError
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in STARTUPINFOW a, scoped in STARTUPINFOW b)
	{
		return
		!(a.cb == b.cb) ||

		!(a.lpReserved == b.lpReserved) ||

		!(a.lpDesktop == b.lpDesktop) ||

		!(a.lpTitle == b.lpTitle) ||

		!(a.dwX == b.dwX) ||

		!(a.dwY == b.dwY) ||

		!(a.dwXSize == b.dwXSize) ||

		!(a.dwYSize == b.dwYSize) ||

		!(a.dwXCountChars == b.dwXCountChars) ||

		!(a.dwYCountChars == b.dwYCountChars) ||

		!(a.dwFillAttribute == b.dwFillAttribute) ||

		!(a.dwFlags == b.dwFlags) ||

		!(a.wShowWindow == b.wShowWindow) ||

		!(a.cbReserved2 == b.cbReserved2) ||

		!(a.lpReserved2 == b.lpReserved2) ||

		!(a.hStdInput == b.hStdInput) ||

		!(a.hStdOutput == b.hStdOutput) ||

		!(a.hStdError == b.hStdError)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	STARTUPINFOW
	{
		cb: {{cb}},

		lpReserved: {{(ulong)lpReserved:X16}},

		lpDesktop: {{(ulong)lpDesktop:X16}},

		lpTitle: {{(ulong)lpTitle:X16}},

		dwX: {{dwX}},

		dwY: {{dwY}},

		dwXSize: {{dwXSize}},

		dwYSize: {{dwYSize}},

		dwXCountChars: {{dwXCountChars}},

		dwYCountChars: {{dwYCountChars}},

		dwFillAttribute: {{dwFillAttribute}},

		dwFlags: {{dwFlags}},

		wShowWindow: {{wShowWindow}},

		cbReserved2: {{cbReserved2}},

		lpReserved2: {{(ulong)lpReserved2:X16}},

		hStdInput: {{hStdInput}},

		hStdOutput: {{hStdOutput}},

		hStdError: {{hStdError}}
	}
	""";

	#endregion
#endif
}
#nullable disable


