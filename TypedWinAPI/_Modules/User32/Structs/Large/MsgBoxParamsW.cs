using TypedWinAPI.Kernel32;

namespace TypedWinAPI.User32;

unsafe partial struct MSGBOXPARAMSW
{
    public MSGBOXPARAMSW() => this.cbSize = 68;
    public MSGBOXPARAMSW(
        WindowHandle hwndOwner,
        InstanceHandle hInstance,
        char* lpszText,
        char* lpszCaption,
        MessageBoxStyle dwStyle,
        char* lpszIcon,
        ulong dwContextHelpId,
        delegate* unmanaged[Stdcall]<HELPINFO*, void> lpfnMsgBoxCallback,
        LanguageId dwLanguageId) : this()
    {
        this.hwndOwner = hwndOwner;
        this.hInstance = hInstance;
        this.lpszText = lpszText;
        this.lpszCaption = lpszCaption;
        this.dwStyle = dwStyle;
        this.lpszIcon = lpszIcon;
        this.dwContextHelpId = dwContextHelpId;
        this.lpfnMsgBoxCallback = lpfnMsgBoxCallback;
        this.dwLanguageId = dwLanguageId;
    }
}