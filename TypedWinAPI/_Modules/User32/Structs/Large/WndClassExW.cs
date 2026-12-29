using TypedWinAPI.GDI32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.User32;

unsafe partial struct WNDCLASSEXW
{
    public WNDCLASSEXW() => this.cbSize = 80;
    public WNDCLASSEXW(
        ClassStyles style,
        delegate* unmanaged[Stdcall]<WindowHandle, WndProcMsgType, LPARAM, WPARAM, LRESULT> lpfnWndProc,
        int cbClsExtra,
        int cbWndExtra,
        InstanceHandle hInstance,
        IconHandle hIcon,
        CursorHandle hCursor,
        BrushHandle hbrBackground,
        char* lpszMenuName,
        char* lpszClassName,
        IconHandle hIconSm)
    {
        this.cbSize = 80;
        this.style = style;
        this.lpfnWndProc = lpfnWndProc;
        this.cbClsExtra = cbClsExtra;
        this.cbWndExtra = cbWndExtra;
        this.hInstance = hInstance;
        this.hIcon = hIcon;
        this.hCursor = hCursor;
        this.hbrBackground = hbrBackground;
        this.lpszMenuName = lpszMenuName;
        this.lpszClassName = lpszClassName;
        this.hIconSm = hIconSm;
    }
}