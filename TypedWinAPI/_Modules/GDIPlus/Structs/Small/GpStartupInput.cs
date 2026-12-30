namespace TypedWinAPI.GDIPlus;

unsafe partial struct GpStartupInput
{
    public GpStartupInput()
    {
        GpVersion = 1;
        DebugEventCallback = null;
        SuppressBackgroundThread = false;
        SuppressExternalCodecs = false;
    }
}