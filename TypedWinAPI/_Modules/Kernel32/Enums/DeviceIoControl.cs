namespace TypedWinAPI.Kernel32;

/// <summary>
/// Defines the required access rights to issue a control code (WinAPI: FILE_*_ACCESS).
/// </summary>
[Flags]
public enum DeviceAccess : byte
{
    /// <summary> Request any access. WinAPI: FILE_ANY_ACCESS </summary>
    Any = 0,
    /// <summary> Read access. WinAPI: FILE_READ_ACCESS </summary>
    Read = 1,
    /// <summary> Write access. WinAPI: FILE_WRITE_ACCESS </summary>
    Write = 2,
    /// <summary> Read and write access. WinAPI: FILE_READ_ACCESS | FILE_WRITE_ACCESS </summary>
    ReadWrite = Read | Write
}

/// <summary>
/// Defines how data is passed between the application and the driver (WinAPI: METHOD_*).
/// </summary>
public enum IoControlMethod : byte
{
    /// <summary> Input and output buffers are both buffered. WinAPI: METHOD_BUFFERED </summary>
    Buffered = 0,
    /// <summary> Input buffer is buffered, output buffer is mapped directly for reading. WinAPI: METHOD_IN_DIRECT </summary>
    InDirect = 1,
    /// <summary> Input buffer is buffered, output buffer is mapped directly for writing. WinAPI: METHOD_OUT_DIRECT </summary>
    OutDirect = 2,
    /// <summary> Neither buffered nor direct. WinAPI: METHOD_NEITHER </summary>
    Neither = 3
}

/// <summary>
/// Volume dirty flags returned by FSCTL_IS_VOLUME_DIRTY (WinAPI: VOLUME_*).
/// </summary>
[Flags]
public enum VolumeDirtyFlags : uint
{
    None = 0,
    /// <summary> The volume is dirty and requires Chkdsk. WinAPI: VOLUME_IS_DIRTY </summary>
    IsDirty = 0x01,
    /// <summary> An upgrade is scheduled for this volume. WinAPI: VOLUME_UPGRADE_SCHEDULED </summary>
    UpgradeScheduled = 0x02,
    /// <summary> A session is currently open on the volume. WinAPI: VOLUME_SESSION_OPEN </summary>
    SessionOpen = 0x04
}

/// <summary>
/// Common legacy VGA/SVGA mode indices for video miniports.
/// </summary>
public enum VideoDisplayMode : uint
{
    Vga640x480x16 = 0x00,
    Vga640x480x256 = 0x01,
    Vga800x600x16 = 0x02,
    Vga800x600x256 = 0x03,
    Vga1024x768x16 = 0x04,
    Vga1024x768x256 = 0x05,
    HiColor800x600x16Bit = 0x10,
    TrueColor1024x768x32Bit = 0x20
}

/// <summary>
/// Control codes for video drivers (WinAPI: IOCTL_VIDEO_*).
/// </summary>
public enum VideoControlCode : uint
{
    /// <summary> WinAPI: IOCTL_VIDEO_QUERY_NUM_AVAIL_MODES </summary>
    QueryNumAvailModes = 0x00230400,
    /// <summary> WinAPI: IOCTL_VIDEO_QUERY_AVAIL_MODES </summary>
    QueryAvailModes = 0x00230404,
    /// <summary> WinAPI: IOCTL_VIDEO_QUERY_CURRENT_MODE </summary>
    QueryCurrentMode = 0x00230408,
    /// <summary> WinAPI: IOCTL_VIDEO_SET_CURRENT_MODE </summary>
    SetCurrentMode = 0x0023040C,
    /// <summary> WinAPI: IOCTL_VIDEO_RESET_DEVICE </summary>
    ResetDevice = 0x00230410,
    /// <summary> WinAPI: IOCTL_VIDEO_SET_PALETTE_REGISTERS </summary>
    SetPaletteRegisters = 0x00230414,
    /// <summary> WinAPI: IOCTL_VIDEO_SET_COLOR_REGISTERS </summary>
    SetColorRegisters = 0x00230418,
    /// <summary> WinAPI: IOCTL_VIDEO_QUERY_SUPPORTED_BRIGHTNESS </summary>
    QuerySupportedBrightness = 0x00230490,
    /// <summary> WinAPI: IOCTL_VIDEO_QUERY_DISPLAY_BRIGHTNESS </summary>
    QueryDisplayBrightness = 0x00230494,
    /// <summary> WinAPI: IOCTL_VIDEO_SET_DISPLAY_BRIGHTNESS </summary>
    SetDisplayBrightness = 0x00230498
}

