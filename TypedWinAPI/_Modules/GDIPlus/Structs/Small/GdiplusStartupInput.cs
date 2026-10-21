namespace TypedWinAPI.GDIPlus;

unsafe partial struct GdiplusStartupInput
{
    public GdiplusStartupInput()
    {
        GdiplusVersion = 1;
        DebugEventCallback = null;
        SuppressBackgroundThread = false;
        SuppressExternalCodecs = false;
    }
}