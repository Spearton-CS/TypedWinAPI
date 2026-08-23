namespace TypedWinAPI.User32;

partial struct HelpInfo
{
    public HelpInfo() => cbSize = 40;
    public HelpInfo(HelpInfoContextType iContextType, int iCtrlId, Handle hItemHandle, ulong dwContextId, Point32 mousePos)
    {
        cbSize = 40;
        this.iContextType = iContextType;
        this.iCtrlId = iCtrlId;
        this.hItemHandle = hItemHandle;
        this.dwContextId = dwContextId;
        this.mousePos = mousePos;
    }
    public HelpInfo(HelpInfoContextType iContextType, int iCtrlId, WindowHandle hItemHWND, ulong dwContextId, Point32 mousePos)
    {
        cbSize = 40;
        this.iContextType = iContextType;
        this.iCtrlId = iCtrlId;
        this.hItemHWND = hItemHWND;
        this.dwContextId = dwContextId;
        this.mousePos = mousePos;
    }
    public HelpInfo(HelpInfoContextType iContextType, int iCtrlId, MenuHandle hItemHMenu, ulong dwContextId, Point32 mousePos)
    {
        cbSize = 40;
        this.iContextType = iContextType;
        this.iCtrlId = iCtrlId;
        this.hItemHMenu = hItemHMenu;
        this.dwContextId = dwContextId;
        this.mousePos = mousePos;
    }
}