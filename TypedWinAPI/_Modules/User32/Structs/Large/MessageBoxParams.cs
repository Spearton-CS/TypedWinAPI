using TypedWinAPI.Kernel32;

namespace TypedWinAPI.User32;

unsafe partial struct MessageBoxParams
{
    public MessageBoxParams() => Size = 68;
    public MessageBoxParams(
        WindowHandle owner,
        InstanceHandle instance,
        char* text,
        char* caption,
        MessageBoxStyles style,
        char* icon,
        ulong contextHelpId,
        delegate* unmanaged[Stdcall]<HelpInfo*, void> callback,
        LanguageId languageId) : this()
    {
        Owner = owner;
        Instance = instance;
        Text = text;
        Caption = caption;
        Style = style;
        Icon = icon;
        ContextHelpId = contextHelpId;
        Callback = callback;
        LanguageId = languageId;
    }
}