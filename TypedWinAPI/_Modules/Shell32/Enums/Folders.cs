namespace TypedWinAPI.Shell32;

/// <summary>
/// Groups magic consts (WinAPI: CSIDL_*).
/// </summary>
[Flags]
public enum SpecialFolder : int
{
    /// <summary> WinAPI: CSIDL_DESKTOP </summary>
    Desktop = 0x0000,
    /// <summary> WinAPI: CSIDL_INTERNET </summary>
    Internet = 0x0001,
    /// <summary> WinAPI: CSIDL_PROGRAMS </summary>
    Programs = 0x0002,
    /// <summary> WinAPI: CSIDL_CONTROLS </summary>
    ControlPanel = 0x0003,
    /// <summary> WinAPI: CSIDL_PRINTERS </summary>
    Printers = 0x0004,
    /// <summary> WinAPI: CSIDL_PERSONAL </summary>
    Personal = 0x0005,
    /// <summary> Alias for Personal. WinAPI: CSIDL_MYDOCUMENTS </summary>
    MyDocuments = 0x0005,
    /// <summary> WinAPI: CSIDL_FAVORITES </summary>
    Favorites = 0x0006,
    /// <summary> WinAPI: CSIDL_STARTUP </summary>
    Startup = 0x0007,
    /// <summary> WinAPI: CSIDL_RECENT </summary>
    Recent = 0x0008,
    /// <summary> WinAPI: CSIDL_SENDTO </summary>
    SendTo = 0x0009,
    /// <summary> Recycle Bin. WinAPI: CSIDL_BITBUCKET </summary>
    RecycleBin = 0x000A,
    /// <summary> WinAPI: CSIDL_STARTMENU </summary>
    StartMenu = 0x000B,
    /// <summary> WinAPI: CSIDL_MYMUSIC </summary>
    MyMusic = 0x000D,
    /// <summary> WinAPI: CSIDL_MYVIDEO </summary>
    MyVideo = 0x000E,
    /// <summary> WinAPI: CSIDL_DESKTOPDIRECTORY </summary>
    DesktopDirectory = 0x0010,
    /// <summary> WinAPI: CSIDL_DRIVES </summary>
    MyComputer = 0x0011,
    /// <summary> WinAPI: CSIDL_NETWORK </summary>
    Network = 0x0012,
    /// <summary> WinAPI: CSIDL_NETHOOD </summary>
    NetHood = 0x0013,
    /// <summary> WinAPI: CSIDL_FONTS </summary>
    Fonts = 0x0014,
    /// <summary> WinAPI: CSIDL_TEMPLATES </summary>
    Templates = 0x0015,
    /// <summary> WinAPI: CSIDL_COMMON_STARTMENU </summary>
    CommonStartMenu = 0x0016,
    /// <summary> WinAPI: CSIDL_COMMON_PROGRAMS </summary>
    CommonPrograms = 0x0017,
    /// <summary> WinAPI: CSIDL_COMMON_STARTUP </summary>
    CommonStartup = 0x0018,
    /// <summary> WinAPI: CSIDL_COMMON_DESKTOPDIRECTORY </summary>
    CommonDesktopDirectory = 0x0019,
    /// <summary> WinAPI: CSIDL_APPDATA </summary>
    AppData = 0x001A,
    /// <summary> WinAPI: CSIDL_PRINTHOOD </summary>
    PrintHood = 0x001B,
    /// <summary> WinAPI: CSIDL_LOCAL_APPDATA </summary>
    LocalAppData = 0x001C,
    /// <summary> WinAPI: CSIDL_ALTSTARTUP </summary>
    AltStartup = 0x001D,
    /// <summary> WinAPI: CSIDL_COMMON_ALTSTARTUP </summary>
    CommonAltStartup = 0x001E,
    /// <summary> WinAPI: CSIDL_COMMON_FAVORITES </summary>
    CommonFavorites = 0x001F,
    /// <summary> WinAPI: CSIDL_INTERNET_CACHE </summary>
    InternetCache = 0x0020,
    /// <summary> WinAPI: CSIDL_COOKIES </summary>
    Cookies = 0x0021,
    /// <summary> WinAPI: CSIDL_HISTORY </summary>
    History = 0x0022,
    /// <summary> WinAPI: CSIDL_COMMON_APPDATA </summary>
    CommonAppData = 0x0023,
    /// <summary> WinAPI: CSIDL_WINDOWS </summary>
    Windows = 0x0024,
    /// <summary> WinAPI: CSIDL_SYSTEM </summary>
    System = 0x0025,
    /// <summary> WinAPI: CSIDL_PROGRAM_FILES </summary>
    ProgramFiles = 0x0026,
    /// <summary> WinAPI: CSIDL_MYPICTURES </summary>
    MyPictures = 0x0027,
    /// <summary> WinAPI: CSIDL_PROFILE </summary>
    Profile = 0x0028,
    /// <summary> WinAPI: CSIDL_SYSTEMX86 </summary>
    SystemX86 = 0x0029,
    /// <summary> WinAPI: CSIDL_PROGRAM_FILESX86 </summary>
    ProgramFilesX86 = 0x002A,
    /// <summary> WinAPI: CSIDL_PROGRAM_FILES_COMMON </summary>
    ProgramFilesCommon = 0x002B,
    /// <summary> WinAPI: CSIDL_PROGRAM_FILES_COMMONX86 </summary>
    ProgramFilesCommonX86 = 0x002C,
    /// <summary> WinAPI: CSIDL_COMMON_TEMPLATES </summary>
    CommonTemplates = 0x002D,
    /// <summary> WinAPI: CSIDL_COMMON_DOCUMENTS </summary>
    CommonDocuments = 0x002E,
    /// <summary> WinAPI: CSIDL_COMMON_ADMINTOOLS </summary>
    CommonAdminTools = 0x002F,
    /// <summary> WinAPI: CSIDL_ADMINTOOLS </summary>
    AdminTools = 0x0030,
    /// <summary> WinAPI: CSIDL_CONNECTIONS </summary>
    Connections = 0x0031,
    /// <summary> WinAPI: CSIDL_COMMON_MUSIC </summary>
    CommonMusic = 0x0035,
    /// <summary> WinAPI: CSIDL_COMMON_PICTURES </summary>
    CommonPictures = 0x0036,
    /// <summary> WinAPI: CSIDL_COMMON_VIDEO </summary>
    CommonVideo = 0x0037,
    /// <summary> WinAPI: CSIDL_RESOURCES </summary>
    Resources = 0x0038,
    /// <summary> WinAPI: CSIDL_RESOURCES_LOCALIZED </summary>
    ResourcesLocalized = 0x0039,
    /// <summary> WinAPI: CSIDL_COMMON_OEM_LINKS </summary>
    CommonOemLinks = 0x003A,
    /// <summary> WinAPI: CSIDL_CDBURN_AREA </summary>
    CdBurnArea = 0x003B,
    /// <summary> WinAPI: CSIDL_COMPUTERSNEARME </summary>
    ComputersNearMe = 0x003D,

