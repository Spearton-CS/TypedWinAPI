namespace TypedWinAPI.Kernel32;

partial struct StorageHotplugInfo
{
    public StorageHotplugInfo() => Size = 8;
    public StorageHotplugInfo(Bool1 mediaRemovable, Bool1 mediaHotplug, Bool1 deviceHotplug, Bool1 writeCacheEnableOverride)
    {
        MediaRemovable = mediaRemovable;
        MediaHotplug = mediaHotplug;
        DeviceHotplug = deviceHotplug;
        WriteCacheEnableOverride = writeCacheEnableOverride;
    }
}