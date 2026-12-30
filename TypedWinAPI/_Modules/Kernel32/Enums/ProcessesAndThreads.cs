namespace TypedWinAPI.Kernel32;

/// <summary>
/// Process creation flags for CreateProcessW (WinAPI: CREATE_* / DEBUG_* / *_PRIORITY_CLASS).
/// </summary>
[Flags]
public enum ProcessCreationFlags : uint
{
    None = 0,
    /// <summary> WinAPI: DEBUG_PROCESS </summary>
    DebugProcess = 0x00000001,
    /// <summary> WinAPI: DEBUG_ONLY_THIS_PROCESS </summary>
    DebugOnlyThisProcess = 0x00000002,
    /// <summary> WinAPI: CREATE_SUSPENDED </summary>
    CreateSuspended = 0x00000004,
    /// <summary> WinAPI: DETACHED_PROCESS </summary>
    DetachedProcess = 0x00000008,
    /// <summary> WinAPI: CREATE_NEW_CONSOLE </summary>
    CreateNewConsole = 0x00000010,
    /// <summary> WinAPI: NORMAL_PRIORITY_CLASS </summary>
    NormalPriorityClass = 0x00000020,
    /// <summary> WinAPI: IDLE_PRIORITY_CLASS </summary>
    IdlePriorityClass = 0x00000040,
    /// <summary> WinAPI: HIGH_PRIORITY_CLASS </summary>
    HighPriorityClass = 0x00000080,
    /// <summary> WinAPI: REALTIME_PRIORITY_CLASS </summary>
    RealtimePriorityClass = 0x00000100,
    /// <summary> WinAPI: CREATE_NEW_PROCESS_GROUP </summary>
    CreateNewProcessGroup = 0x00000200,
    /// <summary> WinAPI: CREATE_UNICODE_ENVIRONMENT </summary>
    CreateUnicodeEnvironment = 0x00000400,
    /// <summary> WinAPI: CREATE_SEPARATE_WOW_VDM </summary>
    CreateSeparateWowVdm = 0x00000800,
    /// <summary> WinAPI: CREATE_SHARED_WOW_VDM </summary>
    CreateSharedWowVdm = 0x00001000,
    /// <summary> WinAPI: BELOW_NORMAL_PRIORITY_CLASS </summary>
    BelowNormalPriorityClass = 0x00004000,
    /// <summary> WinAPI: ABOVE_NORMAL_PRIORITY_CLASS </summary>
    AboveNormalPriorityClass = 0x00008000,
    /// <summary> WinAPI: INHERIT_PARENT_AFFINITY </summary>
    InheritParentAffinity = 0x00010000,
    /// <summary> WinAPI: CREATE_PROTECTED_PROCESS </summary>
    CreateProtectedProcess = 0x00040000,
    /// <summary> WinAPI: EXTENDED_STARTUPINFO_PRESENT </summary>
    ExtendedStartupInfoPresent = 0x00080000,
    /// <summary> WinAPI: CREATE_BREAKAWAY_FROM_JOB </summary>
    CreateBreakawayFromJob = 0x01000000,
    /// <summary> WinAPI: CREATE_PRESERVE_CODE_AUTHZ_LEVEL </summary>
    CreatePreserveCodeAuthzLevel = 0x02000000,
    /// <summary> WinAPI: CREATE_DEFAULT_ERROR_MODE </summary>
    CreateDefaultErrorMode = 0x04000000,
    /// <summary> WinAPI: CREATE_NO_WINDOW </summary>
    CreateNoWindow = 0x08000000,
    /// <summary> WinAPI: PROFILE_USER </summary>
    ProfileUser = 0x10000000,
    /// <summary> WinAPI: PROFILE_KERNEL </summary>
    ProfileKernel = 0x20000000,
    /// <summary> WinAPI: PROFILE_SERVER </summary>
    ProfileServer = 0x40000000,
    /// <summary> WinAPI: CREATE_IGNORE_SYSTEM_DEFAULT </summary>
    CreateIgnoreSystemDefault = 0x80000000
}

#pragma warning disable CS0419
/// <summary>
/// Flags that control the creation of a thread in <see cref="Kernel32.CreateThread"/>.
/// </summary>
[Flags]
#pragma warning restore CS0419
public enum ThreadCreationFlags : uint
{
    /// <summary> Thread runs immediately; dwStackSize specifies initial commit size. </summary>
    None = 0x00000000,
    /// <summary> Thread is created suspended until ResumeThread is called. WinAPI: CREATE_SUSPENDED </summary>
    CreateSuspended = 0x00000004,
    /// <summary> dwStackSize specifies initial reserve size instead of commit size. WinAPI: STACK_SIZE_PARAM_IS_A_RESERVATION </summary>
    StackSizeParamIsAReservation = 0x00010000
}

/// <summary>
/// Return values of WaitFor* functions (WinAPI: WAIT_*).
/// </summary>
public enum WaitResult : uint
{
    /// <summary> WinAPI: WAIT_OBJECT_0 </summary>
    Object0 = 0x00000000,
    /// <summary> WinAPI: WAIT_ABANDONED </summary>
    Abandoned = 0x00000080,
    /// <summary> Base value for multiple abandoned objects. WinAPI: WAIT_ABANDONED_0 </summary>
    Abandoned0 = 0x00000080,
    /// <summary> Alertable wait ended by an I/O completion routine or APC. WinAPI: WAIT_IO_COMPLETION </summary>
    IoCompletion = 0x000000C0,
    /// <summary> WinAPI: WAIT_TIMEOUT </summary>
    Timeout = 0x00000102,
    /// <summary> WinAPI: WAIT_FAILED </summary>
    Failed = 0xFFFFFFFF
}

