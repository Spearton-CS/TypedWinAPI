#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Kernel32;

/// <summary>
/// Blittable (unmanaged) struct with size 20. WinAPI: FormatParameters
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 20)]
public unsafe partial struct FormatParameters :
	IEqualityOperators<FormatParameters, FormatParameters, bool>, IEquatable<FormatParameters>
{
	#region Construct

	public FormatParameters(
MediaType MediaType,
uint StartCylinderNumber,
uint EndCylinderNumber,
uint StartHeadNumber,
uint EndHeadNumber
	)
	{
		this.MediaType = MediaType;

		this.StartCylinderNumber = StartCylinderNumber;

		this.EndCylinderNumber = EndCylinderNumber;

		this.StartHeadNumber = StartHeadNumber;

		this.EndHeadNumber = EndHeadNumber;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public MediaType MediaType;

	[FieldOffset(4)] public uint StartCylinderNumber;

	[FieldOffset(8)] public uint EndCylinderNumber;

	[FieldOffset(12)] public uint StartHeadNumber;

	[FieldOffset(16)] public uint EndHeadNumber;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is FormatParameters other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(FormatParameters other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(FormatParameters a, FormatParameters b)
	{
		return
		a.MediaType == b.MediaType &&

		a.StartCylinderNumber == b.StartCylinderNumber &&

		a.EndCylinderNumber == b.EndCylinderNumber &&

		a.StartHeadNumber == b.StartHeadNumber &&

		a.EndHeadNumber == b.EndHeadNumber
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(FormatParameters a, FormatParameters b)
	{
		return
		!(a.MediaType == b.MediaType) ||

		!(a.StartCylinderNumber == b.StartCylinderNumber) ||

		!(a.EndCylinderNumber == b.EndCylinderNumber) ||

		!(a.StartHeadNumber == b.StartHeadNumber) ||

		!(a.EndHeadNumber == b.EndHeadNumber)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	FormatParameters
	{
		MediaType: {{MediaType}},

		StartCylinderNumber: {{StartCylinderNumber}},

		EndCylinderNumber: {{EndCylinderNumber}},

		StartHeadNumber: {{StartHeadNumber}},

		EndHeadNumber: {{EndHeadNumber}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 24. WinAPI: DiskGeometry
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct DiskGeometry :
	IEqualityOperators<DiskGeometry, DiskGeometry, bool>, IEquatable<DiskGeometry>
{
	#region Construct

	public DiskGeometry(
long Cylinders,
MediaType MediaType,
uint TracksPerCylinder,
uint SectorsPerTrack,
uint BytesPerSector
	)
	{
		this.Cylinders = Cylinders;

		this.MediaType = MediaType;

		this.TracksPerCylinder = TracksPerCylinder;

		this.SectorsPerTrack = SectorsPerTrack;

		this.BytesPerSector = BytesPerSector;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public long Cylinders;

	[FieldOffset(8)] public MediaType MediaType;

	[FieldOffset(12)] public uint TracksPerCylinder;

	[FieldOffset(16)] public uint SectorsPerTrack;

	[FieldOffset(20)] public uint BytesPerSector;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is DiskGeometry other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(DiskGeometry other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(DiskGeometry a, DiskGeometry b)
	{
		return
		a.Cylinders == b.Cylinders &&

		a.MediaType == b.MediaType &&

		a.TracksPerCylinder == b.TracksPerCylinder &&

		a.SectorsPerTrack == b.SectorsPerTrack &&

		a.BytesPerSector == b.BytesPerSector
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(DiskGeometry a, DiskGeometry b)
	{
		return
		!(a.Cylinders == b.Cylinders) ||

		!(a.MediaType == b.MediaType) ||

		!(a.TracksPerCylinder == b.TracksPerCylinder) ||

		!(a.SectorsPerTrack == b.SectorsPerTrack) ||

		!(a.BytesPerSector == b.BytesPerSector)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	DiskGeometry
	{
		Cylinders: {{Cylinders}},

		MediaType: {{MediaType}},

		TracksPerCylinder: {{TracksPerCylinder}},

		SectorsPerTrack: {{SectorsPerTrack}},

		BytesPerSector: {{BytesPerSector}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) header struct with size 32 (omits trailing variable-length Data[]). WinAPI: DiskGeometryEx
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 32)]
public unsafe partial struct DiskGeometryEx :
	IEqualityOperators<DiskGeometryEx, DiskGeometryEx, bool>, IEquatable<DiskGeometryEx>
{
	#region Construct

	public DiskGeometryEx(
DiskGeometry Geometry,
long DiskSize
	)
	{
		this.Geometry = Geometry;

		this.DiskSize = DiskSize;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public DiskGeometry Geometry;

	[FieldOffset(24)] public long DiskSize;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is DiskGeometryEx other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(DiskGeometryEx other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(DiskGeometryEx a, DiskGeometryEx b)
	{
		return
		a.Geometry == b.Geometry &&

		a.DiskSize == b.DiskSize
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(DiskGeometryEx a, DiskGeometryEx b)
	{
		return
		!(a.Geometry == b.Geometry) ||

		!(a.DiskSize == b.DiskSize)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	DiskGeometryEx
	{
		Geometry: {{Geometry}},

		DiskSize: {{DiskSize}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 16. WinAPI: FileZeroDataInfo
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public unsafe partial struct FileZeroDataInfo :
	IEqualityOperators<FileZeroDataInfo, FileZeroDataInfo, bool>, IEquatable<FileZeroDataInfo>
{
	#region Construct

	public FileZeroDataInfo(
long FileOffset,
long BeyondFinalZero
	)
	{
		this.FileOffset = FileOffset;

		this.BeyondFinalZero = BeyondFinalZero;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public long FileOffset;

	[FieldOffset(8)] public long BeyondFinalZero;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is FileZeroDataInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(FileZeroDataInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(FileZeroDataInfo a, FileZeroDataInfo b)
	{
		return
		a.FileOffset == b.FileOffset &&

		a.BeyondFinalZero == b.BeyondFinalZero
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(FileZeroDataInfo a, FileZeroDataInfo b)
	{
		return
		!(a.FileOffset == b.FileOffset) ||

		!(a.BeyondFinalZero == b.BeyondFinalZero)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	FileZeroDataInfo
	{
		FileOffset: {{FileOffset}},

		BeyondFinalZero: {{BeyondFinalZero}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 32. WinAPI: MoveFileData
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 32)]
public unsafe partial struct MoveFileData :
	IEqualityOperators<MoveFileData, MoveFileData, bool>, IEquatable<MoveFileData>
{
	#region Construct

	public MoveFileData(
FileHandle FileHandle,
long StartingVcn,
long StartingLcn,
uint ClusterCount
	)
	{
		this.FileHandle = FileHandle;

		this.StartingVcn = StartingVcn;

		this.StartingLcn = StartingLcn;

		this.ClusterCount = ClusterCount;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public FileHandle FileHandle;

	[FieldOffset(8)] public long StartingVcn;

	[FieldOffset(16)] public long StartingLcn;

	[FieldOffset(24)] public uint ClusterCount;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is MoveFileData other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(MoveFileData other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(MoveFileData a, MoveFileData b)
	{
		return
		a.FileHandle == b.FileHandle &&

		a.StartingVcn == b.StartingVcn &&

		a.StartingLcn == b.StartingLcn &&

		a.ClusterCount == b.ClusterCount
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(MoveFileData a, MoveFileData b)
	{
		return
		!(a.FileHandle == b.FileHandle) ||

		!(a.StartingVcn == b.StartingVcn) ||

		!(a.StartingLcn == b.StartingLcn) ||

		!(a.ClusterCount == b.ClusterCount)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	MoveFileData
	{
		FileHandle: {{FileHandle}},

		StartingVcn: {{StartingVcn}},

		StartingLcn: {{StartingLcn}},

		ClusterCount: {{ClusterCount}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) header struct with size 24. WinAPI: ReparseDataBuffer
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct ReparseDataBuffer :
	IEqualityOperators<ReparseDataBuffer, ReparseDataBuffer, bool>, IEquatable<ReparseDataBuffer>
{

	#region Fields

	[FieldOffset(0)] public ReparseDataBufferHeader Header;

	[FieldOffset(8)] public ushort SymlinkSubstituteNameOffset;

	[FieldOffset(10)] public ushort SymlinkSubstituteNameLength;

	[FieldOffset(12)] public ushort SymlinkPrintNameOffset;

	[FieldOffset(14)] public ushort SymlinkPrintNameLength;

	[FieldOffset(16)] public uint SymlinkFlags;

	[FieldOffset(8)] public ushort MountPointSubstituteNameOffset;

	[FieldOffset(10)] public ushort MountPointSubstituteNameLength;

	[FieldOffset(12)] public ushort MountPointPrintNameOffset;

	[FieldOffset(14)] public ushort MountPointPrintNameLength;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is ReparseDataBuffer other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ReparseDataBuffer other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ReparseDataBuffer a, ReparseDataBuffer b)
	{
		return
		a.Header == b.Header &&

		a.SymlinkSubstituteNameOffset == b.SymlinkSubstituteNameOffset &&

		a.SymlinkSubstituteNameLength == b.SymlinkSubstituteNameLength &&

		a.SymlinkPrintNameOffset == b.SymlinkPrintNameOffset &&

		a.SymlinkPrintNameLength == b.SymlinkPrintNameLength &&

		a.SymlinkFlags == b.SymlinkFlags
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ReparseDataBuffer a, ReparseDataBuffer b)
	{
		return
		!(a.Header == b.Header) ||

		!(a.SymlinkSubstituteNameOffset == b.SymlinkSubstituteNameOffset) ||

		!(a.SymlinkSubstituteNameLength == b.SymlinkSubstituteNameLength) ||

		!(a.SymlinkPrintNameOffset == b.SymlinkPrintNameOffset) ||

		!(a.SymlinkPrintNameLength == b.SymlinkPrintNameLength) ||

		!(a.SymlinkFlags == b.SymlinkFlags)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	ReparseDataBuffer
	{
		Header: {{Header}},

		SymlinkSubstituteNameOffset: {{SymlinkSubstituteNameOffset}},

		SymlinkSubstituteNameLength: {{SymlinkSubstituteNameLength}},

		SymlinkPrintNameOffset: {{SymlinkPrintNameOffset}},

		SymlinkPrintNameLength: {{SymlinkPrintNameLength}},

		SymlinkFlags: {{SymlinkFlags}},

		MountPointSubstituteNameOffset: {{MountPointSubstituteNameOffset}},

		MountPointSubstituteNameLength: {{MountPointSubstituteNameLength}},

		MountPointPrintNameOffset: {{MountPointPrintNameOffset}},

		MountPointPrintNameLength: {{MountPointPrintNameLength}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 24. WinAPI: MountManagerMountPoint
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct MountMgrMountPoint :
	IEqualityOperators<MountMgrMountPoint, MountMgrMountPoint, bool>, IEquatable<MountMgrMountPoint>
{
	#region Construct

	public MountMgrMountPoint(
uint SymbolicLinkNameOffset,
ushort SymbolicLinkNameLength,
uint UniqueIdOffset,
ushort UniqueIdLength,
uint DeviceNameOffset,
ushort DeviceNameLength
	)
	{
		this.SymbolicLinkNameOffset = SymbolicLinkNameOffset;

		this.SymbolicLinkNameLength = SymbolicLinkNameLength;

		this.UniqueIdOffset = UniqueIdOffset;

		this.UniqueIdLength = UniqueIdLength;

		this.DeviceNameOffset = DeviceNameOffset;

		this.DeviceNameLength = DeviceNameLength;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public uint SymbolicLinkNameOffset;

	[FieldOffset(4)] public ushort SymbolicLinkNameLength;

	[FieldOffset(8)] public uint UniqueIdOffset;

	[FieldOffset(12)] public ushort UniqueIdLength;

	[FieldOffset(16)] public uint DeviceNameOffset;

	[FieldOffset(20)] public ushort DeviceNameLength;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is MountMgrMountPoint other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(MountMgrMountPoint other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(MountMgrMountPoint a, MountMgrMountPoint b)
	{
		return
		a.SymbolicLinkNameOffset == b.SymbolicLinkNameOffset &&

		a.SymbolicLinkNameLength == b.SymbolicLinkNameLength &&

		a.UniqueIdOffset == b.UniqueIdOffset &&

		a.UniqueIdLength == b.UniqueIdLength &&

		a.DeviceNameOffset == b.DeviceNameOffset &&

		a.DeviceNameLength == b.DeviceNameLength
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(MountMgrMountPoint a, MountMgrMountPoint b)
	{
		return
		!(a.SymbolicLinkNameOffset == b.SymbolicLinkNameOffset) ||

		!(a.SymbolicLinkNameLength == b.SymbolicLinkNameLength) ||

		!(a.UniqueIdOffset == b.UniqueIdOffset) ||

		!(a.UniqueIdLength == b.UniqueIdLength) ||

		!(a.DeviceNameOffset == b.DeviceNameOffset) ||

		!(a.DeviceNameLength == b.DeviceNameLength)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	MountMgrMountPoint
	{
		SymbolicLinkNameOffset: {{SymbolicLinkNameOffset}},

		SymbolicLinkNameLength: {{SymbolicLinkNameLength}},

		UniqueIdOffset: {{UniqueIdOffset}},

		UniqueIdLength: {{UniqueIdLength}},

		DeviceNameOffset: {{DeviceNameOffset}},

		DeviceNameLength: {{DeviceNameLength}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 32. WinAPI: PartitionInfo
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 32)]
public unsafe partial struct PartitionInfo :
	IEqualityOperators<PartitionInfo, PartitionInfo, bool>, IEquatable<PartitionInfo>
{
	#region Construct

	public PartitionInfo(
long StartingOffset,
long PartitionLength,
uint HiddenSectors,
uint PartitionNumber,
PartitionType PartitionType,
Bool8 BootIndicator,
Bool8 RecognizedPartition,
Bool8 RewritePartition
	)
	{
		this.StartingOffset = StartingOffset;

		this.PartitionLength = PartitionLength;

		this.HiddenSectors = HiddenSectors;

		this.PartitionNumber = PartitionNumber;

		this.PartitionType = PartitionType;

		this.BootIndicator = BootIndicator;

		this.RecognizedPartition = RecognizedPartition;

		this.RewritePartition = RewritePartition;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public long StartingOffset;

	[FieldOffset(8)] public long PartitionLength;

	[FieldOffset(16)] public uint HiddenSectors;

	[FieldOffset(20)] public uint PartitionNumber;

	[FieldOffset(24)] public PartitionType PartitionType;

	[FieldOffset(25)] public Bool8 BootIndicator;

	[FieldOffset(26)] public Bool8 RecognizedPartition;

	[FieldOffset(27)] public Bool8 RewritePartition;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PartitionInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(PartitionInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(PartitionInfo a, PartitionInfo b)
	{
		return
		a.StartingOffset == b.StartingOffset &&

		a.PartitionLength == b.PartitionLength &&

		a.HiddenSectors == b.HiddenSectors &&

		a.PartitionNumber == b.PartitionNumber &&

		a.PartitionType == b.PartitionType &&

		a.BootIndicator == b.BootIndicator &&

		a.RecognizedPartition == b.RecognizedPartition &&

		a.RewritePartition == b.RewritePartition
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(PartitionInfo a, PartitionInfo b)
	{
		return
		!(a.StartingOffset == b.StartingOffset) ||

		!(a.PartitionLength == b.PartitionLength) ||

		!(a.HiddenSectors == b.HiddenSectors) ||

		!(a.PartitionNumber == b.PartitionNumber) ||

		!(a.PartitionType == b.PartitionType) ||

		!(a.BootIndicator == b.BootIndicator) ||

		!(a.RecognizedPartition == b.RecognizedPartition) ||

		!(a.RewritePartition == b.RewritePartition)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	PartitionInfo
	{
		StartingOffset: {{StartingOffset}},

		PartitionLength: {{PartitionLength}},

		HiddenSectors: {{HiddenSectors}},

		PartitionNumber: {{PartitionNumber}},

		PartitionType: {{PartitionType}},

		BootIndicator: {{BootIndicator}},

		RecognizedPartition: {{RecognizedPartition}},

		RewritePartition: {{RewritePartition}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 12. WinAPI: StorageDeviceNumber
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 12)]
public unsafe partial struct StorageDeviceNumber :
	IEqualityOperators<StorageDeviceNumber, StorageDeviceNumber, bool>, IEquatable<StorageDeviceNumber>
{
	#region Construct

	public StorageDeviceNumber(
DeviceType DeviceType,
uint DeviceNumber,
uint PartitionNumber
	)
	{
		this.DeviceType = DeviceType;

		this.DeviceNumber = DeviceNumber;

		this.PartitionNumber = PartitionNumber;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public DeviceType DeviceType;

	[FieldOffset(4)] public uint DeviceNumber;

	[FieldOffset(8)] public uint PartitionNumber;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is StorageDeviceNumber other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(StorageDeviceNumber other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(StorageDeviceNumber a, StorageDeviceNumber b)
	{
		return
		a.DeviceType == b.DeviceType &&

		a.DeviceNumber == b.DeviceNumber &&

		a.PartitionNumber == b.PartitionNumber
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(StorageDeviceNumber a, StorageDeviceNumber b)
	{
		return
		!(a.DeviceType == b.DeviceType) ||

		!(a.DeviceNumber == b.DeviceNumber) ||

		!(a.PartitionNumber == b.PartitionNumber)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	StorageDeviceNumber
	{
		DeviceType: {{DeviceType}},

		DeviceNumber: {{DeviceNumber}},

		PartitionNumber: {{PartitionNumber}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 12. WinAPI: StoragePropertyQuery
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 12)]
public unsafe partial struct StoragePropertyQuery :
	IEqualityOperators<StoragePropertyQuery, StoragePropertyQuery, bool>, IEquatable<StoragePropertyQuery>
{
	#region Construct

	public StoragePropertyQuery(
StoragePropertyId PropertyId,
StorageQueryType QueryType,
byte AdditionalParameters
	)
	{
		this.PropertyId = PropertyId;

		this.QueryType = QueryType;

		this.AdditionalParameters = AdditionalParameters;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public StoragePropertyId PropertyId;

	[FieldOffset(4)] public StorageQueryType QueryType;

	[FieldOffset(8)] public byte AdditionalParameters;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is StoragePropertyQuery other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(StoragePropertyQuery other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(StoragePropertyQuery a, StoragePropertyQuery b)
	{
		return
		a.PropertyId == b.PropertyId &&

		a.QueryType == b.QueryType &&

		a.AdditionalParameters == b.AdditionalParameters
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(StoragePropertyQuery a, StoragePropertyQuery b)
	{
		return
		!(a.PropertyId == b.PropertyId) ||

		!(a.QueryType == b.QueryType) ||

		!(a.AdditionalParameters == b.AdditionalParameters)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	StoragePropertyQuery
	{
		PropertyId: {{PropertyId}},

		QueryType: {{QueryType}},

		AdditionalParameters: {{AdditionalParameters}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 32. Contains information used in asynchronous (overlapped) I/O. WinAPI: Overlapped
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 32)]
public unsafe partial struct Overlapped :
	IEqualityOperators<Overlapped, Overlapped, bool>, IEquatable<Overlapped>
{
	#region Construct

	public Overlapped(
ulong Internal,
ulong InternalHigh,
void* Pointer,
EventHandle Event
	)
	{
		this.Internal = Internal;

		this.InternalHigh = InternalHigh;

		this.Pointer = Pointer;

		this.Event = Event;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public ulong Internal;

	[FieldOffset(8)] public ulong InternalHigh;

	[FieldOffset(16)] public uint Offset;

	[FieldOffset(20)] public uint OffsetHigh;

	[FieldOffset(16)] public void* Pointer;

	[FieldOffset(24)] public EventHandle Event;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is Overlapped other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Overlapped other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Overlapped a, Overlapped b)
	{
		return
		a.Internal == b.Internal &&

		a.InternalHigh == b.InternalHigh &&

		a.Pointer == b.Pointer &&

		a.Event == b.Event
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Overlapped a, Overlapped b)
	{
		return
		!(a.Internal == b.Internal) ||

		!(a.InternalHigh == b.InternalHigh) ||

		!(a.Pointer == b.Pointer) ||

		!(a.Event == b.Event)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	Overlapped
	{
		Internal: {{Internal}},

		InternalHigh: {{InternalHigh}},

		Offset: {{Offset}},

		OffsetHigh: {{OffsetHigh}},

		Pointer: {{(ulong)Pointer:X16}},

		Event: {{Event}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 24. Contains the security descriptor for an object and whether the handle is inheritable. WinAPI: SecurityAttributes
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct SecurityAttributes :
	IEqualityOperators<SecurityAttributes, SecurityAttributes, bool>, IEquatable<SecurityAttributes>
{
	#region Construct

	public SecurityAttributes(
uint Length,
void* SecurityDescriptor,
Bool32 InheritHandle
	)
	{
		this.Length = Length;

		this.SecurityDescriptor = SecurityDescriptor;

		this.InheritHandle = InheritHandle;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public uint Length;

	[FieldOffset(8)] public void* SecurityDescriptor;

	[FieldOffset(16)] public Bool32 InheritHandle;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is SecurityAttributes other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(SecurityAttributes other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(SecurityAttributes a, SecurityAttributes b)
	{
		return
		a.Length == b.Length &&

		a.SecurityDescriptor == b.SecurityDescriptor &&

		a.InheritHandle == b.InheritHandle
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(SecurityAttributes a, SecurityAttributes b)
	{
		return
		!(a.Length == b.Length) ||

		!(a.SecurityDescriptor == b.SecurityDescriptor) ||

		!(a.InheritHandle == b.InheritHandle)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	SecurityAttributes
	{
		Length: {{Length}},

		SecurityDescriptor: {{(ulong)SecurityDescriptor:X16}},

		InheritHandle: {{InheritHandle}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 52. WinAPI: ByHandleFileInfo
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 52)]
public unsafe partial struct ByHandleFileInfo :
	IEqualityOperators<ByHandleFileInfo, ByHandleFileInfo, bool>, IEquatable<ByHandleFileInfo>
{
	#region Construct

	public ByHandleFileInfo(
FileAttributes FileAttributes,
FileTime CreationTime,
FileTime LastAccessTime,
FileTime LastWriteTime,
uint VolumeSerialNumber,
uint FileSizeHigh,
uint FileSizeLow,
uint NumberOfLinks,
uint FileIndexHigh,
uint FileIndexLow
	)
	{
		this.FileAttributes = FileAttributes;

		this.CreationTime = CreationTime;

		this.LastAccessTime = LastAccessTime;

		this.LastWriteTime = LastWriteTime;

		this.VolumeSerialNumber = VolumeSerialNumber;

		this.FileSizeHigh = FileSizeHigh;

		this.FileSizeLow = FileSizeLow;

		this.NumberOfLinks = NumberOfLinks;

		this.FileIndexHigh = FileIndexHigh;

		this.FileIndexLow = FileIndexLow;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public FileAttributes FileAttributes;

	[FieldOffset(4)] public FileTime CreationTime;

	[FieldOffset(12)] public FileTime LastAccessTime;

	[FieldOffset(20)] public FileTime LastWriteTime;

	[FieldOffset(28)] public uint VolumeSerialNumber;

	[FieldOffset(32)] public uint FileSizeHigh;

	[FieldOffset(36)] public uint FileSizeLow;

	[FieldOffset(40)] public uint NumberOfLinks;

	[FieldOffset(44)] public uint FileIndexHigh;

	[FieldOffset(48)] public uint FileIndexLow;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is ByHandleFileInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ByHandleFileInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ByHandleFileInfo a, ByHandleFileInfo b)
	{
		return
		a.FileAttributes == b.FileAttributes &&

		a.CreationTime == b.CreationTime &&

		a.LastAccessTime == b.LastAccessTime &&

		a.LastWriteTime == b.LastWriteTime &&

		a.VolumeSerialNumber == b.VolumeSerialNumber &&

		a.FileSizeHigh == b.FileSizeHigh &&

		a.FileSizeLow == b.FileSizeLow &&

		a.NumberOfLinks == b.NumberOfLinks &&

		a.FileIndexHigh == b.FileIndexHigh &&

		a.FileIndexLow == b.FileIndexLow
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ByHandleFileInfo a, ByHandleFileInfo b)
	{
		return
		!(a.FileAttributes == b.FileAttributes) ||

		!(a.CreationTime == b.CreationTime) ||

		!(a.LastAccessTime == b.LastAccessTime) ||

		!(a.LastWriteTime == b.LastWriteTime) ||

		!(a.VolumeSerialNumber == b.VolumeSerialNumber) ||

		!(a.FileSizeHigh == b.FileSizeHigh) ||

		!(a.FileSizeLow == b.FileSizeLow) ||

		!(a.NumberOfLinks == b.NumberOfLinks) ||

		!(a.FileIndexHigh == b.FileIndexHigh) ||

		!(a.FileIndexLow == b.FileIndexLow)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	ByHandleFileInfo
	{
		FileAttributes: {{FileAttributes}},

		CreationTime: {{CreationTime}},

		LastAccessTime: {{LastAccessTime}},

		LastWriteTime: {{LastWriteTime}},

		VolumeSerialNumber: {{VolumeSerialNumber}},

		FileSizeHigh: {{FileSizeHigh}},

		FileSizeLow: {{FileSizeLow}},

		NumberOfLinks: {{NumberOfLinks}},

		FileIndexHigh: {{FileIndexHigh}},

		FileIndexLow: {{FileIndexLow}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 24. Contains information about a newly created process and its primary thread. WinAPI: ProcessInfo
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct ProcessInfo :
	IEqualityOperators<ProcessInfo, ProcessInfo, bool>, IEquatable<ProcessInfo>
{
	#region Construct

	public ProcessInfo(
ProcessHandle Process,
ThreadHandle Thread,
uint ProcessId,
uint ThreadId
	)
	{
		this.Process = Process;

		this.Thread = Thread;

		this.ProcessId = ProcessId;

		this.ThreadId = ThreadId;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public ProcessHandle Process;

	[FieldOffset(8)] public ThreadHandle Thread;

	[FieldOffset(16)] public uint ProcessId;

	[FieldOffset(20)] public uint ThreadId;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is ProcessInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ProcessInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ProcessInfo a, ProcessInfo b)
	{
		return
		a.Process == b.Process &&

		a.Thread == b.Thread &&

		a.ProcessId == b.ProcessId &&

		a.ThreadId == b.ThreadId
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ProcessInfo a, ProcessInfo b)
	{
		return
		!(a.Process == b.Process) ||

		!(a.Thread == b.Thread) ||

		!(a.ProcessId == b.ProcessId) ||

		!(a.ThreadId == b.ThreadId)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	ProcessInfo
	{
		Process: {{Process}},

		Thread: {{Thread}},

		ProcessId: {{ProcessId}},

		ThreadId: {{ThreadId}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 48. Contains information about a range of pages in virtual address space. WinAPI: MemoryBasicInfo
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 48)]
public unsafe partial struct MemoryBasicInfo :
	IEqualityOperators<MemoryBasicInfo, MemoryBasicInfo, bool>, IEquatable<MemoryBasicInfo>
{
	#region Construct

	public MemoryBasicInfo(
void* BaseAddress,
void* AllocationBase,
MemoryProtection AllocationProtect,
ushort PartitionId,
ulong RegionSize,
MemoryState State,
MemoryProtection Protect,
MemoryType Type
	)
	{
		this.BaseAddress = BaseAddress;

		this.AllocationBase = AllocationBase;

		this.AllocationProtect = AllocationProtect;

		this.PartitionId = PartitionId;

		this.RegionSize = RegionSize;

		this.State = State;

		this.Protect = Protect;

		this.Type = Type;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public void* BaseAddress;

	[FieldOffset(8)] public void* AllocationBase;

	[FieldOffset(16)] public MemoryProtection AllocationProtect;

	[FieldOffset(20)] public ushort PartitionId;

	[FieldOffset(24)] public ulong RegionSize;

	[FieldOffset(32)] public MemoryState State;

	[FieldOffset(36)] public MemoryProtection Protect;

	[FieldOffset(40)] public MemoryType Type;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is MemoryBasicInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(MemoryBasicInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(MemoryBasicInfo a, MemoryBasicInfo b)
	{
		return
		a.BaseAddress == b.BaseAddress &&

		a.AllocationBase == b.AllocationBase &&

		a.AllocationProtect == b.AllocationProtect &&

		a.PartitionId == b.PartitionId &&

		a.RegionSize == b.RegionSize &&

		a.State == b.State &&

		a.Protect == b.Protect &&

		a.Type == b.Type
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(MemoryBasicInfo a, MemoryBasicInfo b)
	{
		return
		!(a.BaseAddress == b.BaseAddress) ||

		!(a.AllocationBase == b.AllocationBase) ||

		!(a.AllocationProtect == b.AllocationProtect) ||

		!(a.PartitionId == b.PartitionId) ||

		!(a.RegionSize == b.RegionSize) ||

		!(a.State == b.State) ||

		!(a.Protect == b.Protect) ||

		!(a.Type == b.Type)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	MemoryBasicInfo
	{
		BaseAddress: {{(ulong)BaseAddress:X16}},

		AllocationBase: {{(ulong)AllocationBase:X16}},

		AllocationProtect: {{AllocationProtect}},

		PartitionId: {{PartitionId}},

		RegionSize: {{RegionSize}},

		State: {{State}},

		Protect: {{Protect}},

		Type: {{Type}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 40. Defines a critical section object for intra-process thread synchronization. WinAPI: CriticalSection
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct CriticalSection :
	IEqualityOperators<CriticalSection, CriticalSection, bool>, IEquatable<CriticalSection>
{
	#region Construct

	public CriticalSection(
void* DebugInfo,
int LockCount,
int RecursionCount,
ThreadHandle OwningThread,
EventHandle LockSemaphore,
ulong SpinCount
	)
	{
		this.DebugInfo = DebugInfo;

		this.LockCount = LockCount;

		this.RecursionCount = RecursionCount;

		this.OwningThread = OwningThread;

		this.LockSemaphore = LockSemaphore;

		this.SpinCount = SpinCount;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public void* DebugInfo;

	[FieldOffset(8)] public int LockCount;

	[FieldOffset(12)] public int RecursionCount;

	[FieldOffset(16)] public ThreadHandle OwningThread;

	[FieldOffset(24)] public EventHandle LockSemaphore;

	[FieldOffset(32)] public ulong SpinCount;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is CriticalSection other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(CriticalSection other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(CriticalSection a, CriticalSection b)
	{
		return
		a.DebugInfo == b.DebugInfo &&

		a.LockCount == b.LockCount &&

		a.RecursionCount == b.RecursionCount &&

		a.OwningThread == b.OwningThread &&

		a.LockSemaphore == b.LockSemaphore &&

		a.SpinCount == b.SpinCount
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(CriticalSection a, CriticalSection b)
	{
		return
		!(a.DebugInfo == b.DebugInfo) ||

		!(a.LockCount == b.LockCount) ||

		!(a.RecursionCount == b.RecursionCount) ||

		!(a.OwningThread == b.OwningThread) ||

		!(a.LockSemaphore == b.LockSemaphore) ||

		!(a.SpinCount == b.SpinCount)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	CriticalSection
	{
		DebugInfo: {{(ulong)DebugInfo:X16}},

		LockCount: {{LockCount}},

		RecursionCount: {{RecursionCount}},

		OwningThread: {{OwningThread}},

		LockSemaphore: {{LockSemaphore}},

		SpinCount: {{SpinCount}}
	}
	""";

	#endregion
#endif
}
#nullable disable


