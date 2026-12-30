namespace TypedWinAPI.Kernel32;

partial struct StorageHotplugInfo
{
    public StorageHotplugInfo() => Size = 8;
    public StorageHotplugInfo(Bool8 mediaRemovable, Bool8 mediaHotplug, Bool8 deviceHotplug, Bool8 writeCacheEnableOverride)
    {
        MediaRemovable = mediaRemovable;
        MediaHotplug = mediaHotplug;
        DeviceHotplug = deviceHotplug;
        WriteCacheEnableOverride = writeCacheEnableOverride;
    }
}