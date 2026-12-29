namespace TypedWinAPI.User32;

partial struct HELPINFO
{
    public HELPINFO() => cbSize = 40;
    public HELPINFO(HelpInfoContextType iContextType, int iCtrlId, Handle hItemHandle, ulong dwContextId, Point32 mousePos)
    {
        cbSize = 40;
        this.iContextType = iContextType;
        this.iCtrlId = iCtrlId;
        this.hItemHandle = hItemHandle;
        this.dwContextId = dwContextId;
        this.MousePos = mousePos;
    }
    public HELPINFO(HelpInfoContextType iContextType, int iCtrlId, WindowHandle hItemHWND, ulong dwContextId, Point32 mousePos)
    {
        cbSize = 40;
        this.iContextType = iContextType;
        this.iCtrlId = iCtrlId;
        this.hItemHWND = hItemHWND;
        this.dwContextId = dwContextId;
        this.MousePos = mousePos;
    }
    public HELPINFO(HelpInfoContextType iContextType, int iCtrlId, MenuHandle hItemHMenu, ulong dwContextId, Point32 mousePos)
    {
        cbSize = 40;
        this.iContextType = iContextType;
        this.iCtrlId = iCtrlId;
        this.hItemHMenu = hItemHMenu;
        this.dwContextId = dwContextId;
        this.MousePos = mousePos;
    }
}