/// <summary>
/// WinAPI: STORAGE_QUERY_TYPE
/// </summary>
public enum StorageQueryType : uint
{
    /// <summary> WinAPI: PropertyStandardQuery </summary>
    Standard = 0,
    /// <summary> WinAPI: PropertyExistsQuery </summary>
    Exists = 1,
    /// <summary> WinAPI: PropertyMaskQuery </summary>
    Mask = 2,
    /// <summary> WinAPI: PropertyQueryMaxDefined </summary>
    MaxDefined = 3
}

/// <summary>
/// WinAPI: STORAGE_PROPERTY_ID
/// </summary>
public enum StoragePropertyId : uint
{
    /// <summary> WinAPI: StorageDeviceProperty </summary>
    Device = 0,
    /// <summary> WinAPI: StorageAdapterProperty </summary>
    Adapter = 1,
    /// <summary> WinAPI: StorageDeviceIdProperty </summary>
    DeviceId = 2,
    /// <summary> WinAPI: StorageDeviceUniqueIdProperty </summary>
    DeviceUniqueId = 3,
    /// <summary> WinAPI: StorageDeviceWriteCacheProperty </summary>
    DeviceWriteCache = 4,
    /// <summary> WinAPI: StorageMiniportProperty </summary>
    Miniport = 5,
    /// <summary> WinAPI: StorageAccessAlignmentProperty </summary>
    AccessAlignment = 6,
    /// <summary> WinAPI: StorageDeviceSeekPenaltyProperty </summary>
    DeviceSeekPenalty = 7,
    /// <summary> WinAPI: StorageDeviceTrimProperty </summary>
    DeviceTrim = 8,
    /// <summary> WinAPI: StorageDeviceTemperatureProperty </summary>
    DeviceTemperature = 50,
    /// <summary> WinAPI: StorageAdapterTemperatureProperty </summary>
    AdapterTemperature = 51
}

/// <summary>
/// Control codes for storage devices (WinAPI: IOCTL_STORAGE_*).
/// </summary>
public enum StorageControlCode : uint
{
    /// <summary> WinAPI: IOCTL_STORAGE_CHECK_VERIFY2 </summary>
    CheckVerify2 = 0x002D0800,
    /// <summary> WinAPI: IOCTL_STORAGE_CHECK_VERIFY </summary>
    CheckVerify = 0x002D4800,
    /// <summary> WinAPI: IOCTL_STORAGE_MEDIA_REMOVAL </summary>
    MediaRemoval = 0x002D4804,
    /// <summary> WinAPI: IOCTL_STORAGE_EJECT_MEDIA </summary>
    EjectMedia = 0x002D4808,
    /// <summary> WinAPI: IOCTL_STORAGE_LOAD_MEDIA </summary>
    LoadMedia = 0x002D480C,
    /// <summary> WinAPI: IOCTL_STORAGE_RESERVE </summary>
    Reserve = 0x002D4810,
    /// <summary> WinAPI: IOCTL_STORAGE_RELEASE </summary>
    Release = 0x002D4814,
    /// <summary> WinAPI: IOCTL_STORAGE_GET_MEDIA_SERIAL_NUMBER </summary>
    GetMediaSerialNumber = 0x002D0C10,
    /// <summary> WinAPI: IOCTL_STORAGE_GET_HOTPLUG_INFO </summary>
    GetHotplugInfo = 0x002D0C14,
    /// <summary> WinAPI: IOCTL_STORAGE_SET_HOTPLUG_INFO </summary>
    SetHotplugInfo = 0x002DCC18,
    /// <summary> WinAPI: IOCTL_STORAGE_GET_DEVICE_NUMBER </summary>
    GetDeviceNumber = 0x002D1080,
    /// <summary> WinAPI: IOCTL_STORAGE_PREDICT_FAILURE </summary>
    PredictFailure = 0x002D1100,
    /// <summary> WinAPI: IOCTL_STORAGE_QUERY_PROPERTY </summary>
    QueryProperty = 0x002D1400,
    /// <summary> WinAPI: IOCTL_STORAGE_MANAGE_DATA_SET_ATTRIBUTES </summary>
    ManageDataSetAttributes = 0x002D9404
}

