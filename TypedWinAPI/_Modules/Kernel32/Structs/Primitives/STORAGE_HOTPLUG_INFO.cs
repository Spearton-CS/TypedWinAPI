namespace TypedWinAPI.Kernel32;

partial struct STORAGE_HOTPLUG_INFO
{
    public STORAGE_HOTPLUG_INFO() => Size = 8;
    public STORAGE_HOTPLUG_INFO(Bool8 mediaRemovable, Bool8 mediaHotplug, Bool8 deviceHotplug, Bool8 writeCacheEnableOverride)
    {
        MediaRemovable = mediaRemovable;
        MediaHotplug = mediaHotplug;
        DeviceHotplug = deviceHotplug;
        WriteCacheEnableOverride = writeCacheEnableOverride;
    }
}