    // Modifier flags (bitwise OR with folder ID)
    /// <summary> WinAPI: CSIDL_FLAG_PER_USER_INIT </summary>
    FlagPerUserInit = 0x0800,
    /// <summary> WinAPI: CSIDL_FLAG_NO_ALIAS </summary>
    FlagNoAlias = 0x1000,
    /// <summary> WinAPI: CSIDL_FLAG_DONT_UNEXPAND </summary>
    FlagDontUnexpand = 0x2000,
    /// <summary> WinAPI: CSIDL_FLAG_DONT_VERIFY </summary>
    FlagDontVerify = 0x4000,
    /// <summary> WinAPI: CSIDL_FLAG_CREATE </summary>
    FlagCreate = 0x8000,
    /// <summary> Mask for modifier flag bits. WinAPI: CSIDL_FLAG_MASK </summary>
    FlagMask = 0xFF00
}

/// <summary>
/// WinAPI: SHGFP_TYPE
/// </summary>
public enum ShellFolderPathType : uint
{
    /// <summary> Current value for user, verify it exists. WinAPI: SHGFP_TYPE_CURRENT </summary>
    Current = 0x0000,
    /// <summary> Default value, may not exist. WinAPI: SHGFP_TYPE_DEFAULT </summary>
    Default = 0x0001
}

/// <summary>
/// WinAPI: KNOWN_FOLDER_FLAG (KF_FLAG_*)
/// </summary>
[Flags]
public enum KnownFolderFlags : uint
{
    /// <summary> WinAPI: KF_FLAG_DEFAULT </summary>
    Default = 0x00000000,
    /// <summary> WinAPI: KF_FLAG_SIMPLE_IDLIST </summary>
    SimpleIdList = 0x00000100,
    /// <summary> WinAPI: KF_FLAG_NOT_PARENT_RELATIVE </summary>
    NotParentRelative = 0x00000200,
    /// <summary> WinAPI: KF_FLAG_DEFAULT_PATH </summary>
    DefaultPath = 0x00000400,
    /// <summary> WinAPI: KF_FLAG_INIT </summary>
    Init = 0x00000800,
    /// <summary> WinAPI: KF_FLAG_NO_ALIAS </summary>
    NoAlias = 0x00001000,
    /// <summary> WinAPI: KF_FLAG_DONT_UNEXPAND </summary>
    DontUnexpand = 0x00002000,
    /// <summary> WinAPI: KF_FLAG_DONT_VERIFY </summary>
    DontVerify = 0x00004000,
    /// <summary> WinAPI: KF_FLAG_CREATE </summary>
    Create = 0x00008000,
    /// <summary> WinAPI: KF_FLAG_NO_APPCONTAINER_REDIRECTION </summary>
    NoAppContainerRedirection = 0x00010000,
    /// <summary> Alias for NoAppContainerRedirection. WinAPI: KF_FLAG_NO_PACKAGE_REDIRECTION </summary>
    NoPackageRedirection = 0x00010000,
    /// <summary> WinAPI: KF_FLAG_FORCE_PACKAGE_REDIRECTION </summary>
    ForcePackageRedirection = 0x00020000,
    /// <summary> Alias for ForcePackageRedirection. WinAPI: KF_FLAG_FORCE_APPCONTAINER_REDIRECTION </summary>
    ForceAppContainerRedirection = 0x00020000,
    /// <summary> WinAPI: KF_FLAG_RETURN_FILTER_REDIRECTION_TARGET </summary>
    ReturnFilterRedirectionTarget = 0x00040000,
    /// <summary> WinAPI: KF_FLAG_FORCE_APP_DATA_REDIRECTION </summary>
    ForceAppDataRedirection = 0x00080000,
    /// <summary> WinAPI: KF_FLAG_ALIAS_ONLY </summary>
    AliasOnly = 0x80000000
}