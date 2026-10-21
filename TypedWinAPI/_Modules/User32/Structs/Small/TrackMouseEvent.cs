namespace TypedWinAPI.User32;

partial struct TRACKMOUSEEVENT
{
    public TRACKMOUSEEVENT() => cbSize = 24;
    public TRACKMOUSEEVENT(TrackMouseEventFlags dwFlags, HWND hwndTrack, uint dwHoverTime)
    {
        cbSize = 24;
        this.dwFlags = dwFlags;
        this.hwndTrack = hwndTrack;
        this.dwHoverTime = dwHoverTime;
    }
}