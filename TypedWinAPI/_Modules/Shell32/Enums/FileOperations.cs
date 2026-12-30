namespace TypedWinAPI.Shell32;

/// <summary>
/// Groups magic consts (WinAPI: FOF_*).
/// </summary>
[Flags]
public enum FileOperationFlags : ushort
{
    None = 0x0000,
    /// <summary> WinAPI: FOF_MULTIDESTFILES </summary>
    MultiDestFiles = 0x0001,
    /// <summary> WinAPI: FOF_CONFIRMMOUSE </summary>
    ConfirmMouse = 0x0002,
    /// <summary> WinAPI: FOF_SILENT </summary>
    Silent = 0x0004,
    /// <summary> WinAPI: FOF_RENAMEONCOLLISION </summary>
    RenameOnCollision = 0x0008,
    /// <summary> WinAPI: FOF_NOCONFIRMATION </summary>
    NoConfirmation = 0x0010,
    /// <summary> WinAPI: FOF_WANTMAPPINGHANDLE </summary>
    WantMappingHandle = 0x0020,
    /// <summary> WinAPI: FOF_ALLOWUNDO </summary>
    AllowUndo = 0x0040,
    /// <summary> WinAPI: FOF_FILESONLY </summary>
    FilesOnly = 0x0080,
    /// <summary> WinAPI: FOF_SIMPLEPROGRESS </summary>
    SimpleProgress = 0x0100,
    /// <summary> WinAPI: FOF_NOCONFIRMMKDIR </summary>
    NoConfirmMkDir = 0x0200,
    /// <summary> WinAPI: FOF_NOERRORUI </summary>
    NoErrorUi = 0x0400,
    /// <summary> WinAPI: FOF_NOCOPYSECURITYATTRIBS </summary>
    NoCopySecurityAttributes = 0x0800,
    /// <summary> WinAPI: FOF_NORECURSION </summary>
    NoRecursion = 0x1000,
    /// <summary> WinAPI: FOF_NO_CONNECTED_ELEMENTS </summary>
    NoConnectedElements = 0x2000,
    /// <summary> WinAPI: FOF_WANTNUKEWARNING </summary>
    WantNukeWarning = 0x4000,
    /// <summary> WinAPI: FOF_NORECURSEREPARSE </summary>
    NoRecurseReparse = 0x8000,

    /// <summary> Perform the operation silently with no UI. WinAPI: FOF_NO_UI </summary>
    NoUi = Silent | NoConfirmation | NoErrorUi | NoConfirmMkDir
}

/// <summary>
/// Groups magic consts (WinAPI: FO_*).
/// </summary>
public enum FileOperationType : uint
{
    /// <summary> WinAPI: FO_MOVE </summary>
    Move = 0x0001,
    /// <summary> WinAPI: FO_COPY </summary>
    Copy = 0x0002,
    /// <summary> WinAPI: FO_DELETE </summary>
    Delete = 0x0003,
    /// <summary> WinAPI: FO_RENAME </summary>
    Rename = 0x0004
}