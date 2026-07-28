namespace TypedWinAPI.GDIPlus;

unsafe partial struct StartupInput
{
    public StartupInput()
    {
        GdiplusVersion = 1;
        DebugEventCallback = null;
        SuppressBackgroundThread = false;
        SuppressExternalCodecs = false;
    }
}