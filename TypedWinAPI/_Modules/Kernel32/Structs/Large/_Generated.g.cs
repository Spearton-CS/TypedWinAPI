#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

namespace TypedWinAPI.Kernel32;

/// <summary>
/// Blittable (unmanaged) large struct with size 48. Abstraction over Win32 VideoModeInformation
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 48)]
public unsafe partial struct VideoModeInformation
{

	#region Fields

	[FieldOffset(0)] public uint Length;

	[FieldOffset(4)] public VideoDisplayMode ModeIndex;

	[FieldOffset(8)] public uint VisScreenWidth;

	[FieldOffset(12)] public uint VisScreenHeight;

	[FieldOffset(16)] public uint BitsPerPlane;

	[FieldOffset(20)] public uint NumberOfPlanes;

	[FieldOffset(24)] public uint Frequency;

	[FieldOffset(28)] public uint XMillimeter;

	[FieldOffset(32)] public uint YMillimeter;

	[FieldOffset(36)] public uint NumberOfButtons;

	[FieldOffset(40)] public uint NumberOfPointerButtons;

	[FieldOffset(44)] public Bool32 Interlaced;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is VideoModeInformation other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in VideoModeInformation other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in VideoModeInformation a, scoped in VideoModeInformation b)
	{
		return
		a.Length == b.Length &&

		a.ModeIndex == b.ModeIndex &&

		a.VisScreenWidth == b.VisScreenWidth &&

		a.VisScreenHeight == b.VisScreenHeight &&

		a.BitsPerPlane == b.BitsPerPlane &&

		a.NumberOfPlanes == b.NumberOfPlanes &&

		a.Frequency == b.Frequency &&

		a.XMillimeter == b.XMillimeter &&

		a.YMillimeter == b.YMillimeter &&

		a.NumberOfButtons == b.NumberOfButtons &&

		a.NumberOfPointerButtons == b.NumberOfPointerButtons &&

		a.Interlaced == b.Interlaced
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in VideoModeInformation a, scoped in VideoModeInformation b)
	{
		return
		!(a.Length == b.Length) ||

		!(a.ModeIndex == b.ModeIndex) ||

		!(a.VisScreenWidth == b.VisScreenWidth) ||

		!(a.VisScreenHeight == b.VisScreenHeight) ||

		!(a.BitsPerPlane == b.BitsPerPlane) ||

		!(a.NumberOfPlanes == b.NumberOfPlanes) ||

		!(a.Frequency == b.Frequency) ||

		!(a.XMillimeter == b.XMillimeter) ||

		!(a.YMillimeter == b.YMillimeter) ||

		!(a.NumberOfButtons == b.NumberOfButtons) ||

		!(a.NumberOfPointerButtons == b.NumberOfPointerButtons) ||

		!(a.Interlaced == b.Interlaced)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	VideoModeInformation
	{
		Length: {{Length}},

		ModeIndex: {{ModeIndex}},

		VisScreenWidth: {{VisScreenWidth}},

		VisScreenHeight: {{VisScreenHeight}},

		BitsPerPlane: {{BitsPerPlane}},

		NumberOfPlanes: {{NumberOfPlanes}},

		Frequency: {{Frequency}},

		XMillimeter: {{XMillimeter}},

		YMillimeter: {{YMillimeter}},

		NumberOfButtons: {{NumberOfButtons}},

		NumberOfPointerButtons: {{NumberOfPointerButtons}},

		Interlaced: {{Interlaced}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) large struct with size 40. Abstraction over Win32 DriveLayoutGpt
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct DriveLayoutGpt
{
	#region Construct

	public DriveLayoutGpt(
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
	public readonly override bool Equals(object? obj) => obj is DriveLayoutGpt other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in DriveLayoutGpt other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in DriveLayoutGpt a, scoped in DriveLayoutGpt b)
	{
		return
		a.DiskId == b.DiskId &&

		a.StartingUsableOffset == b.StartingUsableOffset &&

		a.UsableLength == b.UsableLength &&

		a.MaxPartitionCount == b.MaxPartitionCount
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in DriveLayoutGpt a, scoped in DriveLayoutGpt b)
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
	DriveLayoutGpt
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
/// Blittable (unmanaged) large struct with size 40. Abstraction over Win32 DriveLayoutMbr
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct DriveLayoutMbr
{
	#region Construct

	public DriveLayoutMbr(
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
	public readonly override bool Equals(object? obj) => obj is DriveLayoutMbr other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in DriveLayoutMbr other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in DriveLayoutMbr a, scoped in DriveLayoutMbr b)
	{
		return
		a.Signature == b.Signature &&

		a.CheckSum == b.CheckSum
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in DriveLayoutMbr a, scoped in DriveLayoutMbr b)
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
	DriveLayoutMbr
	{
		Signature: {{Signature}},

		CheckSum: {{CheckSum}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) large struct with size 192. Abstraction over Win32 DriveLayoutInformationEx
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 192)]
public unsafe partial struct DriveLayoutInformationEx
{

	#region Fields

	[FieldOffset(0)] public PartitionStyle PartitionStyle;

	[FieldOffset(4)] public uint PartitionCount;

	[FieldOffset(8)] public DriveLayoutMbr Mbr;

	[FieldOffset(8)] public DriveLayoutGpt Gpt;

	[FieldOffset(48)] public PartitionInformationEx FirstEntry;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is DriveLayoutInformationEx other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in DriveLayoutInformationEx other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in DriveLayoutInformationEx a, scoped in DriveLayoutInformationEx b)
	{
		return
		a.PartitionStyle == b.PartitionStyle &&

		a.PartitionCount == b.PartitionCount &&

		a.Mbr == b.Mbr &&

		a.FirstEntry == b.FirstEntry
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in DriveLayoutInformationEx a, scoped in DriveLayoutInformationEx b)
	{
		return
		!(a.PartitionStyle == b.PartitionStyle) ||

		!(a.PartitionCount == b.PartitionCount) ||

		!(a.Mbr == b.Mbr) ||

		!(a.FirstEntry == b.FirstEntry)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	DriveLayoutInformationEx
	{
		PartitionStyle: {{PartitionStyle}},

		PartitionCount: {{PartitionCount}},

		Mbr: {{Mbr}},

		Gpt: {{Gpt}},

		FirstEntry: {{FirstEntry}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) large struct with size 112. Abstraction over Win32 PartitionInformationGpt
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 112)]
public unsafe partial struct PartitionInformationGpt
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
	public readonly override bool Equals(object? obj) => obj is PartitionInformationGpt other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PartitionInformationGpt other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PartitionInformationGpt a, scoped in PartitionInformationGpt b)
	{
		return
		a.PartitionType == b.PartitionType &&

		a.PartitionId == b.PartitionId &&

		a.Attributes == b.Attributes &&

		MemoryMarshal.CreateReadOnlySpan< char>(in a.Name[0], 36).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< char>(in b.Name[0], 36))
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in PartitionInformationGpt a, scoped in PartitionInformationGpt b)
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
	PartitionInformationGpt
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
/// Blittable (unmanaged) large struct with size 112. Abstraction over Win32 PartitionInformationMbr
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 112)]
public unsafe partial struct PartitionInformationMbr
{
	#region Construct