/// <summary>
/// Control codes for Mount Manager operations (WinAPI: IOCTL_MOUNTMGR_*).
/// </summary>
public enum MountMgrControlCode : uint
{
    /// <summary> WinAPI: IOCTL_MOUNTMGR_CREATE_POINT </summary>
    CreatePoint = 0x006DC000,
    /// <summary> WinAPI: IOCTL_MOUNTMGR_DELETE_POINTS </summary>
    DeletePoints = 0x006DC004,
    /// <summary> WinAPI: IOCTL_MOUNTMGR_QUERY_POINTS </summary>
    QueryPoints = 0x006D0008,
    /// <summary> WinAPI: IOCTL_MOUNTMGR_DELETE_POINTS_DBONLY </summary>
    DeletePointsDbOnly = 0x006DC00C,
    /// <summary> WinAPI: IOCTL_MOUNTMGR_NEXT_DRIVE_LETTER </summary>
    NextDriveLetter = 0x006DC010,
    /// <summary> WinAPI: IOCTL_MOUNTMGR_AUTO_DL_ASSIGNMENTS </summary>
    AutoDriveLetterAssignments = 0x006DC014,
    /// <summary> WinAPI: IOCTL_MOUNTMGR_QUERY_DOS_VOLUME_PATH </summary>
    QueryDosVolumePath = 0x006D0030,
    /// <summary> WinAPI: IOCTL_MOUNTMGR_QUERY_DOS_VOLUME_PATHS </summary>
    QueryDosVolumePaths = 0x006D0034,
    /// <summary> WinAPI: IOCTL_MOUNTMGR_QUERY_AUTO_MOUNT </summary>
    QueryAutoMount = 0x006D003C,
    /// <summary> WinAPI: IOCTL_MOUNTMGR_SET_AUTO_MOUNT </summary>
    SetAutoMount = 0x006DC040
}

