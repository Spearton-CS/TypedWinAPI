namespace TypedWinAPI.Kernel32;

[Flags]
public enum ProcessCreationFlags : uint
{
    None = 0,
    DebugProcess = 0x00000001,
    DebugOnlyThisProcess = 0x00000002,
    CreateSuspended = 0x00000004,
    DetachedProcess = 0x00000008,
    CreateNewConsole = 0x00000010,
    NormalPriorityClass = 0x00000020,
    IdlePriorityClass = 0x00000040,
    HighPriorityClass = 0x00000080,
    RealtimePriorityClass = 0x00000100,
    CreateNewProcessGroup = 0x00000200,
    CreateUnicodeEnvironment = 0x00000400,
    CreateSeparateWowVdm = 0x00000800,
    CreateSharedWowVdm = 0x00001000,
    BelowNormalPriorityClass = 0x00004000,
    AboveNormalPriorityClass = 0x00008000,
    CreateProtectedProcess = 0x00040000,
    ExtendedStartupInfoPresent = 0x00080000,
    CreateBreakawayFromJob = 0x01000000,
    CreatePreserveCodeAuthzLevel = 0x02000000,
    CreateDefaultErrorMode = 0x04000000,
    CreateNoWindow = 0x08000000
}

#pragma warning disable CS0419 // Ambiguous reference in cref attribute
/// <summary>
/// Flags that control the creation of a thread in <see cref="Kernel32.CreateThread"/>.
/// </summary>
[Flags]
#pragma warning restore CS0419 // Ambiguous reference in cref attribute
public enum ThreadCreationFlags : uint
{
    /// <summary>
    /// The thread runs immediately after creation, and <c>dwStackSize</c> specifies the initial commit size of the stack.
    /// </summary>
    None = 0x00000000,

    /// <summary>
    /// The thread is created in a suspended state and does not run until <see cref="Kernel32.ResumeThread"/> is called.
    /// </summary>
    CreateSuspended = 0x00000004,

    /// <summary>
    /// The <c>dwStackSize</c> parameter specifies the initial reserve size of the stack instead of the commit size.
    /// </summary>
    StackSizeParamIsAReservation = 0x00010000
}

public enum WaitResult : uint
{
    Object0 = 0x00000000,
    Abandoned = 0x00000080,
    Abandoned0 = 0x00000080, // Base for multiple abandoned
    Timeout = 0x00000102,
    Failed = 0xFFFFFFFF
}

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

/// <summary>
/// Language identifier. Consists of a primary language identifier and a sublanguage identifier.
/// </summary>
public enum LANGID : ushort
{
    NEUTRAL = 0x0000,
    INVARIANT = 0x007f,
    USER_DEFAULT = 0x0400,
    SYSTEM_DEFAULT = 0x0800,

    ARABIC_SAUDI_ARABIA = 0x0401,
    ARABIC_UAE = 0x3801,
    BULGARIAN = 0x0402,
    CATALAN = 0x0403,
    CHINESE_TRADITIONAL = 0x0404,
    CHINESE_SIMPLIFIED = 0x0804,
    CHINESE_HONG_KONG = 0x0c04,
    CZECH = 0x0405,
    DANISH = 0x0406,
    GERMAN = 0x0407,
    GERMAN_SWISS = 0x0807,
    GERMAN_AUSTRIAN = 0x0c07,
    GREEK = 0x0408,
    ENGLISH_US = 0x0409,
    ENGLISH_UK = 0x0809,
    ENGLISH_AUS = 0x0c09,
    ENGLISH_CAN = 0x1009,
    SPANISH_MODERN = 0x0c0a,
    SPANISH_MEXICAN = 0x080a,
    SPANISH_US = 0x540a,
    FINNISH = 0x040b,
    FRENCH = 0x040c,
    FRENCH_BELGIAN = 0x080c,
    FRENCH_CANADIAN = 0x0c0c,
    FRENCH_SWISS = 0x100c,
    HEBREW = 0x040d,
    HUNGARIAN = 0x040e,
    ICELANDIC = 0x040f,
    ITALIAN = 0x0410,
    ITALIAN_SWISS = 0x0810,
    JAPANESE = 0x0411,
    KOREAN = 0x0412,
    DUTCH = 0x0413,
    DUTCH_BELGIAN = 0x0813,
    NORWEGIAN_BOKMAL = 0x0414,
    NORWEGIAN_NYNORSK = 0x0814,
    POLISH = 0x0415,
    PORTUGUESE_BRAZILIAN = 0x0416,
    PORTUGUESE = 0x0816,
    ROMANIAN = 0x0418,
    RUSSIAN = 0x0419,
    CROATIAN = 0x041a,
    SERBIAN_LATIN = 0x081a,
    SERBIAN_CYRILLIC = 0x0c1a,
    BOSNIAN_LATIN = 0x141a,
    SLOVAK = 0x041b,
    ALBANIAN = 0x041c,
    SWEDISH = 0x041d,
    THAI = 0x041e,
    TURKISH = 0x041f,
    URDU = 0x0420,
    INDONESIAN = 0x0421,
    UKRAINIAN = 0x0422,
    BELARUSIAN = 0x0423,
    SLOVENIAN = 0x0424,
    ESTONIAN = 0x0425,
    LATVIAN = 0x0426,
    LITHUANIAN = 0x0427,
    PERSIAN = 0x0429,
    VIETNAMESE = 0x042a,
    ARMENIAN = 0x042b,
    AZERI_LATIN = 0x042c,
    AZERI_CYRILLIC = 0x082c,
    MACEDONIAN = 0x042f,
    GEORGIAN = 0x0437,
    HINDI = 0x0439,
    MALAY = 0x043e,
    KAZAKH = 0x043f,
    TATAR = 0x0444,
}