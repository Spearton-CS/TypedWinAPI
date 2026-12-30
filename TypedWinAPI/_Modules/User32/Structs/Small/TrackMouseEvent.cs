namespace TypedWinAPI.User32;

partial struct TrackMouseEvent
{
    public TrackMouseEvent() => Size = 24;
    public TrackMouseEvent(TrackMouseEventFlags flags, WindowHandle window, uint hoverTime)
    {
        Size = 24;
        Flags = flags;
        Window = window;
        HoverTime = hoverTime;
    }
}