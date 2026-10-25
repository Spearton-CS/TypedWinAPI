using System.Runtime.InteropServices;

using TypedWinAPI.ADVAPI32;
using TypedWinAPI.User32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.Shell32;

public static unsafe partial class Shell32
{
    public const string DLL = "shell32.dll";

    #region Execution and operations

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL ShellExecuteExW(ref SHELLEXECUTEINFOW pExecInfo);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HINSTANCE ShellExecuteW(
        HWND hwnd,
        char* lpOperation,
        char* lpFile,
        char* lpParameters,
        char* lpDirectory,
        ShowWindowCommand nShowCmd);

    [LibraryImport(DLL)]
    public static partial int SHFileOperationW(ref SHFILEOPSTRUCTW lpFileOp);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial HINSTANCE ShellExecuteW(
        HWND hwnd,
        string lpOperation,
        string lpFile,
        string lpParameters,
        string lpDirectory,
        ShowWindowCommand nShowCmd);
#endif

    #endregion

    #region Special folders and Known folders

    [LibraryImport(DLL)]
    public static partial HRESULT SHGetKnownFolderPath(
        in Guid rfid,
        KnownFolderFlags dwFlags,
        TokenHandle hToken,
        out char* ppszPath);

    [LibraryImport(DLL)]
    public static partial HRESULT SHGetFolderPathW(
        HWND hwnd,
        CSIDL csidl,
        TokenHandle hToken,
        SHGetFolderPathFlags dwFlags,
        char* pszPath);

    [LibraryImport(DLL)]
    public static partial BOOL SHGetSpecialFolderPathW(
        HWND hwnd,
        char* pszPath,
        CSIDL csidl,
        BOOL fCreate);

#if ManagedObjects
    [LibraryImport(DLL)]
    public static partial HRESULT SHGetFolderPathW(
        HWND hwnd,
        CSIDL csidl,
        TokenHandle hToken,
        SHGetFolderPathFlags dwFlags,
        [Out] char[] pszPath);
    [LibraryImport(DLL)]
    public static partial BOOL SHGetSpecialFolderPathW(
        HWND hwnd,
        [Out] char[] pszPath,
        CSIDL csidl,
        BOOL fCreate);
#endif

    #endregion
}