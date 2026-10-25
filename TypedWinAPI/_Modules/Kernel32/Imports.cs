using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI.Kernel32;

/// <summary>
/// Provides access for the core Windows kernel functions (kernel32.dll).
/// </summary>
public static unsafe partial class Kernel32
{
    /// <summary>
    /// The name of the native library.
    /// </summary>
    public const string DLL = "kernel32.dll";

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL CloseHandle(Handle hObject);

    #region DeviceIoControl

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL DeviceIoControl(
        DeviceHandle hDevice, DeviceIoControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL DeviceIoControl(
        DeviceHandle hDevice, DiskControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped)
            => DeviceIoControl(hDevice, (DeviceIoControlCode)(uint)dwIoControlCode,
                lpInBuffer, nInBufferSize,
                lpOutBuffer, nOutBufferSize,
                out lpBytesReturned, lpOverlapped);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL DeviceIoControl(
        DeviceHandle hDevice, FsControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped)
            => DeviceIoControl(hDevice, (DeviceIoControlCode)(uint)dwIoControlCode,
                lpInBuffer, nInBufferSize,
                lpOutBuffer, nOutBufferSize,
                out lpBytesReturned, lpOverlapped);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL DeviceIoControl(
        DeviceHandle hDevice, MountMgrControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped)
            => DeviceIoControl(hDevice, (DeviceIoControlCode)(uint)dwIoControlCode,
                lpInBuffer, nInBufferSize,
                lpOutBuffer, nOutBufferSize,
                out lpBytesReturned, lpOverlapped);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL DeviceIoControl(
        DeviceHandle hDevice, StorageControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped)
            => DeviceIoControl(hDevice, (DeviceIoControlCode)(uint)dwIoControlCode,
                lpInBuffer, nInBufferSize,
                lpOutBuffer, nOutBufferSize,
                out lpBytesReturned, lpOverlapped);
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL DeviceIoControl(
        DeviceHandle hDevice, VideoControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped)
            => DeviceIoControl(hDevice, (DeviceIoControlCode)(uint)dwIoControlCode,
                lpInBuffer, nInBufferSize,
                lpOutBuffer, nOutBufferSize,
                out lpBytesReturned, lpOverlapped);

    #endregion

    #region Module Loader

    /// <summary>
    /// Retrieves a module handle for the specified module.
    /// </summary>
    /// <param name="lpModuleName">The name of the loaded module (either a .dll or .exe file).</param>
    /// <returns>A <see cref="Handle"/> to the module, or a null handle if the function fails.</returns>
    [LibraryImport(DLL,  SetLastError = true)]
    public static partial HMODULE GetModuleHandleW(char* lpModuleName);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial HMODULE LoadLibraryW(char* lpLibFileName);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    public static partial void* GetProcAddress(HMODULE hModule, char* lpProcName);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL FreeLibrary(HMODULE hLibModule);

#if ManagedStrings
    /// <summary>
    /// Retrieves a module handle for the specified module using a managed string.
    /// </summary>
    /// <param name="lpModuleName">The name of the loaded module.</param>
    /// <returns>A <see cref="Handle"/> to the module.</returns>
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial HMODULE GetModuleHandleW(string lpModuleName);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial HMODULE LoadLibraryW(string lpLibFileName);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    public static partial void* GetProcAddress(HMODULE hModule, string lpProcName);
#endif

    #endregion

    #region FileSystem

    #region Create & Close

    [LibraryImport(DLL, SetLastError = true)]
    public static partial FileHandle CreateFileW(
        char* lpFileName,
        FileAccess dwDesiredAccess,
        FileShare dwShareMode,
        SECURITY_ATTRIBUTES* lpSecurityAttributes,
        CreationDisposition dwCreationDisposition,
        FileAttributes dwFlagsAndAttributes,
        FileHandle hTemplateFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static FileHandle CreateFileW(
        char* lpFileName,
        FileAccess dwDesiredAccess,
        FileShare dwShareMode,
        in SECURITY_ATTRIBUTES lpSecurityAttributes,
        CreationDisposition dwCreationDisposition,
        FileAttributes dwFlagsAndAttributes,
        FileHandle hTemplateFile)
    {
        fixed (SECURITY_ATTRIBUTES* ptr = &lpSecurityAttributes)
            return CreateFileW(lpFileName, dwDesiredAccess, dwShareMode, ptr, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile);
    }

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL DeleteFileW(char* lpFileName);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL CreateDirectoryW(char* lpPathName, SECURITY_ATTRIBUTES* lpSecurityAttributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL CreateDirectoryW(char* lpPathName, in SECURITY_ATTRIBUTES lpSecurityAttributes)
    {
        fixed (SECURITY_ATTRIBUTES* ptr = &lpSecurityAttributes)
            return CreateDirectoryW(lpPathName, ptr);
    }

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL RemoveDirectoryW(char* lpPathName);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial FileHandle CreateFileW(
        string lpFileName,
        FileAccess dwDesiredAccess,
        FileShare dwShareMode,
        SECURITY_ATTRIBUTES* lpSecurityAttributes,
        CreationDisposition dwCreationDisposition,
        FileAttributes dwFlagsAndAttributes,
        FileHandle hTemplateFile);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static FileHandle CreateFileW(
        string lpFileName,
        FileAccess dwDesiredAccess,
        FileShare dwShareMode,
        in SECURITY_ATTRIBUTES lpSecurityAttributes,
        CreationDisposition dwCreationDisposition,
        FileAttributes dwFlagsAndAttributes,
        FileHandle hTemplateFile)
    {
        fixed (SECURITY_ATTRIBUTES* ptr = &lpSecurityAttributes)
            return CreateFileW(lpFileName, dwDesiredAccess, dwShareMode, ptr, dwCreationDisposition, dwFlagsAndAttributes, hTemplateFile);
    }

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial BOOL DeleteFileW(string lpFileName);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial BOOL CreateDirectoryW(string lpPathName, SECURITY_ATTRIBUTES* lpSecurityAttributes);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL CreateDirectoryW(string lpPathName, in SECURITY_ATTRIBUTES lpSecurityAttributes)
    {
        fixed (SECURITY_ATTRIBUTES* ptr = &lpSecurityAttributes)
            return CreateDirectoryW(lpPathName, ptr);
    }

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial BOOL RemoveDirectoryW(string lpPathName);
#endif

    #endregion

    #region Settings

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL SetFilePointerEx(
        FileHandle hFile,
        long liDistanceToMove,
        long* lpNewFilePointer,
        SeekOrigin dwMoveMethod);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL SetFilePointerEx(
        FileHandle hFile,
        long liDistanceToMove,
        out long lpNewFilePointer,
        SeekOrigin dwMoveMethod)
    {
        fixed (long* ptr = &lpNewFilePointer)
            return SetFilePointerEx(hFile, liDistanceToMove, ptr, dwMoveMethod);
    }

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GetFileSizeEx(FileHandle hFile, out long lpFileSize);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GetFileInformationByHandle(FileHandle hFile, out BY_HANDLE_FILE_INFORMATION lpFileInformation);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial FileAttributes GetFileAttributesW(char* lpFileName);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL SetFileAttributesW(char* lpFileName, FileAttributes dwFileAttributes);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial FileAttributes GetFileAttributesW(string lpFileName);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial BOOL SetFileAttributesW(string lpFileName, FileAttributes dwFileAttributes);
#endif

    #endregion

    #region Enumeration

    [LibraryImport(DLL, SetLastError = true)]
    public static partial FileFindHandle FindFirstFileW(char* lpFileName, out WIN32_FIND_DATAW lpFindFileData);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL FindNextFileW(FileFindHandle hFindFile, out WIN32_FIND_DATAW lpFindFileData);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL FindClose(FileFindHandle hFindFile);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial FileFindHandle FindFirstFileW(string lpFileName, out WIN32_FIND_DATAW lpFindFileData);
#endif

    #endregion

    #region IO

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL ReadFile(
        FileHandle hFile,
        void* lpBuffer,
        uint nNumberOfBytesToRead,
        uint* lpNumberOfBytesRead,
        OVERLAPPED* lpOverlapped);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL WriteFile(
        FileHandle hFile,
        void* lpBuffer,
        uint nNumberOfBytesToWrite,
        uint* lpNumberOfBytesWritten,
        OVERLAPPED* lpOverlapped);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL FlushFileBuffers(FileHandle hFile);

    #endregion

    #endregion

    #region Memory Management

    [LibraryImport(DLL, SetLastError = true)]
    public static partial void* VirtualAlloc(
        void* lpAddress,
        ulong dwSize,
        AllocationType flAllocationType,
        MemoryProtection flProtect);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL VirtualFree(
        void* lpAddress,
        ulong dwSize,
        FreeType dwFreeType);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL VirtualProtect(
        void* lpAddress,
        ulong dwSize,
        MemoryProtection flNewProtect,
        out MemoryProtection lpflOldProtect);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial ulong VirtualQuery(
        void* lpAddress,
        out MEMORY_BASIC_INFORMATION lpBuffer,
        ulong dwLength);

    [LibraryImport(DLL)]
    public static partial Handle GetProcessHeap();

    [LibraryImport(DLL, SetLastError = false)]
    public static partial void* HeapAlloc(
        Handle hHeap,
        uint dwFlags,
        ulong dwBytes);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL HeapFree(
        Handle hHeap,
        uint dwFlags,
        void* lpMem);

    #endregion

    #region Processes & Threads

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL CreateProcessW(
        char* lpApplicationName,
        char* lpCommandLine,
        SECURITY_ATTRIBUTES* lpProcessAttributes,
        SECURITY_ATTRIBUTES* lpThreadAttributes,
        BOOL bInheritHandles,
        ProcessCreationFlags dwCreationFlags,
        void* lpEnvironment,
        char* lpCurrentDirectory,
        STARTUPINFOW* lpStartupInfo,
        PROCESS_INFORMATION* lpProcessInformation);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial ThreadHandle CreateThread(
        SECURITY_ATTRIBUTES* lpThreadAttributes,
        ulong dwStackSize,
        delegate* unmanaged<void*, uint> lpStartAddress,
        void* lpParameter,
        uint dwCreationFlags,
        uint* lpThreadId);

    [LibraryImport(DLL)]
    public static partial ProcessHandle GetCurrentProcess();

    [LibraryImport(DLL)]
    public static partial uint GetCurrentProcessId();

    [LibraryImport(DLL)]
    public static partial ThreadHandle GetCurrentThread();

    [LibraryImport(DLL)]
    public static partial uint GetCurrentThreadId();

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL TerminateProcess(ProcessHandle hProcess, uint uExitCode);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GetExitCodeProcess(ProcessHandle hProcess, out uint lpExitCode);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL GetExitCodeThread(ThreadHandle hThread, out uint lpExitCode);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL SuspendThread(ThreadHandle hThread);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL ResumeThread(ThreadHandle hThread);

#if ManagedObjects && ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial BOOL CreateProcessW(
        string lpApplicationName,
        [In, Out] char[] lpCommandLine,
        SECURITY_ATTRIBUTES* lpProcessAttributes,
        SECURITY_ATTRIBUTES* lpThreadAttributes,
        BOOL bInheritHandles,
        ProcessCreationFlags dwCreationFlags,
        void* lpEnvironment,
        string lpCurrentDirectory,
        STARTUPINFOW* lpStartupInfo,
        PROCESS_INFORMATION* lpProcessInformation);
#endif

    #endregion

    #region Synchronization

    #region Wait Functions

    [LibraryImport(DLL, SetLastError = true)]
    public static partial WaitResult WaitForSingleObject(Handle hHandle, uint dwMilliseconds);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial WaitResult WaitForSingleObjectEx(Handle hHandle, uint dwMilliseconds, BOOL bAlertable);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial WaitResult WaitForMultipleObjects(uint nCount, Handle* lpHandles, BOOL bWaitAll, uint dwMilliseconds);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial WaitResult WaitForMultipleObjectsEx(uint nCount, Handle* lpHandles, BOOL bWaitAll, uint dwMilliseconds, BOOL bAlertable);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial WaitResult SignalObjectAndWait(Handle hObjectToSignal, Handle hObjectToWaitOn, uint dwMilliseconds, BOOL bAlertable);

#if ManagedObjects
    [LibraryImport(DLL, SetLastError = true)]
    public static partial WaitResult WaitForMultipleObjects(uint nCount, [In] Handle[] lpHandles, BOOL bWaitAll, uint dwMilliseconds);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial WaitResult WaitForMultipleObjectsEx(uint nCount, [In] Handle[] lpHandles, BOOL bWaitAll, uint dwMilliseconds, BOOL bAlertable);
#endif

    #endregion

    #region Events

    [LibraryImport(DLL, SetLastError = true)]
    public static partial EventHandle CreateEventW(SECURITY_ATTRIBUTES* lpEventAttributes, BOOL bManualReset, BOOL bInitialState, char* lpName);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial EventHandle OpenEventW(uint dwDesiredAccess, BOOL bInheritHandle, char* lpName);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL SetEvent(EventHandle hEvent);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL ResetEvent(EventHandle hEvent);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL PulseEvent(EventHandle hEvent);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial EventHandle CreateEventW(SECURITY_ATTRIBUTES* lpEventAttributes, BOOL bManualReset, BOOL bInitialState, string lpName);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial EventHandle OpenEventW(uint dwDesiredAccess, BOOL bInheritHandle, string lpName);
#endif

    #endregion

    #region Mutexes

    [LibraryImport(DLL, SetLastError = true)]
    public static partial MutexHandle CreateMutexW(SECURITY_ATTRIBUTES* lpMutexAttributes, BOOL bInitialOwner, char* lpName);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial MutexHandle OpenMutexW(uint dwDesiredAccess, BOOL bInheritHandle, char* lpName);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL ReleaseMutex(MutexHandle hMutex);

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial MutexHandle CreateMutexW(SECURITY_ATTRIBUTES* lpMutexAttributes, BOOL bInitialOwner, string lpName);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial MutexHandle OpenMutexW(uint dwDesiredAccess, BOOL bInheritHandle, string lpName);
#endif

    #endregion

    #region Semaphores

    [LibraryImport(DLL, SetLastError = true)]
    public static partial SemaphoreHandle CreateSemaphoreW(SECURITY_ATTRIBUTES* lpSemaphoreAttributes, int lInitialCount, int lMaximumCount, char* lpName);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial SemaphoreHandle OpenSemaphoreW(uint dwDesiredAccess, BOOL bInheritHandle, char* lpName);

    [LibraryImport(DLL, SetLastError = true)]
    public static partial BOOL ReleaseSemaphore(SemaphoreHandle hSemaphore, int lReleaseCount, int* lpPreviousCount);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL ReleaseSemaphore(SemaphoreHandle hSemaphore, int lReleaseCount, out int lpPreviousCount)
    {
        fixed (int* ptr = &lpPreviousCount)
            return ReleaseSemaphore(hSemaphore, lReleaseCount, ptr);
    }

#if ManagedStrings
    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial SemaphoreHandle CreateSemaphoreW(SECURITY_ATTRIBUTES* lpSemaphoreAttributes, int lInitialCount, int lMaximumCount, string lpName);

    [LibraryImport(DLL, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    public static partial SemaphoreHandle OpenSemaphoreW(uint dwDesiredAccess, BOOL bInheritHandle, string lpName);
#endif

    #endregion

    #region Critical Sections

    [LibraryImport(DLL)]
    public static partial void InitializeCriticalSection(CRITICAL_SECTION* lpCriticalSection);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InitializeCriticalSection(out CRITICAL_SECTION lpCriticalSection)
    {
        fixed (CRITICAL_SECTION* ptr = &lpCriticalSection)
            InitializeCriticalSection(ptr);
    }

    [LibraryImport(DLL)]
    public static partial void EnterCriticalSection(CRITICAL_SECTION* lpCriticalSection);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void EnterCriticalSection(ref CRITICAL_SECTION lpCriticalSection)
    {
        fixed (CRITICAL_SECTION* ptr = &lpCriticalSection)
            EnterCriticalSection(ptr);
    }

    [LibraryImport(DLL)]
    public static partial BOOL TryEnterCriticalSection(CRITICAL_SECTION* lpCriticalSection);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL TryEnterCriticalSection(ref CRITICAL_SECTION lpCriticalSection)
    {
        fixed (CRITICAL_SECTION* ptr = &lpCriticalSection)
            return TryEnterCriticalSection(ptr);
    }

    [LibraryImport(DLL)]
    public static partial void LeaveCriticalSection(CRITICAL_SECTION* lpCriticalSection);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void LeaveCriticalSection(ref CRITICAL_SECTION lpCriticalSection)
    {
        fixed (CRITICAL_SECTION* ptr = &lpCriticalSection)
            LeaveCriticalSection(ptr);
    }

    [LibraryImport(DLL)]
    public static partial void DeleteCriticalSection(CRITICAL_SECTION* lpCriticalSection);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DeleteCriticalSection(ref CRITICAL_SECTION lpCriticalSection)
    {
        fixed (CRITICAL_SECTION* ptr = &lpCriticalSection)
            DeleteCriticalSection(ptr);
    }

    #endregion

    #endregion
}