/// <summary>
/// Bitfield flags for StartupInfo (WinAPI: STARTF_*).
/// </summary>
[Flags]
public enum StartupInfoFlags : uint
{
    None = 0x00000000,
    /// <summary> WinAPI: STARTF_USESHOWWINDOW </summary>
    UseShowWindow = 0x00000001,
    /// <summary> WinAPI: STARTF_USESIZE </summary>
    UseSize = 0x00000002,
    /// <summary> WinAPI: STARTF_USEPOSITION </summary>
    UsePosition = 0x00000004,
    /// <summary> WinAPI: STARTF_USECOUNTCHARS </summary>
    UseCountChars = 0x00000008,
    /// <summary> WinAPI: STARTF_USEFILLATTRIBUTE </summary>
    UseFillAttribute = 0x00000010,
    /// <summary> WinAPI: STARTF_RUNFULLSCREEN </summary>
    RunFullscreen = 0x00000020,
    /// <summary> WinAPI: STARTF_FORCEONFEEDBACK </summary>
    ForceOnFeedback = 0x00000040,
    /// <summary> WinAPI: STARTF_FORCEOFFFEEDBACK </summary>
    ForceOffFeedback = 0x00000080,
    /// <summary> WinAPI: STARTF_USESTDHANDLES </summary>
    UseStdHandles = 0x00000100,
    /// <summary> WinAPI: STARTF_USEHOTKEY </summary>
    UseHotKey = 0x00000200,
    /// <summary> WinAPI: STARTF_TITLEISLINKNAME </summary>
    TitleIsLinkName = 0x00000800,
    /// <summary> WinAPI: STARTF_TITLEISAPPID </summary>
    TitleIsAppId = 0x00001000,
    /// <summary> WinAPI: STARTF_PREVENTPINNING </summary>
    PreventPinning = 0x00002000,
    /// <summary> WinAPI: STARTF_UNTRUSTEDSOURCE </summary>
    UntrustedSource = 0x00008000
}

/// <summary>
/// Language identifier consisting of primary language ID and sublanguage ID (WinAPI: LanguageId).
/// </summary>
public enum LanguageId : ushort
{
    Neutral = 0x0000,
    Invariant = 0x007F,
    UserDefault = 0x0400,
    SystemDefault = 0x0800,

    ArabicSaudiArabia = 0x0401,
    ArabicUae = 0x3801,
    Bulgarian = 0x0402,
    Catalan = 0x0403,
    ChineseTraditional = 0x0404,
    ChineseSimplified = 0x0804,
    ChineseHongKong = 0x0C04,
    Czech = 0x0405,
    Danish = 0x0406,
    German = 0x0407,
    GermanSwiss = 0x0807,
    GermanAustrian = 0x0C07,
    Greek = 0x0408,
    EnglishUs = 0x0409,
    EnglishUk = 0x0809,
    EnglishAustralia = 0x0C09,
    EnglishCanada = 0x1009,
    SpanishModern = 0x0C0A,
    SpanishMexican = 0x080A,
    SpanishUs = 0x540A,
    Finnish = 0x040B,
    French = 0x040C,
    FrenchBelgian = 0x080C,
    FrenchCanadian = 0x0C0C,
    FrenchSwiss = 0x100C,
    Hebrew = 0x040D,
    Hungarian = 0x040E,
    Icelandic = 0x040F,
    Italian = 0x0410,
    ItalianSwiss = 0x0810,
    Japanese = 0x0411,
    Korean = 0x0412,
    Dutch = 0x0413,
    DutchBelgian = 0x0813,
    NorwegianBokmal = 0x0414,
    NorwegianNynorsk = 0x0814,
    Polish = 0x0415,
    PortugueseBrazilian = 0x0416,
    Portuguese = 0x0816,
    Romanian = 0x0418,
    Russian = 0x0419,
    Croatian = 0x041A,
    SerbianLatin = 0x081A,
    SerbianCyrillic = 0x0C1A,
    BosnianLatin = 0x141A,
    Slovak = 0x041B,
    Albanian = 0x041C,
    Swedish = 0x041D,
    Thai = 0x041E,
    Turkish = 0x041F,
    Urdu = 0x0420,
    Indonesian = 0x0421,
    Ukrainian = 0x0422,
    Belarusian = 0x0423,
    Slovenian = 0x0424,
    Estonian = 0x0425,
    Latvian = 0x0426,
    Lithuanian = 0x0427,
    Persian = 0x0429,
    Vietnamese = 0x042A,
    Armenian = 0x042B,
    AzeriLatin = 0x042C,
    AzeriCyrillic = 0x082C,
    Macedonian = 0x042F,
    Georgian = 0x0437,
    Hindi = 0x0439,
    Malay = 0x043E,
    Kazakh = 0x043F,
    Tatar = 0x0444
}