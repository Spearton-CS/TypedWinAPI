#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Kernel32;

/// <summary>
/// Blittable (unmanaged) small struct with size 20. Abstraction over Win32 FORMAT_PARAMETERS
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 20)]
public unsafe partial struct FORMAT_PARAMETERS :
	IEqualityOperators<FORMAT_PARAMETERS, FORMAT_PARAMETERS, bool>, IEquatable<FORMAT_PARAMETERS>
{
	#region Construct

	public FORMAT_PARAMETERS(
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
	public readonly override bool Equals(object? obj) => obj is FORMAT_PARAMETERS other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(FORMAT_PARAMETERS other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(FORMAT_PARAMETERS a, FORMAT_PARAMETERS b)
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
	public static bool operator !=(FORMAT_PARAMETERS a, FORMAT_PARAMETERS b)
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
	FORMAT_PARAMETERS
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
/// Blittable (unmanaged) small struct with size 24. Abstraction over Win32 DISK_GEOMETRY
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct DISK_GEOMETRY :
	IEqualityOperators<DISK_GEOMETRY, DISK_GEOMETRY, bool>, IEquatable<DISK_GEOMETRY>
{
	#region Construct

	public DISK_GEOMETRY(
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
	public readonly override bool Equals(object? obj) => obj is DISK_GEOMETRY other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(DISK_GEOMETRY other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(DISK_GEOMETRY a, DISK_GEOMETRY b)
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
	public static bool operator !=(DISK_GEOMETRY a, DISK_GEOMETRY b)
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
	DISK_GEOMETRY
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
/// Blittable (unmanaged) small struct with size 32. Abstraction over Win32 DISK_GEOMETRY_EX
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 32)]
public unsafe partial struct DISK_GEOMETRY_EX :
	IEqualityOperators<DISK_GEOMETRY_EX, DISK_GEOMETRY_EX, bool>, IEquatable<DISK_GEOMETRY_EX>
{
	#region Construct

	public DISK_GEOMETRY_EX(
DISK_GEOMETRY Geometry,
long DiskSize
	)
	{
		this.Geometry = Geometry;

		this.DiskSize = DiskSize;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public DISK_GEOMETRY Geometry;

	[FieldOffset(24)] public long DiskSize;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is DISK_GEOMETRY_EX other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(DISK_GEOMETRY_EX other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(DISK_GEOMETRY_EX a, DISK_GEOMETRY_EX b)
	{
		return
		a.Geometry == b.Geometry &&

		a.DiskSize == b.DiskSize
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(DISK_GEOMETRY_EX a, DISK_GEOMETRY_EX b)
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
	DISK_GEOMETRY_EX
	{
		Geometry: {{Geometry}},

		DiskSize: {{DiskSize}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 16. Abstraction over Win32 FILE_ZERO_DATA_INFORMATION
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public unsafe partial struct FILE_ZERO_DATA_INFORMATION :
	IEqualityOperators<FILE_ZERO_DATA_INFORMATION, FILE_ZERO_DATA_INFORMATION, bool>, IEquatable<FILE_ZERO_DATA_INFORMATION>
{
	#region Construct

	public FILE_ZERO_DATA_INFORMATION(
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
	public readonly override bool Equals(object? obj) => obj is FILE_ZERO_DATA_INFORMATION other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(FILE_ZERO_DATA_INFORMATION other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(FILE_ZERO_DATA_INFORMATION a, FILE_ZERO_DATA_INFORMATION b)
	{
		return
		a.FileOffset == b.FileOffset &&

		a.BeyondFinalZero == b.BeyondFinalZero
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(FILE_ZERO_DATA_INFORMATION a, FILE_ZERO_DATA_INFORMATION b)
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
	FILE_ZERO_DATA_INFORMATION
	{
		FileOffset: {{FileOffset}},

		BeyondFinalZero: {{BeyondFinalZero}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 32. Abstraction over Win32 MOVE_FILE_DATA
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 32)]
public unsafe partial struct MOVE_FILE_DATA :
	IEqualityOperators<MOVE_FILE_DATA, MOVE_FILE_DATA, bool>, IEquatable<MOVE_FILE_DATA>
{
	#region Construct

	public MOVE_FILE_DATA(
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
	public readonly override bool Equals(object? obj) => obj is MOVE_FILE_DATA other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(MOVE_FILE_DATA other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(MOVE_FILE_DATA a, MOVE_FILE_DATA b)
	{
		return
		a.FileHandle == b.FileHandle &&

		a.StartingVcn == b.StartingVcn &&

		a.StartingLcn == b.StartingLcn &&

		a.ClusterCount == b.ClusterCount
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(MOVE_FILE_DATA a, MOVE_FILE_DATA b)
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
	MOVE_FILE_DATA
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
/// Blittable (unmanaged) small struct with size 24. Abstraction over Win32 REPARSE_DATA_BUFFER
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct REPARSE_DATA_BUFFER :
	IEqualityOperators<REPARSE_DATA_BUFFER, REPARSE_DATA_BUFFER, bool>, IEquatable<REPARSE_DATA_BUFFER>
{

	#region Fields

	[FieldOffset(0)] public REPARSE_DATA_BUFFER_HEADER Header;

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
	public readonly override bool Equals(object? obj) => obj is REPARSE_DATA_BUFFER other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(REPARSE_DATA_BUFFER other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(REPARSE_DATA_BUFFER a, REPARSE_DATA_BUFFER b)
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
	public static bool operator !=(REPARSE_DATA_BUFFER a, REPARSE_DATA_BUFFER b)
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
	REPARSE_DATA_BUFFER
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
/// Blittable (unmanaged) small struct with size 24. Abstraction over Win32 MOUNTMGR_MOUNT_POINT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct MOUNTMGR_MOUNT_POINT :
	IEqualityOperators<MOUNTMGR_MOUNT_POINT, MOUNTMGR_MOUNT_POINT, bool>, IEquatable<MOUNTMGR_MOUNT_POINT>
{
	#region Construct

	public MOUNTMGR_MOUNT_POINT(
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
	public readonly override bool Equals(object? obj) => obj is MOUNTMGR_MOUNT_POINT other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(MOUNTMGR_MOUNT_POINT other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(MOUNTMGR_MOUNT_POINT a, MOUNTMGR_MOUNT_POINT b)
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
	public static bool operator !=(MOUNTMGR_MOUNT_POINT a, MOUNTMGR_MOUNT_POINT b)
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
	MOUNTMGR_MOUNT_POINT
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
/// Blittable (unmanaged) small struct with size 32. Abstraction over Win32 PARTITION_INFORMATION
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 32)]
public unsafe partial struct PARTITION_INFORMATION :
	IEqualityOperators<PARTITION_INFORMATION, PARTITION_INFORMATION, bool>, IEquatable<PARTITION_INFORMATION>
{
	#region Construct

	public PARTITION_INFORMATION(
long StartingOffset,
long PartitionLength,
uint HiddenSectors,
uint PartitionNumber,
PartitionType PartitionType,
BOOLEAN BootIndicator,
BOOLEAN RecognizedPartition,
BOOLEAN RewritePartition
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

	[FieldOffset(25)] public BOOLEAN BootIndicator;

	[FieldOffset(26)] public BOOLEAN RecognizedPartition;

	[FieldOffset(27)] public BOOLEAN RewritePartition;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PARTITION_INFORMATION other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(PARTITION_INFORMATION other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(PARTITION_INFORMATION a, PARTITION_INFORMATION b)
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
	public static bool operator !=(PARTITION_INFORMATION a, PARTITION_INFORMATION b)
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
	PARTITION_INFORMATION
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
/// Blittable (unmanaged) small struct with size 12. Abstraction over Win32 STORAGE_DEVICE_NUMBER
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 12)]
public unsafe partial struct STORAGE_DEVICE_NUMBER :
	IEqualityOperators<STORAGE_DEVICE_NUMBER, STORAGE_DEVICE_NUMBER, bool>, IEquatable<STORAGE_DEVICE_NUMBER>
{
	#region Construct

	public STORAGE_DEVICE_NUMBER(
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
	public readonly override bool Equals(object? obj) => obj is STORAGE_DEVICE_NUMBER other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(STORAGE_DEVICE_NUMBER other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(STORAGE_DEVICE_NUMBER a, STORAGE_DEVICE_NUMBER b)
	{
		return
		a.DeviceType == b.DeviceType &&

		a.DeviceNumber == b.DeviceNumber &&

		a.PartitionNumber == b.PartitionNumber
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(STORAGE_DEVICE_NUMBER a, STORAGE_DEVICE_NUMBER b)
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
	STORAGE_DEVICE_NUMBER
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
/// Blittable (unmanaged) small struct with size 12. Abstraction over Win32 STORAGE_PROPERTY_QUERY
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 12)]
public unsafe partial struct STORAGE_PROPERTY_QUERY :
	IEqualityOperators<STORAGE_PROPERTY_QUERY, STORAGE_PROPERTY_QUERY, bool>, IEquatable<STORAGE_PROPERTY_QUERY>
{
	#region Construct

	public STORAGE_PROPERTY_QUERY(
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
	public readonly override bool Equals(object? obj) => obj is STORAGE_PROPERTY_QUERY other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(STORAGE_PROPERTY_QUERY other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(STORAGE_PROPERTY_QUERY a, STORAGE_PROPERTY_QUERY b)
	{
		return
		a.PropertyId == b.PropertyId &&

		a.QueryType == b.QueryType &&

		a.AdditionalParameters == b.AdditionalParameters
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(STORAGE_PROPERTY_QUERY a, STORAGE_PROPERTY_QUERY b)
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
	STORAGE_PROPERTY_QUERY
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
/// Contains information used in asynchronous (or overlapped) input and output (I/O).
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 32)]
public unsafe partial struct OVERLAPPED :
	IEqualityOperators<OVERLAPPED, OVERLAPPED, bool>, IEquatable<OVERLAPPED>
{
	#region Construct

	public OVERLAPPED(
ulong Internal,
ulong InternalHigh,
void* Pointer,
EventHandle hEvent
	)
	{
		this.Internal = Internal;

		this.InternalHigh = InternalHigh;

		this.Pointer = Pointer;

		this.hEvent = hEvent;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public ulong Internal;

	[FieldOffset(8)] public ulong InternalHigh;

	[FieldOffset(16)] public uint Offset;

	[FieldOffset(20)] public uint OffsetHigh;

	[FieldOffset(16)] public void* Pointer;

	[FieldOffset(24)] public EventHandle hEvent;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is OVERLAPPED other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(OVERLAPPED other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(OVERLAPPED a, OVERLAPPED b)
	{
		return
		a.Internal == b.Internal &&

		a.InternalHigh == b.InternalHigh &&

		a.Pointer == b.Pointer &&

		a.hEvent == b.hEvent
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(OVERLAPPED a, OVERLAPPED b)
	{
		return
		!(a.Internal == b.Internal) ||

		!(a.InternalHigh == b.InternalHigh) ||

		!(a.Pointer == b.Pointer) ||

		!(a.hEvent == b.hEvent)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	OVERLAPPED
	{
		Internal: {{Internal}},

		InternalHigh: {{InternalHigh}},

		Offset: {{Offset}},

		OffsetHigh: {{OffsetHigh}},

		Pointer: {{(ulong)Pointer:X16}},

		hEvent: {{hEvent}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Contains the security descriptor for an object and specifies whether the handle retrieved is inheritable.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct SECURITY_ATTRIBUTES :
	IEqualityOperators<SECURITY_ATTRIBUTES, SECURITY_ATTRIBUTES, bool>, IEquatable<SECURITY_ATTRIBUTES>
{
	#region Construct

	public SECURITY_ATTRIBUTES(
uint nLength,
void* lpSecurityDescriptor,
BOOL bInheritHandle
	)
	{
		this.nLength = nLength;

		this.lpSecurityDescriptor = lpSecurityDescriptor;

		this.bInheritHandle = bInheritHandle;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public uint nLength;

	[FieldOffset(8)] public void* lpSecurityDescriptor;

	[FieldOffset(16)] public BOOL bInheritHandle;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is SECURITY_ATTRIBUTES other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(SECURITY_ATTRIBUTES other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(SECURITY_ATTRIBUTES a, SECURITY_ATTRIBUTES b)
	{
		return
		a.nLength == b.nLength &&

		a.lpSecurityDescriptor == b.lpSecurityDescriptor &&

		a.bInheritHandle == b.bInheritHandle
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(SECURITY_ATTRIBUTES a, SECURITY_ATTRIBUTES b)
	{
		return
		!(a.nLength == b.nLength) ||

		!(a.lpSecurityDescriptor == b.lpSecurityDescriptor) ||

		!(a.bInheritHandle == b.bInheritHandle)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	SECURITY_ATTRIBUTES
	{
		nLength: {{nLength}},

		lpSecurityDescriptor: {{(ulong)lpSecurityDescriptor:X16}},

		bInheritHandle: {{bInheritHandle}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 56. Abstraction over Win32 BY_HANDLE_FILE_INFORMATION
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 56)]
public unsafe partial struct BY_HANDLE_FILE_INFORMATION :
	IEqualityOperators<BY_HANDLE_FILE_INFORMATION, BY_HANDLE_FILE_INFORMATION, bool>, IEquatable<BY_HANDLE_FILE_INFORMATION>
{
	#region Construct

	public BY_HANDLE_FILE_INFORMATION(
FileAttributes dwFileAttributes,
FILETIME ftCreationTime,
FILETIME ftLastAccessTime,
FILETIME ftLastWriteTime,
uint dwVolumeSerialNumber,
uint nFileSizeHigh,
uint nFileSizeLow,
uint nNumberOfLinks,
uint nFileIndexHigh,
uint nFileIndexLow
	)
	{
		this.dwFileAttributes = dwFileAttributes;

		this.ftCreationTime = ftCreationTime;

		this.ftLastAccessTime = ftLastAccessTime;

		this.ftLastWriteTime = ftLastWriteTime;

		this.dwVolumeSerialNumber = dwVolumeSerialNumber;

		this.nFileSizeHigh = nFileSizeHigh;

		this.nFileSizeLow = nFileSizeLow;

		this.nNumberOfLinks = nNumberOfLinks;

		this.nFileIndexHigh = nFileIndexHigh;

		this.nFileIndexLow = nFileIndexLow;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public FileAttributes dwFileAttributes;

	[FieldOffset(8)] public FILETIME ftCreationTime;

	[FieldOffset(16)] public FILETIME ftLastAccessTime;

	[FieldOffset(24)] public FILETIME ftLastWriteTime;

	[FieldOffset(32)] public uint dwVolumeSerialNumber;

	[FieldOffset(36)] public uint nFileSizeHigh;

	[FieldOffset(40)] public uint nFileSizeLow;

	[FieldOffset(44)] public uint nNumberOfLinks;

	[FieldOffset(48)] public uint nFileIndexHigh;

	[FieldOffset(52)] public uint nFileIndexLow;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is BY_HANDLE_FILE_INFORMATION other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(BY_HANDLE_FILE_INFORMATION other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(BY_HANDLE_FILE_INFORMATION a, BY_HANDLE_FILE_INFORMATION b)
	{
		return
		a.dwFileAttributes == b.dwFileAttributes &&

		a.ftCreationTime == b.ftCreationTime &&

		a.ftLastAccessTime == b.ftLastAccessTime &&

		a.ftLastWriteTime == b.ftLastWriteTime &&

		a.dwVolumeSerialNumber == b.dwVolumeSerialNumber &&

		a.nFileSizeHigh == b.nFileSizeHigh &&

		a.nFileSizeLow == b.nFileSizeLow &&

		a.nNumberOfLinks == b.nNumberOfLinks &&

		a.nFileIndexHigh == b.nFileIndexHigh &&

		a.nFileIndexLow == b.nFileIndexLow
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(BY_HANDLE_FILE_INFORMATION a, BY_HANDLE_FILE_INFORMATION b)
	{
		return
		!(a.dwFileAttributes == b.dwFileAttributes) ||

		!(a.ftCreationTime == b.ftCreationTime) ||

		!(a.ftLastAccessTime == b.ftLastAccessTime) ||

		!(a.ftLastWriteTime == b.ftLastWriteTime) ||

		!(a.dwVolumeSerialNumber == b.dwVolumeSerialNumber) ||

		!(a.nFileSizeHigh == b.nFileSizeHigh) ||

		!(a.nFileSizeLow == b.nFileSizeLow) ||

		!(a.nNumberOfLinks == b.nNumberOfLinks) ||

		!(a.nFileIndexHigh == b.nFileIndexHigh) ||

		!(a.nFileIndexLow == b.nFileIndexLow)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	BY_HANDLE_FILE_INFORMATION
	{
		dwFileAttributes: {{dwFileAttributes}},

		ftCreationTime: {{ftCreationTime}},

		ftLastAccessTime: {{ftLastAccessTime}},

		ftLastWriteTime: {{ftLastWriteTime}},

		dwVolumeSerialNumber: {{dwVolumeSerialNumber}},

		nFileSizeHigh: {{nFileSizeHigh}},

		nFileSizeLow: {{nFileSizeLow}},

		nNumberOfLinks: {{nNumberOfLinks}},

		nFileIndexHigh: {{nFileIndexHigh}},

		nFileIndexLow: {{nFileIndexLow}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Contains information about a newly created process and its primary thread.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct PROCESS_INFORMATION :
	IEqualityOperators<PROCESS_INFORMATION, PROCESS_INFORMATION, bool>, IEquatable<PROCESS_INFORMATION>
{
	#region Construct

	public PROCESS_INFORMATION(
ProcessHandle hProcess,
ThreadHandle hThread,
uint dwProcessId,
uint dwThreadId
	)
	{
		this.hProcess = hProcess;

		this.hThread = hThread;

		this.dwProcessId = dwProcessId;

		this.dwThreadId = dwThreadId;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public ProcessHandle hProcess;

	[FieldOffset(8)] public ThreadHandle hThread;

	[FieldOffset(16)] public uint dwProcessId;

	[FieldOffset(20)] public uint dwThreadId;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PROCESS_INFORMATION other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(PROCESS_INFORMATION other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(PROCESS_INFORMATION a, PROCESS_INFORMATION b)
	{
		return
		a.hProcess == b.hProcess &&

		a.hThread == b.hThread &&

		a.dwProcessId == b.dwProcessId &&

		a.dwThreadId == b.dwThreadId
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(PROCESS_INFORMATION a, PROCESS_INFORMATION b)
	{
		return
		!(a.hProcess == b.hProcess) ||

		!(a.hThread == b.hThread) ||

		!(a.dwProcessId == b.dwProcessId) ||

		!(a.dwThreadId == b.dwThreadId)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	PROCESS_INFORMATION
	{
		hProcess: {{hProcess}},

		hThread: {{hThread}},

		dwProcessId: {{dwProcessId}},

		dwThreadId: {{dwThreadId}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Contains information about a range of pages in the virtual address space of a process.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 48)]
public unsafe partial struct MEMORY_BASIC_INFORMATION :
	IEqualityOperators<MEMORY_BASIC_INFORMATION, MEMORY_BASIC_INFORMATION, bool>, IEquatable<MEMORY_BASIC_INFORMATION>
{
	#region Construct

	public MEMORY_BASIC_INFORMATION(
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
	public readonly override bool Equals(object? obj) => obj is MEMORY_BASIC_INFORMATION other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(MEMORY_BASIC_INFORMATION other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(MEMORY_BASIC_INFORMATION a, MEMORY_BASIC_INFORMATION b)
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
	public static bool operator !=(MEMORY_BASIC_INFORMATION a, MEMORY_BASIC_INFORMATION b)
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
	MEMORY_BASIC_INFORMATION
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
/// Defines a critical section object used for intra-process thread synchronization.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct CRITICAL_SECTION :
	IEqualityOperators<CRITICAL_SECTION, CRITICAL_SECTION, bool>, IEquatable<CRITICAL_SECTION>
{
	#region Construct

	public CRITICAL_SECTION(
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
	public readonly override bool Equals(object? obj) => obj is CRITICAL_SECTION other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(CRITICAL_SECTION other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(CRITICAL_SECTION a, CRITICAL_SECTION b)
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
	public static bool operator !=(CRITICAL_SECTION a, CRITICAL_SECTION b)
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
	CRITICAL_SECTION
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