	public PartitionInformationMbr(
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
	public readonly override bool Equals(object? obj) => obj is PartitionInformationMbr other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PartitionInformationMbr other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PartitionInformationMbr a, scoped in PartitionInformationMbr b)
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
	public static bool operator !=(scoped in PartitionInformationMbr a, scoped in PartitionInformationMbr b)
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
	PartitionInformationMbr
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
/// Blittable (unmanaged) large struct with size 144. Abstraction over Win32 PartitionInformationEx
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 144)]
public unsafe partial struct PartitionInformationEx
{

	#region Fields

	[FieldOffset(0)] public PartitionStyle PartitionStyle;

	[FieldOffset(8)] public long StartingOffset;

	[FieldOffset(16)] public long PartitionLength;

	[FieldOffset(24)] public uint PartitionNumber;

	[FieldOffset(28)] public Bool8 RewritePartition;

	[FieldOffset(32)] public PartitionInformationMbr Mbr;

	[FieldOffset(32)] public PartitionInformationGpt Gpt;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PartitionInformationEx other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PartitionInformationEx other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PartitionInformationEx a, scoped in PartitionInformationEx b)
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
	public static bool operator !=(scoped in PartitionInformationEx a, scoped in PartitionInformationEx b)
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
	PartitionInformationEx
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
#nullable disable

