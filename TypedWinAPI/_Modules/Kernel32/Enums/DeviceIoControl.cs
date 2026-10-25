namespace TypedWinAPI.Kernel32;

/// <summary>
/// Defines the required access rights to issue the control code.
/// </summary>
[Flags]
public enum DeviceAccess : byte
{
    /// <summary> Request all access. </summary>
    Any = 0,
    /// <summary> Read access. </summary>
    Read = 1,
    /// <summary> Write access. </summary>
    Write = 2
}

[Flags]
public enum VolumeDirtyFlags : uint
{
    None = 0,
    /// <summary>The volume is dirty and requires a Chkdsk.</summary>
    IsDirty = 0x01,
    /// <summary>An upgrade is scheduled for this volume.</summary>
    UpgradeScheduled = 0x02
}

public enum VideoDisplayMode : uint
{
    // VGA/SVGA Standardized indices
    ModeVga640x480x16 = 0x00,
    ModeVga640x480x256 = 0x01,
    ModeVga800x600x16 = 0x02,
    ModeVga800x600x256 = 0x03,
    ModeVga1024x768x16 = 0x04,
    ModeVga1024x768x256 = 0x05,

    // Extended modes often found in legacy miniports
    ModeHiColor800x600x16bit = 0x10,
    ModeTrueColor1024x768x32bit = 0x20
}

/// <summary>
/// Control codes for video drivers (IOCTL_VIDEO_*).
/// </summary>
public enum VideoControlCode : uint
{
    /// <summary> Sets the display mode of the video adapter. </summary>
    SetDisplayMode = 0x00230414,
    /// <summary> Queries the current display parameters of the video adapter. </summary>
    QueryDisplayParameters = 0x00230460,
    /// <summary> Retrieves the number of available video modes. </summary>
    QueryNumAvailModes = 0x00230400,
    /// <summary> Retrieves information about all available video modes. </summary>
    QueryAvailModes = 0x00230404,
    /// <summary> Retrieves the current display mode. </summary>
    QueryCurrentMode = 0x0023040C,
    /// <summary> Resets the device to its default state. </summary>
    ResetDevice = 0x00230410
}

public enum StorageQueryType : uint
{
    PropertyStandardQuery = 0,
    PropertyExistsQuery = 1,
    PropertyMaskQuery = 2,
    PropertyQueryMaxDefined = 3
}

public enum StoragePropertyId : uint
{
    StorageDeviceProperty = 0,
    StorageAdapterProperty = 1,
    StorageDeviceIdProperty = 2,
    StorageDeviceUniqueIdProperty = 3,
    StorageDeviceWriteCacheProperty = 4
}

/// <summary>
/// Control codes for storage devices (IOCTL_STORAGE_*).
/// </summary>
public enum StorageControlCode : uint
{
    /// <summary> Determines whether the media has changed on a removable-media device. </summary>
    CheckVerify = 0x002D4800,
    /// <summary> Causes the device to eject the media. </summary>
    EjectMedia = 0x002D4808,
    /// <summary> Loads media into a device. </summary>
    LoadMedia = 0x002D480C,
    /// <summary> Reserves the device for exclusive access. </summary>
    Reserve = 0x002D4810,
    /// <summary> Releases a device previously reserved. </summary>
    Release = 0x002D4814,
    /// <summary> Retrieves the physical device number for the device. </summary>
    GetDeviceNumber = 0x002D1080,
    /// <summary> Retrieves the hotplug information for the specified device. </summary>
    GetHotplugInfo = 0x002D0C14,
    /// <summary> Queries properties of a storage device or adapter. </summary>
    QueryProperty = 0x002D1400,
    /// <summary> Transmits data set management (DSM) actions to the storage device (e.g., TRIM). </summary>
    ManageDataSetAttributes = 0x002D9404,
    /// <summary> Predicts whether a device is currently failing. </summary>
    PredictFailure = 0x002D1100
}

