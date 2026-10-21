namespace TypedWinAPI.Kernel32;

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