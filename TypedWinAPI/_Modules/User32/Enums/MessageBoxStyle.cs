namespace TypedWinAPI.User32;

[Flags]
public enum MessageBoxStyle : uint
{
    // Buttons
    Ok = 0x00000000,
    OkCancel = 0x00000001,
    AbortRetryIgnore = 0x00000002,
    YesNoCancel = 0x00000003,
    YesNo = 0x00000004,
    RetryCancel = 0x00000005,
    CancelTryContinue = 0x00000006,

    // Icons
    IconHand = 0x00000010,
    IconQuestion = 0x00000020,
    IconExclamation = 0x00000030,
    IconAsterisk = 0x00000040,
    IconError = IconHand,
    IconStop = IconHand,
    IconWarning = IconExclamation,
    IconInformation = IconAsterisk,

    // Default Button
    DefButton1 = 0x00000000,
    DefButton2 = 0x00000100,
    DefButton3 = 0x00000200,
    DefButton4 = 0x00000300,

    // Modality
    AppModal = 0x00000000,
    SystemModal = 0x00001000,
    TaskModal = 0x00002000,

    // Options
    Help = 0x00004000, // MB_HELP
    SetForeground = 0x00010000, // MB_SETFOREGROUND
    DefaultDesktopOnly = 0x00020000, // MB_DEFAULT_DESKTOP_ONLY
    TopMost = 0x00040000, // MB_TOPMOST
    Right = 0x00080000, // MB_RIGHT
    RtlReading = 0x00100000, // MB_RTLREADING
    ServiceNotification = 0x00200000 // MB_SERVICE_NOTIFICATION
}