/// <summary>
/// WinAPI: MEDIA_TYPE
/// </summary>
public enum MediaType : int
{
    Unknown = 0x00,
    F5_1Pt2_512 = 0x01,
    F3_1Pt44_512 = 0x02,
    F3_2Pt88_512 = 0x03,
    F3_20Pt8_512 = 0x04,
    F3_720_512 = 0x05,
    F5_360_512 = 0x06,
    F5_320_512 = 0x07,
    F5_320_1024 = 0x08,
    F5_180_512 = 0x09,
    F5_160_512 = 0x0A,
    /// <summary> Removable media other than floppy (USB, etc.). </summary>
    RemovableMedia = 0x0B,
    /// <summary> Fixed hard disk media (HDD/SSD). </summary>
    FixedMedia = 0x0C,
    F3_120M_512 = 0x0D,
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

/// <summary>
/// Reparse point tags (WinAPI: IO_REPARSE_TAG_*).
/// </summary>
public enum FsReparseTag : uint
{
    None = 0x00000000,
    /// <summary> WinAPI: IO_REPARSE_TAG_MOUNT_POINT </summary>
    MountPoint = 0xA0000003,
    /// <summary> WinAPI: IO_REPARSE_TAG_WIM </summary>
    Wim = 0x80000008,
    /// <summary> WinAPI: IO_REPARSE_TAG_SYMLINK </summary>
    SymbolicLink = 0xA000000C,
    /// <summary> WinAPI: IO_REPARSE_TAG_DEDUP </summary>
    Deduplication = 0x80000013,
    /// <summary> WinAPI: IO_REPARSE_TAG_CLOUD </summary>
    Cloud = 0x9000001A,
    /// <summary> WinAPI: IO_REPARSE_TAG_APPEXECLINK </summary>
    AppExecLink = 0x8000001B,
    /// <summary> WinAPI: IO_REPARSE_TAG_LX_SYMLINK </summary>
    LxSymlink = 0xA000001D,
    /// <summary> WinAPI: IO_REPARSE_TAG_ONEDRIVE </summary>
    OneDrive = 0x80000021,
    /// <summary> WinAPI: IO_REPARSE_TAG_AF_UNIX </summary>
    AfUnix = 0x80000023
}

/// <summary>
/// Control codes for file system operations (WinAPI: FSCTL_*).
/// </summary>
public enum FsControlCode : uint
{
    /// <summary> WinAPI: FSCTL_LOCK_VOLUME </summary>
    LockVolume = 0x00090018,
    /// <summary> WinAPI: FSCTL_UNLOCK_VOLUME </summary>
    UnlockVolume = 0x0009001C,
    /// <summary> WinAPI: FSCTL_DISMOUNT_VOLUME </summary>
    DismountVolume = 0x00090020,
    /// <summary> WinAPI: FSCTL_IS_VOLUME_MOUNTED </summary>
    IsVolumeMounted = 0x00090028,
    /// <summary> WinAPI: FSCTL_SET_COMPRESSION </summary>
    SetCompression = 0x0009C040,
    /// <summary> WinAPI: FSCTL_GET_NTFS_VOLUME_DATA </summary>
    GetVolumeData = 0x00090064,
    /// <summary> WinAPI: FSCTL_GET_VOLUME_BITMAP </summary>
    GetVolumeBitmap = 0x0009006F,
    /// <summary> WinAPI: FSCTL_GET_RETRIEVAL_POINTERS </summary>
    GetRetrievalPointers = 0x00090073,
    /// <summary> WinAPI: FSCTL_MOVE_FILE </summary>
    MoveFile = 0x00090074,
    /// <summary> WinAPI: FSCTL_IS_VOLUME_DIRTY </summary>
    IsVolumeDirty = 0x00090078,
    /// <summary> WinAPI: FSCTL_ALLOW_EXTENDED_DASD_IO </summary>
    AllowExtendedDasdIo = 0x00090083,
    /// <summary> WinAPI: FSCTL_SET_REPARSE_POINT </summary>
    SetReparsePoint = 0x000900A4,
    /// <summary> WinAPI: FSCTL_GET_REPARSE_POINT </summary>
    GetReparsePoint = 0x000900A8,
    /// <summary> WinAPI: FSCTL_DELETE_REPARSE_POINT </summary>
    DeleteReparsePoint = 0x000900AC,
    /// <summary> WinAPI: FSCTL_READ_USN_JOURNAL </summary>
    ReadUsnJournal = 0x000900BB,
    /// <summary> WinAPI: FSCTL_SET_SPARSE </summary>
    SetSparse = 0x000900C4,
    /// <summary> WinAPI: FSCTL_SET_ZERO_DATA </summary>
    SetZeroData = 0x000980C8,
    /// <summary> WinAPI: FSCTL_QUERY_ALLOCATED_RANGES </summary>
    QueryAllocatedRanges = 0x000940CF,
    /// <summary> WinAPI: FSCTL_SET_ENCRYPTION </summary>
    SetEncryption = 0x000900D7,
    /// <summary> WinAPI: FSCTL_CREATE_USN_JOURNAL </summary>
    CreateUsnJournal = 0x000900E7,
    /// <summary> WinAPI: FSCTL_QUERY_USN_JOURNAL </summary>
    QueryUsnJournal = 0x000900F4
}

/// <summary>
/// Control codes for disk devices (WinAPI: IOCTL_DISK_*).
/// </summary>
public enum DiskControlCode : uint
{
    /// <summary> WinAPI: IOCTL_DISK_GET_DRIVE_GEOMETRY </summary>
    GetDriveGeometry = 0x00070000,
    /// <summary> WinAPI: IOCTL_DISK_GET_PARTITION_INFO </summary>
    GetPartitionInfo = 0x00074004,
    /// <summary> WinAPI: IOCTL_DISK_SET_PARTITION_INFO </summary>
    SetPartitionInfo = 0x0007C008,
    /// <summary> WinAPI: IOCTL_DISK_GET_DRIVE_LAYOUT </summary>
    GetDriveLayout = 0x0007400C,
    /// <summary> WinAPI: IOCTL_DISK_SET_DRIVE_LAYOUT </summary>
    SetDriveLayout = 0x0007C010,
    /// <summary> WinAPI: IOCTL_DISK_VERIFY </summary>
    Verify = 0x00070014,
    /// <summary> WinAPI: IOCTL_DISK_FORMAT_TRACKS </summary>
    FormatTracks = 0x0007C018,
    /// <summary> WinAPI: IOCTL_DISK_REASSIGN_BLOCKS </summary>
    ReassignBlocks = 0x0007C01C,
    /// <summary> WinAPI: IOCTL_DISK_PERFORMANCE </summary>
    Performance = 0x00070020,
    /// <summary> WinAPI: IOCTL_DISK_IS_WRITABLE </summary>
    IsWritable = 0x00070024,
    /// <summary> WinAPI: IOCTL_DISK_LOGGING </summary>
    Logging = 0x00070028,
    /// <summary> WinAPI: IOCTL_DISK_FORMAT_TRACKS_EX </summary>
    FormatTracksEx = 0x0007C02C,
    /// <summary> WinAPI: IOCTL_DISK_GET_PARTITION_INFO_EX </summary>
    GetPartitionInfoEx = 0x00070048,
    /// <summary> WinAPI: IOCTL_DISK_SET_PARTITION_INFO_EX </summary>
    SetPartitionInfoEx = 0x0007C04C,
    /// <summary> WinAPI: IOCTL_DISK_GET_DRIVE_LAYOUT_EX </summary>
    GetDriveLayoutEx = 0x00070050,
    /// <summary> WinAPI: IOCTL_DISK_SET_DRIVE_LAYOUT_EX </summary>
    SetDriveLayoutEx = 0x0007C054,
    /// <summary> WinAPI: IOCTL_DISK_CREATE_DISK </summary>
    CreateDisk = 0x0007C058,
    /// <summary> WinAPI: IOCTL_DISK_GET_LENGTH_INFO </summary>
    GetLengthInfo = 0x0007405C,
    /// <summary> WinAPI: IOCTL_DISK_GET_DRIVE_GEOMETRY_EX </summary>
    GetDriveGeometryEx = 0x000700A0,
    /// <summary> WinAPI: IOCTL_DISK_UPDATE_PROPERTIES </summary>
    UpdateProperties = 0x00070140
}

/// <summary>
/// Identifies the type of device for which the control code is intended (WinAPI: FILE_DEVICE_*).
/// </summary>
public enum DeviceType : uint
{
    Beep = 0x0001,
    CdRom = 0x0002,
    CdRomFileSystem = 0x0003,
    Controller = 0x0004,
    Datalink = 0x0005,
    Dfs = 0x0006,
    Disk = 0x0007,
    DiskFileSystem = 0x0008,
    FileSystem = 0x0009,
    InportPort = 0x000A,
    Keyboard = 0x000B,
    Mailslot = 0x000C,
    MidiIn = 0x000D,
    MidiOut = 0x000E,
    Mouse = 0x000F,
    MultiUncProvider = 0x0010,
    NamedPipe = 0x0011,
    Network = 0x0012,
    NetworkBrowser = 0x0013,
    NetworkFileSystem = 0x0014,
    NullDevice = 0x0015,
    ParallelPort = 0x0016,
    PhysicalNetcard = 0x0017,
    Printer = 0x0018,
    Scanner = 0x0019,
    SerialMousePort = 0x001A,
    SerialPort = 0x001B,
    Screen = 0x001C,
    Sound = 0x001D,
    Streams = 0x001E,
    Tape = 0x001F,
    TapeFileSystem = 0x0020,
    Transport = 0x0021,
    Unknown = 0x0022,
    Video = 0x0023,
    VirtualDisk = 0x0024,
    WaveIn = 0x0025,
    WaveOut = 0x0026,
    Port8042 = 0x0027,
    NetworkRedirector = 0x0028,
    Battery = 0x0029,
    BusExtender = 0x002A,
    Modem = 0x002B,
    Vdm = 0x002C,
    MassStorage = 0x002D,
    Smb = 0x002E,
    Ks = 0x002F,
    Changer = 0x0030,
    Smartcard = 0x0031,
    Acpi = 0x0032,
    Dvd = 0x0033,
    FullscreenVideo = 0x0034,
    DfsFileSystem = 0x0035,
    DfsVolume = 0x0036,
    Serenum = 0x0037,
    TermSrv = 0x0038,
    Ksec = 0x0039,
    Fips = 0x003A,
    Infiniband = 0x003B,
    VmBus = 0x003E,
    CryptProvider = 0x003F,
    Wpd = 0x0040,
    Bluetooth = 0x0041,
    MtComposite = 0x0042,
    MtTransport = 0x0043,
    Biometric = 0x0044,
    Pmi = 0x0045,
    Ehci = 0x0046,
    DevApi = 0x0047,
    Gpio = 0x0048,
    UsbEx = 0x0049,
    Console = 0x0050,
    Nfp = 0x0051,
    SysEnv = 0x0052,
    VirtualBlock = 0x0053,
    PointOfService = 0x0054,
    StorageReplication = 0x0055,
    TrustEnv = 0x0056,
    Ucm = 0x0057,
    UcmTcpci = 0x0058,
    PersistentMemory = 0x0059,
    Nvdimm = 0x005A,
    Holographic = 0x005B,
    Sdfx = 0x005C,
    UcmUcsi = 0x005D
}

/// <summary>
/// Video mode attribute flags (WinAPI: VIDEO_MODE_*).
/// </summary>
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

/// <summary>
/// GPT partition attribute flags (WinAPI: GPT_ATTRIBUTE_* / GPT_BASIC_DATA_ATTRIBUTE_*).
/// </summary>
[Flags]
public enum PartitionAttributes : ulong
{
    None = 0x0000000000000000,
    /// <summary> WinAPI: GPT_ATTRIBUTE_PLATFORM_REQUIRED </summary>
    GptPlatformRequired = 0x0000000000000001,
    /// <summary> WinAPI: GPT_ATTRIBUTE_NO_BLOCK_IO_PROTOCOL </summary>
    GptNoBlockIoProtocol = 0x0000000000000002,
    /// <summary> WinAPI: GPT_ATTRIBUTE_LEGACY_BIOS_BOOTABLE </summary>
    GptLegacyBiosBootable = 0x0000000000000004,
    /// <summary> WinAPI: GPT_BASIC_DATA_ATTRIBUTE_OFFLINE </summary>
    GptOffline = 0x0800000000000000,
    /// <summary> WinAPI: GPT_BASIC_DATA_ATTRIBUTE_READ_ONLY </summary>
    GptReadOnly = 0x1000000000000000,
    /// <summary> WinAPI: GPT_BASIC_DATA_ATTRIBUTE_SHADOW_COPY </summary>
    GptShadowCopy = 0x2000000000000000,
    /// <summary> WinAPI: GPT_BASIC_DATA_ATTRIBUTE_HIDDEN </summary>
    GptHidden = 0x4000000000000000,
    /// <summary> WinAPI: GPT_BASIC_DATA_ATTRIBUTE_NO_DRIVE_LETTER </summary>
    GptNoDriveLetter = 0x8000000000000000
}

/// <summary>
/// Identifies the MBR partition type (WinAPI: PARTITION_*).
/// </summary>
public enum PartitionType : byte
{
    Unused = 0x00,
    Fat12 = 0x01,
    Xenix1 = 0x02,
    Xenix2 = 0x03,
    Fat16 = 0x04,
    Extended = 0x05,
    Huge = 0x06,
    /// <summary> NTFS / exFAT / HPFS. WinAPI: PARTITION_IFS </summary>
    Ifs = 0x07,
    Os2BootManager = 0x0A,
    Fat32 = 0x0B,
    Fat32XInt13 = 0x0C,
    XInt13 = 0x0E,
    XInt13Extended = 0x0F,
    Prep = 0x41,
    /// <summary> Dynamic disk. WinAPI: PARTITION_LDM </summary>
    Ldm = 0x42,
    Unix = 0x63,
    Ntft = 0x80,
    LinuxSwap = 0x82,
    LinuxNative = 0x83,
    Hibernation = 0x84,
    LinuxExtended = 0x85,
    FreeBsd = 0xA5,
    OpenBsd = 0xA6,
    NetBsd = 0xA9,
    AppleSmc = 0xAB,
    MacOsX = 0xAF,
    Solaris = 0xBF,
    BeOs = 0xEB,
    GptProtective = 0xEE,
    EfiSystem = 0xEF
}

/// <summary>
/// WinAPI: PARTITION_STYLE
/// </summary>
public enum PartitionStyle : uint
{
    Mbr = 0,
    Gpt = 1,
    Raw = 2
}