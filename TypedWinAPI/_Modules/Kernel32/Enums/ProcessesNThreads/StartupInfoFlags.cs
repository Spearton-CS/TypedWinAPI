namespace TypedWinAPI.Kernel32;

[Flags]
public enum StartupInfoFlags : uint
{
    UseShowWindow = 0x00000001,
    UseSize = 0x00000002,
    UsePosition = 0x00000004,
    UseCountChars = 0x00000008,
    UseFillAttribute = 0x00000010,
    RunFullscreen = 0x00000020,
    ForceOnFeedback = 0x00000040,
    ForceOffFeedback = 0x00000080,
    UseStdHandles = 0x00000100,
    UseHotKey = 0x00000200,
    TitleIsLinkName = 0x00000800,
    TitleIsAppId = 0x00001000,
    PreventPinning = 0x00002000
}