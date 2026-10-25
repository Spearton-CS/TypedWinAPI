namespace TypedWinAPI.Shell32;

public enum CSIDL : int
{
    Desktop = 0x0000,
    Programs = 0x0002,
    Personal = 0x0005,
    Favorites = 0x0006,
    Startup = 0x0007,
    Recent = 0x0008,
    SendTo = 0x0009,
    StartMenu = 0x000b,
    MyMusic = 0x000d,
    MyVideo = 0x000e,
    DesktopDirectory = 0x0010,
    MyComputer = 0x0011,
    Network = 0x0012,
    Fonts = 0x0014,
    Templates = 0x0015,
    CommonStartMenu = 0x0016,
    CommonPrograms = 0x0017,
    CommonStartup = 0x0018,
    CommonDesktopDirectory = 0x0019,
    AppData = 0x001a,
    PrintHood = 0x001b,
    LocalAppData = 0x001c,
    AltStartup = 0x001d,
    CommonAltStartup = 0x001e,
    CommonFavorites = 0x001f,
    InternetCache = 0x0020,
    Cookies = 0x0021,
    History = 0x0022,
    CommonAppData = 0x0023,
    Windows = 0x0024,
    System = 0x0025,
    ProgramFiles = 0x0026,
    MyPictures = 0x0027,
    Profile = 0x0028,
    SystemX86 = 0x0029,
    ProgramFilesX86 = 0x002a,
    ProgramFilesCommon = 0x002b,
    ProgramFilesCommonX86 = 0x002c,
    CommonTemplates = 0x002d,
    CommonDocuments = 0x002e,
    CommonAdminTools = 0x002f,
    AdminTools = 0x0030,
    Connections = 0x0031,
    CommonMusic = 0x0035,
    CommonPictures = 0x0036,
    CommonVideo = 0x0037,
    Resources = 0x0038,
    ResourcesLocalized = 0x0039,
    CommonOemLinks = 0x003a,
    CdBurnArea = 0x003b,
    ComputersNearMe = 0x003d
}

public enum SHGetFolderPathFlags : uint
{
    Current = 0x0000,
    Default = 0x0001
}

[Flags]
public enum KnownFolderFlags : uint
{
    None = 0x00000000,
    SimpleIDList = 0x00000100,
    NotParentRelative = 0x00000200,
    DefaultPath = 0x00000400,
    Init = 0x00000800,
    NoAlias = 0x00001000,
    DontUnexpand = 0x00002000,
    DontVerify = 0x00004000,
    Create = 0x00008000,
    NoAppcontainerRedirection = 0x00010000,
    AliasOnly = 0x80000000
}