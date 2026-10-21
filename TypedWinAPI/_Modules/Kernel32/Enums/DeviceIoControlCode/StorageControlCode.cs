namespace TypedWinAPI.Kernel32;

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