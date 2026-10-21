namespace TypedWinAPI.Kernel32;

partial struct STORAGE_HOTPLUG_INFO
{
    public STORAGE_HOTPLUG_INFO() => Size = 8;
    public STORAGE_HOTPLUG_INFO(BOOLEAN mediaRemovable, BOOLEAN mediaHotplug, BOOLEAN deviceHotplug, BOOLEAN writeCacheEnableOverride)
    {
        MediaRemovable = mediaRemovable;
        MediaHotplug = mediaHotplug;
        DeviceHotplug = deviceHotplug;
        WriteCacheEnableOverride = writeCacheEnableOverride;
    }
}