using TypedWinAPI.GDI32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.User32;

unsafe partial struct WindowClassEx
{
    public WindowClassEx() => Size = 80;
    public WindowClassEx(
        ClassStyles style,
        delegate* unmanaged[Stdcall]<WindowHandle, WindowMessage, WParam, LParam, LResult> windowProc,
        int classExtraBytes,
        int windowExtraBytes,
        InstanceHandle instance,
        IconHandle icon,
        CursorHandle cursor,
        BrushHandle backgroundBrush,
        char* menuName,
        char* className,
        IconHandle smallIcon)
    {
        Size = 80;
        Style = style;
        WindowProc = windowProc;
        ClassExtraBytes = classExtraBytes;
        WindowExtraBytes = windowExtraBytes;
        Instance = instance;
        Icon = icon;
        Cursor = cursor;
        BackgroundBrush = backgroundBrush;
        MenuName = menuName;
        ClassName = className;
        SmallIcon = smallIcon;
    }
}