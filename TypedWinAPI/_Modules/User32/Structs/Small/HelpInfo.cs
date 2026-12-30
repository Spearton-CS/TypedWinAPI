namespace TypedWinAPI.User32;

partial struct HelpInfo
{
    public HelpInfo() => Size = 40;
    public HelpInfo(HelpInfoContextType contextType, int controlId, Handle itemHandle, ulong contextId, Point32 mousePosition)
    {
        Size = 40;
        ContextType = contextType;
        ControlId = controlId;
        ItemHandle = itemHandle;
        ContextId = contextId;
        MousePosition = mousePosition;
    }
    public HelpInfo(HelpInfoContextType contextType, int controlId, WindowHandle itemWindow, ulong contextId, Point32 mousePosition)
    {
        Size = 40;
        ContextType = contextType;
        ControlId = controlId;
        ItemWindow = itemWindow;
        ContextId = contextId;
        MousePosition = mousePosition;
    }
    public HelpInfo(HelpInfoContextType contextType, int controlId, MenuHandle itemMenu, ulong contextId, Point32 mousePosition)
    {
        Size = 40;
        ContextType = contextType;
        ControlId = controlId;
        ItemMenu = itemMenu;
        ContextId = contextId;
        MousePosition = mousePosition;
    }
}