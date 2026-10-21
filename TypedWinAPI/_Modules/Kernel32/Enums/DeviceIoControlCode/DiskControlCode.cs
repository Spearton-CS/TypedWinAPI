namespace TypedWinAPI.Kernel32;

/// <summary>
/// Control codes for disk devices (IOCTL_DISK_*).
/// </summary>
public enum DiskControlCode : uint
{
    /// <summary> Retrieves information about the physical disk's geometry. </summary>
    GetDriveGeometry = 0x00070000,
    /// <summary> Retrieves information about the partition. </summary>
    GetPartitionInfo = 0x00070004,
    /// <summary> Sets the partition type. </summary>
    SetPartitionInfo = 0x0007C008,
    /// <summary> Retrieves information about all partitions on a disk. </summary>
    GetDriveLayout = 0x0007000C,
    /// <summary> Partitions a disk as specified by drive layout and partition information data. </summary>
    SetDriveLayout = 0x0007C010,
    /// <summary> Verifies a specified extent on a disk. </summary>
    Verify = 0x00070014,
    /// <summary> Formats a specified set of contiguous tracks on a disk. </summary>
    FormatTracks = 0x0007C018,
    /// <summary> Reassigns a disk's bad blocks to good spare blocks. </summary>
    ReassignBlocks = 0x0007C01C,
    /// <summary> Retrieves performance information. </summary>
    Performance = 0x00070020,
    /// <summary> Determines whether the specified disk is writable. </summary>
    IsWritable = 0x00070024,
    /// <summary> Logs a disk operation. </summary>
    Logging = 0x00070028,
    /// <summary> Formats contiguous tracks with special parameters. </summary>
    FormatTracksEx = 0x0007C02C,
    /// <summary> Retrieves information about the physical disk's geometry and size. </summary>
    GetDriveGeometryEx = 0x000700A0,
    /// <summary> Invalidates cached partition table and re-enumerates the device. </summary>
    UpdateProperties = 0x00070140,
    /// <summary> Retrieves extended information about the partition. </summary>
    GetPartitionInfoEx = 0x00070048,
    /// <summary> Sets extended partition information. </summary>
    SetPartitionInfoEx = 0x0007C04C,
    /// <summary> Retrieves extended information about all partitions on a disk. </summary>
    GetDriveLayoutEx = 0x00070114,
    /// <summary> Partitions a disk using extended layouts (GPT/MBR). </summary>
    SetDriveLayoutEx = 0x0007C118,
    /// <summary> Creates a virtual disk on physical media. </summary>
    CreateDisk = 0x0007C058,
    /// <summary> Retrieves length information for the specified disk, volume, or partition. </summary>
    GetLengthInfo = 0x0007405C
}