

#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Kernel32.Imports;

public static unsafe partial class Kernel32
{
	public const string LibName = "kernel32.dll";
	
	#region DeviceIoControl
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL DeviceIoControl(
		DeviceHandle hDevice,
		DeviceIoControlCode dwIoControlCode,
		void* lpInBuffer,
		uint nInBufferSize,
		void* lpOutBuffer,
		uint nOutBufferSize,
		out uint lpBytesReturned,
		OVERLAPPED* lpOverlapped
	);

	#endregion

	#region Module Loader
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial HMODULE GetModuleHandleW(
		char* lpModuleName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial HMODULE GetModuleHandleW(
		string lpModuleName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial HMODULE LoadLibraryW(
		char* lpLibFileName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial HMODULE LoadLibraryW(
		string lpLibFileName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial void* GetProcAddress(
		HMODULE hModule,
		byte* lpProcName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
	public static partial void* GetProcAddress(
		HMODULE hModule,
		string lpProcName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL FreeLibrary(
		HMODULE hLibModule
	);

	#endregion

	#region FileSystem
	
	#region Create, Delete or Close
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial FileHandle CreateFileW(
		char* lpFileName,
		FileAccess dwDesiredAccess,
		FileShare dwShareMode,
		SECURITY_ATTRIBUTES* lpSecurityAttributes,
		CreationDisposition dwCreationDisposition,
		FileAttributes dwFlagsAndAttributes,
		FileHandle hTemplateFile
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial FileHandle CreateFileW(
		string lpFileName,
		FileAccess dwDesiredAccess,
		FileShare dwShareMode,
		SECURITY_ATTRIBUTES* lpSecurityAttributes,
		CreationDisposition dwCreationDisposition,
		FileAttributes dwFlagsAndAttributes,
		FileHandle hTemplateFile
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial FileHandle CreateFileW(
		char* lpFileName,
		FileAccess dwDesiredAccess,
		FileShare dwShareMode,
		scoped in SECURITY_ATTRIBUTES lpSecurityAttributes,
		CreationDisposition dwCreationDisposition,
		FileAttributes dwFlagsAndAttributes,
		FileHandle hTemplateFile
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial FileHandle CreateFileW(
		string lpFileName,
		FileAccess dwDesiredAccess,
		FileShare dwShareMode,
		scoped in SECURITY_ATTRIBUTES lpSecurityAttributes,
		CreationDisposition dwCreationDisposition,
		FileAttributes dwFlagsAndAttributes,
		FileHandle hTemplateFile
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL DeleteFileW(
		char* lpFileName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial BOOL DeleteFileW(
		string lpFileName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL CreateDirectoryW(
		char* lpPathName,
		SECURITY_ATTRIBUTES* lpSecurityAttributes
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial BOOL CreateDirectoryW(
		string lpPathName,
		SECURITY_ATTRIBUTES* lpSecurityAttributes
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL CreateDirectoryW(
		char* lpPathName,
		scoped in SECURITY_ATTRIBUTES lpSecurityAttributes
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial BOOL CreateDirectoryW(
		string lpPathName,
		scoped in SECURITY_ATTRIBUTES lpSecurityAttributes
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL RemoveDirectoryW(
		char* lpPathName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial BOOL RemoveDirectoryW(
		string lpPathName
	);

#endif

	#endregion

	#region Settings
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL SetFilePointerEx(
		FileHandle hFile,
		long liDistanceToMove,
		long* lpNewFilePointer,
		SeekOrigin dwMoveMethod
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL SetFilePointerEx(
		FileHandle hFile,
		long liDistanceToMove,
		out long lpNewFilePointer,
		SeekOrigin dwMoveMethod
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL GetFileSizeEx(
		FileHandle hFile,
		out long lpFileSize
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL GetFileInformationByHandle(
		FileHandle hFile,
		out BY_HANDLE_FILE_INFORMATION lpFileInformation
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial FileAttributes GetFileAttributesW(
		char* lpFileName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial FileAttributes GetFileAttributesW(
		string lpFileName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL SetFileAttributesW(
		char* lpFileName,
		FileAttributes dwFileAttributes
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial BOOL SetFileAttributesW(
		string lpFileName,
		FileAttributes dwFileAttributes
	);

#endif

	#endregion

	#region Enumeration
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial FileFindHandle FindFirstFileW(
		char* lpFileName,
		out WIN32_FIND_DATAW lpFindFileData
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial FileFindHandle FindFirstFileW(
		string lpFileName,
		out WIN32_FIND_DATAW lpFindFileData
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL FindNextFileW(
		FileFindHandle hFindFile,
		out WIN32_FIND_DATAW lpFindFileData
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL FindClose(
		FileFindHandle hFindFile
	);

	#endregion

	#region IO
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL ReadFile(
		FileHandle hFile,
		void* lpBuffer,
		uint nNumberOfBytesToRead,
		uint* lpNumberOfBytesRead,
		OVERLAPPED* lpOverlapped
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL ReadFile(
		FileHandle hFile,
		void* lpBuffer,
		uint nNumberOfBytesToRead,
		out uint lpNumberOfBytesRead,
		OVERLAPPED* lpOverlapped
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL WriteFile(
		FileHandle hFile,
		void* lpBuffer,
		uint nNumberOfBytesToWrite,
		uint* lpNumberOfBytesWritten,
		OVERLAPPED* lpOverlapped
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL WriteFile(
		FileHandle hFile,
		void* lpBuffer,
		uint nNumberOfBytesToWrite,
		out uint lpNumberOfBytesWritten,
		OVERLAPPED* lpOverlapped
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL FlushFileBuffers(
		FileHandle hFile
	);

	#endregion

	#endregion

	#region Memory Management
	
	#region Virtual*
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial void* VirtualAlloc(
		void* lpAddress,
		ulong dwSize,
		AllocationType flAllocationType,
		MemoryProtection flProtect
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL VirtualFree(
		void* lpAddress,
		ulong dwSize,
		FreeType dwFreeType
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL VirtualProtect(
		void* lpAddress,
		ulong dwSize,
		MemoryProtection flNewProtect,
		out MemoryProtection lpflOldProtect
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial ulong VirtualQuery(
		void* lpAddress,
		out MEMORY_BASIC_INFORMATION lpBuffer,
		ulong dwLength
	);

	#endregion

	#region Heap*
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial HeapHandle GetProcessHeap(
	);

	[LibraryImport(LibName)]
	public static partial void* HeapAlloc(
		HeapHandle hHeap,
		HeapAllocFlags dwFlags,
		ulong dwBytes
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL HeapFree(
		HeapHandle hHeap,
		HeapFreeFlags dwFlags,
		void* lpMem
	);

	#endregion

	#endregion

	#region Processes & Threads
	
	#region Processes
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL CreateProcessW(
		char* lpApplicationName,
		char* lpCommandLine,
		SECURITY_ATTRIBUTES* lpProcessAttributes,
		SECURITY_ATTRIBUTES* lpThreadAttributes,
		BOOL bInheritHandles,
		ProcessCreationFlags dwCreationFlags,
		void* lpEnvironment,
		char* lpCurrentDirectory,
		scoped in STARTUPINFOW lpStartupInfo,
		out PROCESS_INFORMATION lpProcessInformation
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial BOOL CreateProcessW(
		string lpApplicationName,
		Span<char> lpCommandLine,
		SECURITY_ATTRIBUTES* lpProcessAttributes,
		SECURITY_ATTRIBUTES* lpThreadAttributes,
		BOOL bInheritHandles,
		ProcessCreationFlags dwCreationFlags,
		void* lpEnvironment,
		string lpCurrentDirectory,
		scoped in STARTUPINFOW lpStartupInfo,
		out PROCESS_INFORMATION lpProcessInformation
	);

#endif

	[LibraryImport(LibName)]
	public static partial ProcessHandle GetCurrentProcess(
	);

	[LibraryImport(LibName)]
	public static partial uint GetCurrentProcessId(
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL TerminateProcess(
		ProcessHandle hProcess,
		uint uExitCode
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL GetExitCodeProcess(
		ProcessHandle hProcess,
		out uint lpExitCode
	);

	#endregion

	#region Threads
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial ThreadHandle CreateThread(
		SECURITY_ATTRIBUTES* lpThreadAttributes,
		ulong dwStackSize,
		delegate* unmanaged<void*, uint> lpStartAddress,
		void* lpParameter,
		ThreadCreationFlags dwCreationFlags,
		uint* lpThreadId
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial ThreadHandle CreateThread(
		SECURITY_ATTRIBUTES* lpThreadAttributes,
		ulong dwStackSize,
		delegate* unmanaged<void*, uint> lpStartAddress,
		void* lpParameter,
		ThreadCreationFlags dwCreationFlags,
		out uint lpThreadId
	);

	[LibraryImport(LibName)]
	public static partial ThreadHandle GetCurrentThread(
	);

	[LibraryImport(LibName)]
	public static partial uint GetCurrentThreadId(
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL GetExitCodeThread(
		ThreadHandle hThread,
		out uint lpExitCode
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL SuspendThread(
		ThreadHandle hThread
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL ResumeThread(
		ThreadHandle hThread
	);

	#endregion

	#endregion

	#region Synchronization
	
	#region Wait Functions
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial WaitResult WaitForSingleObject(
		HANDLE hHandle,
		uint dwMilliseconds
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial WaitResult WaitForSingleObjectEx(
		HANDLE hHandle,
		uint dwMilliseconds,
		BOOL bAlertable
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial WaitResult WaitForMultipleObjects(
		uint nCount,
		HANDLE* lpHandles,
		BOOL bWaitAll,
		uint dwMilliseconds
	);

#if ManagedObjects

	[LibraryImport(LibName, SetLastError = true)]
	public static partial WaitResult WaitForMultipleObjects(
		uint nCount,
		[In] HANDLE[] lpHandles,
		BOOL bWaitAll,
		uint dwMilliseconds
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial WaitResult WaitForMultipleObjectsEx(
		uint nCount,
		HANDLE* lpHandles,
		BOOL bWaitAll,
		uint dwMilliseconds,
		BOOL bAlertable
	);

#if ManagedObjects

	[LibraryImport(LibName, SetLastError = true)]
	public static partial WaitResult WaitForMultipleObjectsEx(
		uint nCount,
		[In] HANDLE[] lpHandles,
		BOOL bWaitAll,
		uint dwMilliseconds,
		BOOL bAlertable
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial WaitResult SignalObjectAndWait(
		HANDLE hObjectToSignal,
		HANDLE hObjectToWaitOn,
		uint dwMilliseconds,
		BOOL bAlertable
	);

	#endregion

	#region Events
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial EventHandle CreateEventW(
		SECURITY_ATTRIBUTES* lpEventAttributes,
		BOOL bManualReset,
		BOOL bInitialState,
		char* lpName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial EventHandle CreateEventW(
		SECURITY_ATTRIBUTES* lpEventAttributes,
		BOOL bManualReset,
		BOOL bInitialState,
		string lpName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial EventHandle OpenEventW(
		uint dwDesiredAccess,
		BOOL bInheritHandle,
		char* lpName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial EventHandle OpenEventW(
		uint dwDesiredAccess,
		BOOL bInheritHandle,
		string lpName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL SetEvent(
		EventHandle hEvent
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL ResetEvent(
		EventHandle hEvent
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL PulseEvent(
		EventHandle hEvent
	);

	#endregion

	#region Mutexes
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial MutexHandle CreateMutexW(
		SECURITY_ATTRIBUTES* lpMutexAttributes,
		BOOL bInitialOwner,
		char* lpName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial MutexHandle CreateMutexW(
		SECURITY_ATTRIBUTES* lpMutexAttributes,
		BOOL bInitialOwner,
		string lpName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial MutexHandle OpenMutexW(
		uint dwDesiredAccess,
		BOOL bInheritHandle,
		char* lpName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial MutexHandle OpenMutexW(
		uint dwDesiredAccess,
		BOOL bInheritHandle,
		string lpName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL ReleaseMutex(
		MutexHandle hMutex
	);

	#endregion

	#region Semaphores
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial SemaphoreHandle CreateSemaphoreW(
		SECURITY_ATTRIBUTES* lpSemaphoreAttributes,
		int lInitialCount,
		int lMaximumCount,
		char* lpName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial SemaphoreHandle CreateSemaphoreW(
		SECURITY_ATTRIBUTES* lpSemaphoreAttributes,
		int lInitialCount,
		int lMaximumCount,
		string lpName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial SemaphoreHandle OpenSemaphoreW(
		uint dwDesiredAccess,
		BOOL bInheritHandle,
		char* lpName
	);

#if ManagedStrings

	[LibraryImport(LibName, SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	public static partial SemaphoreHandle OpenSemaphoreW(
		uint dwDesiredAccess,
		BOOL bInheritHandle,
		string lpName
	);

#endif

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL ReleaseSemaphore(
		SemaphoreHandle hSemaphore,
		int lReleaseCount,
		int* lpPreviousCount
	);

	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL ReleaseSemaphore(
		SemaphoreHandle hSemaphore,
		int lReleaseCount,
		out int lpPreviousCount
	);

	#endregion

	#region Critical Sections
	
	[LibraryImport(LibName)]
	public static partial void InitializeCriticalSection(
		CRITICAL_SECTION* lpCriticalSection
	);

	[LibraryImport(LibName)]
	public static partial void InitializeCriticalSection(
		out CRITICAL_SECTION lpCriticalSection
	);

	[LibraryImport(LibName)]
	public static partial void EnterCriticalSection(
		CRITICAL_SECTION* lpCriticalSection
	);

	[LibraryImport(LibName)]
	public static partial void EnterCriticalSection(
		scoped ref CRITICAL_SECTION lpCriticalSection
	);

	[LibraryImport(LibName)]
	public static partial BOOL TryEnterCriticalSection(
		CRITICAL_SECTION* lpCriticalSection
	);

	[LibraryImport(LibName)]
	public static partial BOOL TryEnterCriticalSection(
		scoped ref CRITICAL_SECTION lpCriticalSection
	);

	[LibraryImport(LibName)]
	public static partial void LeaveCriticalSection(
		CRITICAL_SECTION* lpCriticalSection
	);

	[LibraryImport(LibName)]
	public static partial void LeaveCriticalSection(
		scoped ref CRITICAL_SECTION lpCriticalSection
	);

	[LibraryImport(LibName)]
	public static partial void DeleteCriticalSection(
		CRITICAL_SECTION* lpCriticalSection
	);

	[LibraryImport(LibName)]
	public static partial void DeleteCriticalSection(
		scoped ref CRITICAL_SECTION lpCriticalSection
	);

	#endregion

	#endregion

	#region Other
	
	[LibraryImport(LibName, SetLastError = true)]
	public static partial BOOL CloseHandle(
		HANDLE hObject
	);

	#endregion
}
#nullable disable