/// <summary>
/// Control codes for Mount Manager operations (IOCTL_MOUNTMGR_*).
/// </summary>
public enum MountMgrControlCode : uint
{
    /// <summary> Creates a new point for the specified volume. </summary>
    CreatePoint = 0x006D0000,
    /// <summary> Deletes a specific point for a volume. </summary>
    DeletePoint = 0x006D0004,
    /// <summary> Queries mount points for a volume. </summary>
    QueryPoints = 0x006D0008,
    /// <summary> Deletes points without sending notifications. </summary>
    DeletePointsDbOnly = 0x006D000C,
    /// <summary> Identifies the next drive letter that can be used. </summary>
    NextDriveLetter = 0x006D0010,
    /// <summary> Automatically mounts new volumes. </summary>
    AutoMount = 0x006D0014,
    /// <summary> Checks if the automount feature is enabled. </summary>
    QueryAutoMount = 0x006D003C,
    /// <summary> Sets the automount state for the system. </summary>
    SetAutoMount = 0x006D0040
}

/// <summary>
/// Defines how data is passed between the application and the driver.
/// </summary>
public enum Method : byte
{
    /// <summary> Input and output buffers are both buffered. </summary>
    Buffered = 0,
    /// <summary> Input buffer is direct, output is direct. </summary>
    InDirect = 1,
    /// <summary> Output buffer is direct. </summary>
    OutDirect = 2,
    /// <summary> Neither buffered nor direct. </summary>
    Neither = 3
}

public enum MediaType : int
{
    Unknown = 0x00,
    F5_1Pt2_512 = 0x01,      // 5.25", 1.2MB,  512 bytes/sector
    F3_1Pt44_512 = 0x02,     // 3.5",  1.44MB, 512 bytes/sector
    F3_2Pt88_512 = 0x03,     // 3.5",  2.88MB, 512 bytes/sector
    F3_20Pt8_512 = 0x04,     // 3.5",  20.8MB, 512 bytes/sector
    F3_720_512 = 0x05,       // 3.5",  720KB,  512 bytes/sector
    F5_360_512 = 0x06,       // 5.25", 360KB,  512 bytes/sector
    F5_320_512 = 0x07,       // 5.25", 320KB,  512 bytes/sector
    F5_320_1024 = 0x08,      // 5.25", 320KB,  1024 bytes/sector
    F5_180_512 = 0x09,       // 5.25", 180KB,  512 bytes/sector
    F5_160_512 = 0x0A,       // 5.25", 160KB,  512 bytes/sector
    RemovableMedia = 0x0B,   // USB and etc.
    FixedMedia = 0x0C,       // HDD/SSD
    F3_120M_512 = 0x0D,      // 3.5", 120M Floppy
    F3_640_512 = 0x0E,
    F5_640_512 = 0x0F,
    F5_720_512 = 0x10,
    F3_1Pt2_512 = 0x11,
    F3_1Pt23_1024 = 0x12,
    F5_1Pt23_1024 = 0x13,
    F3_128Mb_512 = 0x14,
    F3_230Mb_512 = 0x15,
    F8_256_128 = 0x16,
    F3_200Mb_512 = 0x17,
    F3_240M_512 = 0x18,
    F3_32M_512 = 0x19
}

public enum FsReparseTag : uint
{
    MountPoint = 0xA0000003,
    SymbolicLink = 0xA000000C,
    AppExecLink = 0x8000001B
}

