using TypedWinAPI.GDI32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.User32;

unsafe partial struct WNDCLASSEXW
{
    public WNDCLASSEXW() => this.cbSize = 80;
    public WNDCLASSEXW(
        ClassStyles style,
        delegate* unmanaged[Stdcall]<HWND, WndProcMsgType, LPARAM, WPARAM, LRESULT> lpfnWndProc,
        int cbClsExtra,
        int cbWndExtra,
        HINSTANCE hInstance,
        HICON hIcon,
        HCURSOR hCursor,
        HBRUSH hbrBackground,
        char* lpszMenuName,
        char* lpszClassName,
        HICON hIconSm)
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