/// <summary>
/// Control codes for file system operations (FSCTL_*).
/// </summary>
public enum FsControlCode : uint
{
    /// <summary> Locks a volume. </summary>
    LockVolume = 0x00090018,
    /// <summary> Unlocks a volume. </summary>
    UnlockVolume = 0x0009001C,
    /// <summary> Dismounts a volume regardless of open handles. </summary>
    DismountVolume = 0x00090020,
    /// <summary> Determines whether the specified volume is mounted. </summary>
    IsVolumeMounted = 0x00090028,
    /// <summary> Determines whether the specified volume is dirty. </summary>
    IsVolumeDirty = 0x00090078,
    /// <summary> Retrieves information about the specified file system volume. </summary>
    GetVolumeData = 0x00090064,
    /// <summary> Retrieves a bitmap of occupied and available clusters on a volume. </summary>
    GetVolumeBitmap = 0x0009006F,
    /// <summary> Retrieves a physical cluster map for a file. </summary>
    GetRetrievalPointers = 0x00090073,
    /// <summary> Moves one or more virtual clusters of a file from one logical cluster to another. </summary>
    MoveFile = 0x00090074,
    /// <summary> Sets the compression state of a file or directory. </summary>
    SetCompression = 0x0009C040,
    /// <summary> Sets the encryption state of a file or directory. </summary>
    SetEncryption = 0x000900D7,
    /// <summary> Marks the specified file as sparse. </summary>
    SetSparse = 0x000900C4,
    /// <summary> Fills a specified range of a file with zeros. </summary>
    SetZeroData = 0x000980C8,
    /// <summary> Scans a file or alternate stream looking for ranges that may contain nonzero data. </summary>
    QueryAllocatedRanges = 0x000940CF,
    /// <summary> Creates an update sequence number (USN) change journal. </summary>
    CreateUsnJournal = 0x000900E7,
    /// <summary> Queries for information about the current update sequence number (USN) change journal. </summary>
    QueryUsnJournal = 0x000900F4,
    /// <summary> Reads the update sequence number (USN) change journal. </summary>
    ReadUsnJournal = 0x000900BB,
    /// <summary> Sets a reparse point on a file or directory. </summary>
    SetReparsePoint = 0x000900A4,
    /// <summary> Retrieves the reparse point data associated with the file or directory. </summary>
    GetReparsePoint = 0x000900A8,
    /// <summary> Deletes a reparse point from the specified file or directory. </summary>
    DeleteReparsePoint = 0x000900AC,
    /// <summary> Signals the file system driver not to perform any I/O boundary checks. </summary>
    AllowExtendedDasdIo = 0x00090083
}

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

/// <summary>
/// Identifies the type of device for which the control code is intended (FILE_DEVICE_*).
/// </summary>
public enum DeviceType : uint
{
    BEEP = 0x0001,
    CD_ROM = 0x0002,
    CD_ROM_FILE_SYSTEM = 0x0003,
    CONTROLLER = 0x0004,
    DATALINK = 0x0005,
    DFS = 0x0006,
    DISK = 0x0007,
    DISK_FILE_SYSTEM = 0x0008,
    FILE_SYSTEM = 0x0009,
    INPORT_PORT = 0x000A,
    KEYBOARD = 0x000B,
    MAILSLOT = 0x000C,
    MIDI_IN = 0x000D,
    MIDI_OUT = 0x000E,
    MOUSE = 0x000F,
    MULTI_UNC_PROVIDER = 0x0010,
    NAMED_PIPE = 0x0011,
    NETWORK = 0x0012,
    NETWORK_BROWSER = 0x0013,
    NETWORK_FILE_SYSTEM = 0x0014,
    NULL_DEVICE = 0x0015,
    PARALLEL_PORT = 0x0016,
    PHYSICAL_NETCARD = 0x0017,
    PRINTER = 0x0018,
    SCANNER = 0x0019,
    SERIAL_MOUSE_PORT = 0x001A,
    SERIAL_PORT = 0x001B,
    SCREEN = 0x001C,
    SOUND = 0x001D,
    STREAMS = 0x001E,
    TAPE = 0x001F,
    TAPE_FILE_SYSTEM = 0x0020,
    TRANSPORT = 0x0021,
    UNKNOWN = 0x0022,
    VIDEO = 0x0023,
    VIRTUAL_DISK = 0x0024,
    WAVE_IN = 0x0025,
    WAVE_OUT = 0x0026,
    PORT_8042 = 0x0027,
    NETWORK_REDIRECTOR = 0x0028,
    BATTERY = 0x0029,
    BUS_EXTENDER = 0x002A,
    MODEM = 0x002B,
    VDM = 0x002C,
    MASS_STORAGE = 0x002D,
    SMB = 0x002E,
    KS = 0x002F,
    CHANGER = 0x0030,
    SMARTCARD = 0x0031,
    ACPI = 0x0032,
    DVD = 0x0033,
    FULLSCREEN_VIDEO = 0x0034,
    DFS_FILE_SYSTEM = 0x0035,
    DFS_VOLUME = 0x0036,
    SERENUM = 0x0037,
    TERMSRV = 0x0038,
    KSEC = 0x0039,
    FIPS = 0x003A,
    INFINIBAND = 0x003B,
    VMBUS = 0x003E,
    CRYPT_PROVIDER = 0x003F,
    WPD = 0x0040,
    BLUETOOTH = 0x0041,
    MT_COMPOSITE = 0x0042,
    MT_TRANSPORT = 0x0043,
    BIOMETRIC = 0x0044,
    PMI = 0x0045,
    EHCI = 0x0046,
    DEVAPI = 0x0047,
    GPIO = 0x0048,
    USBEX = 0x0049,
    CONSOLE = 0x0050,
    NFP = 0x0051,
    SYSENV = 0x0052,
    VIRTUAL_BLOCK = 0x0053,
    POINT_OF_SERVICE = 0x0054,
    STORAGE_REPLICATION = 0x0055,
    TRUST_ENV = 0x0056,
    UCM = 0x0057,
    UCMTCPCI = 0x0058,
    PERSISTENT_MEMORY = 0x0059,
    NVDIMM = 0x005A,
    HOLOGRAPHIC = 0x005B,
    SDFX = 0x005C,
    UCMUCSI = 0x005D
}

[Flags]
public enum VideoModeAttributeFlags : uint
{
    None = 0,
    Color = 0x0001,
    Graphics = 0x0002,
    PaletteDriven = 0x0004,
    ManagedPalette = 0x0008,
    Interlaced = 0x0010,
    MacrovisionCompliant = 0x0020,
    PortraitInitialized = 0x0040
}

[Flags]
public enum PartitionAttributes : ulong
{
    None = 0x0000000000000000,
    GptRequiredPartition = 0x0000000000000001,
    GptNoDriveLetter = 0x8000000000000000,
    GptHidden = 0x4000000000000000,
    GptShadowCopy = 0x2000000000000000,
    GptReadOnly = 0x1000000000000000,
    GptNoBlockIo = 0x0800000000000000
}

/// <summary>
/// Identifies the partition type (PARTITION_... macros).
/// </summary>
public enum PartitionType : byte
{
    ENTRY_UNUSED = 0x00,
    FAT_12 = 0x01,
    XENIX_1 = 0x02,
    XENIX_2 = 0x03,
    FAT_16 = 0x04,
    EXTENDED = 0x05,
    HUGE = 0x06,
    IFS = 0x07,         // NTFS
    OS2BOOTMGR = 0x0A,
    FAT32 = 0x0B,
    FAT32_XINT13 = 0x0C,
    XINT13 = 0x0E,
    XINT13_EXTENDED = 0x0F,
    PREP = 0x41,
    LDM = 0x42,         // Dynamic Disk
    UNIX = 0x63,
    LINUX_SWAP = 0x82,
    LINUX_NATIVE = 0x83,
    LINUX_EXTENDED = 0x85,
    NTFT = 0x80,
    HIBERNATION = 0x84,
    FREEBSD = 0xA5,
    OPENBSD = 0xA6,
    MAC_OS_X = 0xAF,
    APPLESMC = 0xAB,
    NETBSD = 0xA9,
    SOLARIS = 0xBF,
    BEOS = 0xEB,
    GPT = 0xEE,
    EFI = 0xEF
}

public enum PartitionStyle : uint
{
    Mbr = 0,
    Gpt = 1,
    Raw = 2
}