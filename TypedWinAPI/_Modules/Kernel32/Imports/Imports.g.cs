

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

	#region #[0] [DeviceIoControl]

		#region #[Import] [DeviceIoControl]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			DeviceIoControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__DeviceIoControl(
					hDevice,
					dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					lpOverlapped
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "DeviceIoControl", ExactSpelling = true)]
			static extern BOOL __DeviceIoControl(
				DeviceHandle hDevice,
				DeviceIoControlCode dwIoControlCode,
				void* lpInBuffer,
				uint nInBufferSize,
				void* lpOutBuffer,
				uint nOutBufferSize,
				uint* lpBytesReturned,
				OVERLAPPED* lpOverlapped
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			DeviceIoControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			DeviceIoControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
				return DeviceIoControl(
					hDevice,
					dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			DeviceIoControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			DiskControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			DiskControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			DiskControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			DiskControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			FsControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			FsControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			FsControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			FsControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			MountMgrControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			MountMgrControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			MountMgrControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			MountMgrControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			StorageControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			StorageControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			StorageControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			StorageControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			VideoControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			VideoControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			uint* lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			VideoControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			OVERLAPPED* lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeviceIoControl(
			DeviceHandle hDevice,
			VideoControlCode dwIoControlCode,
			void* lpInBuffer,
			uint nInBufferSize,
			void* lpOutBuffer,
			uint nOutBufferSize,
			scoped out uint lpBytesReturned,
			ref OVERLAPPED lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpBytesReturned);

			fixed (uint* fixed_lpBytesReturned = &lpBytesReturned)
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return DeviceIoControl(
					hDevice,
					(DeviceIoControlCode)(uint)dwIoControlCode,
					lpInBuffer,
					nInBufferSize,
					lpOutBuffer,
					nOutBufferSize,
					fixed_lpBytesReturned,
					fixed_lpOverlapped
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[0] [Module Loader]

		#region #[Import] [GetModuleHandleW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HMODULE GetModuleHandleW(
			char* lpModuleName
		)
		{
			int __lastError;
            HMODULE __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetModuleHandleW(
					lpModuleName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetModuleHandleW", ExactSpelling = true)]
			static extern HMODULE __GetModuleHandleW(
				char* lpModuleName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HMODULE GetModuleHandleW(
			ReadOnlySpan<char> lpModuleName
		)
		{
			fixed (char* fixed_lpModuleName = lpModuleName)
				return GetModuleHandleW(
					fixed_lpModuleName
				);
		}

		#endregion

		#endregion

		#region #[Import] [LoadLibraryW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HMODULE LoadLibraryW(
			char* lpLibFileName
		)
		{
			int __lastError;
            HMODULE __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__LoadLibraryW(
					lpLibFileName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "LoadLibraryW", ExactSpelling = true)]
			static extern HMODULE __LoadLibraryW(
				char* lpLibFileName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HMODULE LoadLibraryW(
			ReadOnlySpan<char> lpLibFileName
		)
		{
			fixed (char* fixed_lpLibFileName = lpLibFileName)
				return LoadLibraryW(
					fixed_lpLibFileName
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetProcAddress]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void* GetProcAddress(
			HMODULE hModule,
			byte* lpProcName
		)
		{
			int __lastError;
            void* __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetProcAddress(
					hModule,
					lpProcName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetProcAddress", ExactSpelling = true)]
			static extern void* __GetProcAddress(
				HMODULE hModule,
				byte* lpProcName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void* GetProcAddress(
			HMODULE hModule,
			ReadOnlySpan<byte> lpProcName
		)
		{
			fixed (byte* fixed_lpProcName = lpProcName)
				return GetProcAddress(
					hModule,
					fixed_lpProcName
				);
		}

		#endregion

		#endregion

		#region #[Import] [FreeLibrary]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL FreeLibrary(
			HMODULE hLibModule
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__FreeLibrary(
					hLibModule
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "FreeLibrary", ExactSpelling = true)]
			static extern BOOL __FreeLibrary(
				HMODULE hLibModule
			);
		}

		#endregion

	#endregion

	#region #[0] [FileSystem]

	#region #[1] [Create, Delete or Close]

		#region #[Import] [CreateFileW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileHandle CreateFileW(
			char* lpFileName,
			FileAccess dwDesiredAccess,
			FileShare dwShareMode,
			SECURITY_ATTRIBUTES* lpSecurityAttributes,
			CreationDisposition dwCreationDisposition,
			FileAttributes dwFlagsAndAttributes,
			FileHandle hTemplateFile
		)
		{
			int __lastError;
            FileHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__CreateFileW(
					lpFileName,
					dwDesiredAccess,
					dwShareMode,
					lpSecurityAttributes,
					dwCreationDisposition,
					dwFlagsAndAttributes,
					hTemplateFile
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "CreateFileW", ExactSpelling = true)]
			static extern FileHandle __CreateFileW(
				char* lpFileName,
				FileAccess dwDesiredAccess,
				FileShare dwShareMode,
				SECURITY_ATTRIBUTES* lpSecurityAttributes,
				CreationDisposition dwCreationDisposition,
				FileAttributes dwFlagsAndAttributes,
				FileHandle hTemplateFile
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileHandle CreateFileW(
			char* lpFileName,
			FileAccess dwDesiredAccess,
			FileShare dwShareMode,
			scoped in SECURITY_ATTRIBUTES lpSecurityAttributes,
			CreationDisposition dwCreationDisposition,
			FileAttributes dwFlagsAndAttributes,
			FileHandle hTemplateFile
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpSecurityAttributes = &lpSecurityAttributes)
				return CreateFileW(
					lpFileName,
					dwDesiredAccess,
					dwShareMode,
					fixed_lpSecurityAttributes,
					dwCreationDisposition,
					dwFlagsAndAttributes,
					hTemplateFile
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileHandle CreateFileW(
			ReadOnlySpan<char> lpFileName,
			FileAccess dwDesiredAccess,
			FileShare dwShareMode,
			SECURITY_ATTRIBUTES* lpSecurityAttributes,
			CreationDisposition dwCreationDisposition,
			FileAttributes dwFlagsAndAttributes,
			FileHandle hTemplateFile
		)
		{
			fixed (char* fixed_lpFileName = lpFileName)
				return CreateFileW(
					fixed_lpFileName,
					dwDesiredAccess,
					dwShareMode,
					lpSecurityAttributes,
					dwCreationDisposition,
					dwFlagsAndAttributes,
					hTemplateFile
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileHandle CreateFileW(
			ReadOnlySpan<char> lpFileName,
			FileAccess dwDesiredAccess,
			FileShare dwShareMode,
			scoped in SECURITY_ATTRIBUTES lpSecurityAttributes,
			CreationDisposition dwCreationDisposition,
			FileAttributes dwFlagsAndAttributes,
			FileHandle hTemplateFile
		)
		{
			fixed (char* fixed_lpFileName = lpFileName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpSecurityAttributes = &lpSecurityAttributes)
				return CreateFileW(
					fixed_lpFileName,
					dwDesiredAccess,
					dwShareMode,
					fixed_lpSecurityAttributes,
					dwCreationDisposition,
					dwFlagsAndAttributes,
					hTemplateFile
				);
		}

		#endregion

		#endregion

		#region #[Import] [DeleteFileW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeleteFileW(
			char* lpFileName
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__DeleteFileW(
					lpFileName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "DeleteFileW", ExactSpelling = true)]
			static extern BOOL __DeleteFileW(
				char* lpFileName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL DeleteFileW(
			ReadOnlySpan<char> lpFileName
		)
		{
			fixed (char* fixed_lpFileName = lpFileName)
				return DeleteFileW(
					fixed_lpFileName
				);
		}

		#endregion

		#endregion

		#region #[Import] [CreateDirectoryW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateDirectoryW(
			char* lpPathName,
			SECURITY_ATTRIBUTES* lpSecurityAttributes
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__CreateDirectoryW(
					lpPathName,
					lpSecurityAttributes
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "CreateDirectoryW", ExactSpelling = true)]
			static extern BOOL __CreateDirectoryW(
				char* lpPathName,
				SECURITY_ATTRIBUTES* lpSecurityAttributes
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateDirectoryW(
			char* lpPathName,
			scoped in SECURITY_ATTRIBUTES lpSecurityAttributes
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpSecurityAttributes = &lpSecurityAttributes)
				return CreateDirectoryW(
					lpPathName,
					fixed_lpSecurityAttributes
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateDirectoryW(
			ReadOnlySpan<char> lpPathName,
			SECURITY_ATTRIBUTES* lpSecurityAttributes
		)
		{
			fixed (char* fixed_lpPathName = lpPathName)
				return CreateDirectoryW(
					fixed_lpPathName,
					lpSecurityAttributes
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateDirectoryW(
			ReadOnlySpan<char> lpPathName,
			scoped in SECURITY_ATTRIBUTES lpSecurityAttributes
		)
		{
			fixed (char* fixed_lpPathName = lpPathName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpSecurityAttributes = &lpSecurityAttributes)
				return CreateDirectoryW(
					fixed_lpPathName,
					fixed_lpSecurityAttributes
				);
		}

		#endregion

		#endregion

		#region #[Import] [RemoveDirectoryW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL RemoveDirectoryW(
			char* lpPathName
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__RemoveDirectoryW(
					lpPathName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "RemoveDirectoryW", ExactSpelling = true)]
			static extern BOOL __RemoveDirectoryW(
				char* lpPathName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL RemoveDirectoryW(
			ReadOnlySpan<char> lpPathName
		)
		{
			fixed (char* fixed_lpPathName = lpPathName)
				return RemoveDirectoryW(
					fixed_lpPathName
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Settings]

		#region #[Import] [SetFilePointerEx]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL SetFilePointerEx(
			FileHandle hFile,
			long liDistanceToMove,
			long* lpNewFilePointer,
			SeekOrigin dwMoveMethod
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetFilePointerEx(
					hFile,
					liDistanceToMove,
					lpNewFilePointer,
					dwMoveMethod
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetFilePointerEx", ExactSpelling = true)]
			static extern BOOL __SetFilePointerEx(
				FileHandle hFile,
				long liDistanceToMove,
				long* lpNewFilePointer,
				SeekOrigin dwMoveMethod
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL SetFilePointerEx(
			FileHandle hFile,
			long liDistanceToMove,
			scoped out long lpNewFilePointer,
			SeekOrigin dwMoveMethod
		)
		{
			Unsafe.SkipInit(out lpNewFilePointer);

			fixed (long* fixed_lpNewFilePointer = &lpNewFilePointer)
				return SetFilePointerEx(
					hFile,
					liDistanceToMove,
					fixed_lpNewFilePointer,
					dwMoveMethod
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetFileSizeEx]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL GetFileSizeEx(
			FileHandle hFile,
			long* lpFileSize
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetFileSizeEx(
					hFile,
					lpFileSize
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetFileSizeEx", ExactSpelling = true)]
			static extern BOOL __GetFileSizeEx(
				FileHandle hFile,
				long* lpFileSize
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL GetFileSizeEx(
			FileHandle hFile,
			scoped out long lpFileSize
		)
		{
			Unsafe.SkipInit(out lpFileSize);

			fixed (long* fixed_lpFileSize = &lpFileSize)
				return GetFileSizeEx(
					hFile,
					fixed_lpFileSize
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetFileInformationByHandle]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL GetFileInformationByHandle(
			FileHandle hFile,
			BY_HANDLE_FILE_INFORMATION* lpFileInformation
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetFileInformationByHandle(
					hFile,
					lpFileInformation
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetFileInformationByHandle", ExactSpelling = true)]
			static extern BOOL __GetFileInformationByHandle(
				FileHandle hFile,
				BY_HANDLE_FILE_INFORMATION* lpFileInformation
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL GetFileInformationByHandle(
			FileHandle hFile,
			scoped out BY_HANDLE_FILE_INFORMATION lpFileInformation
		)
		{
			Unsafe.SkipInit(out lpFileInformation);

			fixed (BY_HANDLE_FILE_INFORMATION* fixed_lpFileInformation = &lpFileInformation)
				return GetFileInformationByHandle(
					hFile,
					fixed_lpFileInformation
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetFileAttributesW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileAttributes GetFileAttributesW(
			char* lpFileName
		)
		{
			int __lastError;
            FileAttributes __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetFileAttributesW(
					lpFileName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetFileAttributesW", ExactSpelling = true)]
			static extern FileAttributes __GetFileAttributesW(
				char* lpFileName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileAttributes GetFileAttributesW(
			ReadOnlySpan<char> lpFileName
		)
		{
			fixed (char* fixed_lpFileName = lpFileName)
				return GetFileAttributesW(
					fixed_lpFileName
				);
		}

		#endregion

		#endregion

		#region #[Import] [SetFileAttributesW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL SetFileAttributesW(
			char* lpFileName,
			FileAttributes dwFileAttributes
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetFileAttributesW(
					lpFileName,
					dwFileAttributes
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetFileAttributesW", ExactSpelling = true)]
			static extern BOOL __SetFileAttributesW(
				char* lpFileName,
				FileAttributes dwFileAttributes
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL SetFileAttributesW(
			ReadOnlySpan<char> lpFileName,
			FileAttributes dwFileAttributes
		)
		{
			fixed (char* fixed_lpFileName = lpFileName)
				return SetFileAttributesW(
					fixed_lpFileName,
					dwFileAttributes
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Enumeration]

		#region #[Import] [FindFirstFileW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileFindHandle FindFirstFileW(
			char* lpFileName,
			WIN32_FIND_DATAW* lpFindFileData
		)
		{
			int __lastError;
            FileFindHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__FindFirstFileW(
					lpFileName,
					lpFindFileData
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "FindFirstFileW", ExactSpelling = true)]
			static extern FileFindHandle __FindFirstFileW(
				char* lpFileName,
				WIN32_FIND_DATAW* lpFindFileData
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileFindHandle FindFirstFileW(
			char* lpFileName,
			scoped out WIN32_FIND_DATAW lpFindFileData
		)
		{
			Unsafe.SkipInit(out lpFindFileData);

			fixed (WIN32_FIND_DATAW* fixed_lpFindFileData = &lpFindFileData)
				return FindFirstFileW(
					lpFileName,
					fixed_lpFindFileData
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileFindHandle FindFirstFileW(
			ReadOnlySpan<char> lpFileName,
			WIN32_FIND_DATAW* lpFindFileData
		)
		{
			fixed (char* fixed_lpFileName = lpFileName)
				return FindFirstFileW(
					fixed_lpFileName,
					lpFindFileData
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileFindHandle FindFirstFileW(
			ReadOnlySpan<char> lpFileName,
			scoped out WIN32_FIND_DATAW lpFindFileData
		)
		{
			Unsafe.SkipInit(out lpFindFileData);

			fixed (char* fixed_lpFileName = lpFileName)
			fixed (WIN32_FIND_DATAW* fixed_lpFindFileData = &lpFindFileData)
				return FindFirstFileW(
					fixed_lpFileName,
					fixed_lpFindFileData
				);
		}

		#endregion

		#endregion

		#region #[Import] [FindNextFileW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL FindNextFileW(
			FileFindHandle hFindFile,
			WIN32_FIND_DATAW* lpFindFileData
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__FindNextFileW(
					hFindFile,
					lpFindFileData
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "FindNextFileW", ExactSpelling = true)]
			static extern BOOL __FindNextFileW(
				FileFindHandle hFindFile,
				WIN32_FIND_DATAW* lpFindFileData
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL FindNextFileW(
			FileFindHandle hFindFile,
			scoped out WIN32_FIND_DATAW lpFindFileData
		)
		{
			Unsafe.SkipInit(out lpFindFileData);

			fixed (WIN32_FIND_DATAW* fixed_lpFindFileData = &lpFindFileData)
				return FindNextFileW(
					hFindFile,
					fixed_lpFindFileData
				);
		}

		#endregion

		#endregion

		#region #[Import] [FindClose]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL FindClose(
			FileFindHandle hFindFile
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__FindClose(
					hFindFile
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "FindClose", ExactSpelling = true)]
			static extern BOOL __FindClose(
				FileFindHandle hFindFile
			);
		}

		#endregion

	#endregion

	#region #[1] [IO]

		#region #[Import] [ReadFile]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL ReadFile(
			FileHandle hFile,
			void* lpBuffer,
			uint nNumberOfBytesToRead,
			uint* lpNumberOfBytesRead,
			OVERLAPPED* lpOverlapped
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__ReadFile(
					hFile,
					lpBuffer,
					nNumberOfBytesToRead,
					lpNumberOfBytesRead,
					lpOverlapped
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "ReadFile", ExactSpelling = true)]
			static extern BOOL __ReadFile(
				FileHandle hFile,
				void* lpBuffer,
				uint nNumberOfBytesToRead,
				uint* lpNumberOfBytesRead,
				OVERLAPPED* lpOverlapped
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL ReadFile(
			FileHandle hFile,
			void* lpBuffer,
			uint nNumberOfBytesToRead,
			uint* lpNumberOfBytesRead,
			ref OVERLAPPED lpOverlapped
		)
		{
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return ReadFile(
					hFile,
					lpBuffer,
					nNumberOfBytesToRead,
					lpNumberOfBytesRead,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL ReadFile(
			FileHandle hFile,
			void* lpBuffer,
			uint nNumberOfBytesToRead,
			scoped out uint lpNumberOfBytesRead,
			OVERLAPPED* lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpNumberOfBytesRead);

			fixed (uint* fixed_lpNumberOfBytesRead = &lpNumberOfBytesRead)
				return ReadFile(
					hFile,
					lpBuffer,
					nNumberOfBytesToRead,
					fixed_lpNumberOfBytesRead,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL ReadFile(
			FileHandle hFile,
			void* lpBuffer,
			uint nNumberOfBytesToRead,
			scoped out uint lpNumberOfBytesRead,
			ref OVERLAPPED lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpNumberOfBytesRead);

			fixed (uint* fixed_lpNumberOfBytesRead = &lpNumberOfBytesRead)
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return ReadFile(
					hFile,
					lpBuffer,
					nNumberOfBytesToRead,
					fixed_lpNumberOfBytesRead,
					fixed_lpOverlapped
				);
		}

		#endregion

		#endregion

		#region #[Import] [WriteFile]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL WriteFile(
			FileHandle hFile,
			void* lpBuffer,
			uint nNumberOfBytesToWrite,
			uint* lpNumberOfBytesWritten,
			OVERLAPPED* lpOverlapped
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__WriteFile(
					hFile,
					lpBuffer,
					nNumberOfBytesToWrite,
					lpNumberOfBytesWritten,
					lpOverlapped
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "WriteFile", ExactSpelling = true)]
			static extern BOOL __WriteFile(
				FileHandle hFile,
				void* lpBuffer,
				uint nNumberOfBytesToWrite,
				uint* lpNumberOfBytesWritten,
				OVERLAPPED* lpOverlapped
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL WriteFile(
			FileHandle hFile,
			void* lpBuffer,
			uint nNumberOfBytesToWrite,
			uint* lpNumberOfBytesWritten,
			ref OVERLAPPED lpOverlapped
		)
		{
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return WriteFile(
					hFile,
					lpBuffer,
					nNumberOfBytesToWrite,
					lpNumberOfBytesWritten,
					fixed_lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL WriteFile(
			FileHandle hFile,
			void* lpBuffer,
			uint nNumberOfBytesToWrite,
			scoped out uint lpNumberOfBytesWritten,
			OVERLAPPED* lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpNumberOfBytesWritten);

			fixed (uint* fixed_lpNumberOfBytesWritten = &lpNumberOfBytesWritten)
				return WriteFile(
					hFile,
					lpBuffer,
					nNumberOfBytesToWrite,
					fixed_lpNumberOfBytesWritten,
					lpOverlapped
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL WriteFile(
			FileHandle hFile,
			void* lpBuffer,
			uint nNumberOfBytesToWrite,
			scoped out uint lpNumberOfBytesWritten,
			ref OVERLAPPED lpOverlapped
		)
		{
			Unsafe.SkipInit(out lpNumberOfBytesWritten);

			fixed (uint* fixed_lpNumberOfBytesWritten = &lpNumberOfBytesWritten)
			fixed (OVERLAPPED* fixed_lpOverlapped = &lpOverlapped)
				return WriteFile(
					hFile,
					lpBuffer,
					nNumberOfBytesToWrite,
					fixed_lpNumberOfBytesWritten,
					fixed_lpOverlapped
				);
		}

		#endregion

		#endregion

		#region #[Import] [FlushFileBuffers]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL FlushFileBuffers(
			FileHandle hFile
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__FlushFileBuffers(
					hFile
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "FlushFileBuffers", ExactSpelling = true)]
			static extern BOOL __FlushFileBuffers(
				FileHandle hFile
			);
		}

		#endregion

	#endregion

	#endregion

	#region #[0] [Memory Management]

	#region #[1] [Virtual*]

		#region #[Import] [VirtualAlloc]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void* VirtualAlloc(
			void* lpAddress,
			ulong dwSize,
			AllocationType flAllocationType,
			MemoryProtection flProtect
		)
		{
			int __lastError;
            void* __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__VirtualAlloc(
					lpAddress,
					dwSize,
					flAllocationType,
					flProtect
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "VirtualAlloc", ExactSpelling = true)]
			static extern void* __VirtualAlloc(
				void* lpAddress,
				ulong dwSize,
				AllocationType flAllocationType,
				MemoryProtection flProtect
			);
		}

		#endregion

		#region #[Import] [VirtualFree]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL VirtualFree(
			void* lpAddress,
			ulong dwSize,
			FreeType dwFreeType
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__VirtualFree(
					lpAddress,
					dwSize,
					dwFreeType
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "VirtualFree", ExactSpelling = true)]
			static extern BOOL __VirtualFree(
				void* lpAddress,
				ulong dwSize,
				FreeType dwFreeType
			);
		}

		#endregion

		#region #[Import] [VirtualProtect]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL VirtualProtect(
			void* lpAddress,
			ulong dwSize,
			MemoryProtection flNewProtect,
			MemoryProtection* lpflOldProtect
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__VirtualProtect(
					lpAddress,
					dwSize,
					flNewProtect,
					lpflOldProtect
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "VirtualProtect", ExactSpelling = true)]
			static extern BOOL __VirtualProtect(
				void* lpAddress,
				ulong dwSize,
				MemoryProtection flNewProtect,
				MemoryProtection* lpflOldProtect
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL VirtualProtect(
			void* lpAddress,
			ulong dwSize,
			MemoryProtection flNewProtect,
			scoped out MemoryProtection lpflOldProtect
		)
		{
			Unsafe.SkipInit(out lpflOldProtect);

			fixed (MemoryProtection* fixed_lpflOldProtect = &lpflOldProtect)
				return VirtualProtect(
					lpAddress,
					dwSize,
					flNewProtect,
					fixed_lpflOldProtect
				);
		}

		#endregion

		#endregion

		#region #[Import] [VirtualQuery]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong VirtualQuery(
			void* lpAddress,
			MEMORY_BASIC_INFORMATION* lpBuffer,
			ulong dwLength
		)
		{
			int __lastError;
            ulong __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__VirtualQuery(
					lpAddress,
					lpBuffer,
					dwLength
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "VirtualQuery", ExactSpelling = true)]
			static extern ulong __VirtualQuery(
				void* lpAddress,
				MEMORY_BASIC_INFORMATION* lpBuffer,
				ulong dwLength
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ulong VirtualQuery(
			void* lpAddress,
			scoped out MEMORY_BASIC_INFORMATION lpBuffer,
			ulong dwLength
		)
		{
			Unsafe.SkipInit(out lpBuffer);

			fixed (MEMORY_BASIC_INFORMATION* fixed_lpBuffer = &lpBuffer)
				return VirtualQuery(
					lpAddress,
					fixed_lpBuffer,
					dwLength
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Heap*]

		#region #[Import] [GetProcessHeap]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HeapHandle GetProcessHeap(
			
		)
		{
			int __lastError;
            HeapHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetProcessHeap(
					
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetProcessHeap", ExactSpelling = true)]
			static extern HeapHandle __GetProcessHeap(
				
			);
		}

		#endregion

		#region #[Import] [HeapAlloc]

		[DllImport(LibName, EntryPoint = "HeapAlloc", ExactSpelling = true)]
		public static extern void* HeapAlloc(
			HeapHandle hHeap,
			HeapAllocFlags dwFlags,
			ulong dwBytes
		);

		#endregion

		#region #[Import] [HeapFree]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL HeapFree(
			HeapHandle hHeap,
			HeapFreeFlags dwFlags,
			void* lpMem
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__HeapFree(
					hHeap,
					dwFlags,
					lpMem
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "HeapFree", ExactSpelling = true)]
			static extern BOOL __HeapFree(
				HeapHandle hHeap,
				HeapFreeFlags dwFlags,
				void* lpMem
			);
		}

		#endregion

	#endregion

	#endregion

	#region #[0] [Processes & Threads]

	#region #[1] [Processes]

		#region #[Import] [CreateProcessW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "CreateProcessW", ExactSpelling = true)]
			static extern BOOL __CreateProcessW(
				char* lpApplicationName,
				char* lpCommandLine,
				SECURITY_ATTRIBUTES* lpProcessAttributes,
				SECURITY_ATTRIBUTES* lpThreadAttributes,
				BOOL bInheritHandles,
				ProcessCreationFlags dwCreationFlags,
				void* lpEnvironment,
				char* lpCurrentDirectory,
				STARTUPINFOW* lpStartupInfo,
				PROCESS_INFORMATION* lpProcessInformation
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			char* lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					lpProcessInformation
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CreateProcessW(
			ReadOnlySpan<char> lpApplicationName,
			Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			BOOL bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			ReadOnlySpan<char> lpCurrentDirectory,
			scoped in STARTUPINFOW lpStartupInfo,
			scoped out PROCESS_INFORMATION lpProcessInformation
		)
		{
			Unsafe.SkipInit(out lpProcessInformation);

			fixed (char* fixed_lpApplicationName = lpApplicationName)
			fixed (char* fixed_lpCommandLine = lpCommandLine)
			fixed (SECURITY_ATTRIBUTES* fixed_lpProcessAttributes = &lpProcessAttributes)
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (char* fixed_lpCurrentDirectory = lpCurrentDirectory)
			fixed (STARTUPINFOW* fixed_lpStartupInfo = &lpStartupInfo)
			fixed (PROCESS_INFORMATION* fixed_lpProcessInformation = &lpProcessInformation)
				return CreateProcessW(
					fixed_lpApplicationName,
					fixed_lpCommandLine,
					fixed_lpProcessAttributes,
					fixed_lpThreadAttributes,
					bInheritHandles,
					dwCreationFlags,
					lpEnvironment,
					fixed_lpCurrentDirectory,
					fixed_lpStartupInfo,
					fixed_lpProcessInformation
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetCurrentProcess]

		[DllImport(LibName, EntryPoint = "GetCurrentProcess", ExactSpelling = true)]
		public static extern ProcessHandle GetCurrentProcess(
			
		);

		#endregion

		#region #[Import] [GetCurrentProcessId]

		[DllImport(LibName, EntryPoint = "GetCurrentProcessId", ExactSpelling = true)]
		public static extern uint GetCurrentProcessId(
			
		);

		#endregion

		#region #[Import] [TerminateProcess]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL TerminateProcess(
			ProcessHandle hProcess,
			uint uExitCode
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__TerminateProcess(
					hProcess,
					uExitCode
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "TerminateProcess", ExactSpelling = true)]
			static extern BOOL __TerminateProcess(
				ProcessHandle hProcess,
				uint uExitCode
			);
		}

		#endregion

		#region #[Import] [GetExitCodeProcess]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL GetExitCodeProcess(
			ProcessHandle hProcess,
			uint* lpExitCode
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetExitCodeProcess(
					hProcess,
					lpExitCode
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetExitCodeProcess", ExactSpelling = true)]
			static extern BOOL __GetExitCodeProcess(
				ProcessHandle hProcess,
				uint* lpExitCode
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL GetExitCodeProcess(
			ProcessHandle hProcess,
			scoped out uint lpExitCode
		)
		{
			Unsafe.SkipInit(out lpExitCode);

			fixed (uint* fixed_lpExitCode = &lpExitCode)
				return GetExitCodeProcess(
					hProcess,
					fixed_lpExitCode
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Threads]

		#region #[Import] [CreateThread]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ThreadHandle CreateThread(
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			ulong dwStackSize,
			delegate* unmanaged<void*, uint> lpStartAddress,
			void* lpParameter,
			ThreadCreationFlags dwCreationFlags,
			uint* lpThreadId
		)
		{
			int __lastError;
            ThreadHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__CreateThread(
					lpThreadAttributes,
					dwStackSize,
					lpStartAddress,
					lpParameter,
					dwCreationFlags,
					lpThreadId
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "CreateThread", ExactSpelling = true)]
			static extern ThreadHandle __CreateThread(
				SECURITY_ATTRIBUTES* lpThreadAttributes,
				ulong dwStackSize,
				delegate* unmanaged<void*, uint> lpStartAddress,
				void* lpParameter,
				ThreadCreationFlags dwCreationFlags,
				uint* lpThreadId
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ThreadHandle CreateThread(
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			ulong dwStackSize,
			delegate* unmanaged<void*, uint> lpStartAddress,
			void* lpParameter,
			ThreadCreationFlags dwCreationFlags,
			scoped out uint lpThreadId
		)
		{
			Unsafe.SkipInit(out lpThreadId);

			fixed (uint* fixed_lpThreadId = &lpThreadId)
				return CreateThread(
					lpThreadAttributes,
					dwStackSize,
					lpStartAddress,
					lpParameter,
					dwCreationFlags,
					fixed_lpThreadId
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ThreadHandle CreateThread(
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			ulong dwStackSize,
			delegate* unmanaged<void*, uint> lpStartAddress,
			void* lpParameter,
			ThreadCreationFlags dwCreationFlags,
			uint* lpThreadId
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
				return CreateThread(
					fixed_lpThreadAttributes,
					dwStackSize,
					lpStartAddress,
					lpParameter,
					dwCreationFlags,
					lpThreadId
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ThreadHandle CreateThread(
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			ulong dwStackSize,
			delegate* unmanaged<void*, uint> lpStartAddress,
			void* lpParameter,
			ThreadCreationFlags dwCreationFlags,
			scoped out uint lpThreadId
		)
		{
			Unsafe.SkipInit(out lpThreadId);

			fixed (SECURITY_ATTRIBUTES* fixed_lpThreadAttributes = &lpThreadAttributes)
			fixed (uint* fixed_lpThreadId = &lpThreadId)
				return CreateThread(
					fixed_lpThreadAttributes,
					dwStackSize,
					lpStartAddress,
					lpParameter,
					dwCreationFlags,
					fixed_lpThreadId
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetCurrentThread]

		[DllImport(LibName, EntryPoint = "GetCurrentThread", ExactSpelling = true)]
		public static extern ThreadHandle GetCurrentThread(
			
		);

		#endregion

		#region #[Import] [GetCurrentThreadId]

		[DllImport(LibName, EntryPoint = "GetCurrentThreadId", ExactSpelling = true)]
		public static extern uint GetCurrentThreadId(
			
		);

		#endregion

		#region #[Import] [GetExitCodeThread]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL GetExitCodeThread(
			ThreadHandle hThread,
			uint* lpExitCode
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetExitCodeThread(
					hThread,
					lpExitCode
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetExitCodeThread", ExactSpelling = true)]
			static extern BOOL __GetExitCodeThread(
				ThreadHandle hThread,
				uint* lpExitCode
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL GetExitCodeThread(
			ThreadHandle hThread,
			scoped out uint lpExitCode
		)
		{
			Unsafe.SkipInit(out lpExitCode);

			fixed (uint* fixed_lpExitCode = &lpExitCode)
				return GetExitCodeThread(
					hThread,
					fixed_lpExitCode
				);
		}

		#endregion

		#endregion

		#region #[Import] [SuspendThread]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL SuspendThread(
			ThreadHandle hThread
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SuspendThread(
					hThread
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SuspendThread", ExactSpelling = true)]
			static extern BOOL __SuspendThread(
				ThreadHandle hThread
			);
		}

		#endregion

		#region #[Import] [ResumeThread]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL ResumeThread(
			ThreadHandle hThread
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__ResumeThread(
					hThread
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "ResumeThread", ExactSpelling = true)]
			static extern BOOL __ResumeThread(
				ThreadHandle hThread
			);
		}

		#endregion

	#endregion

	#endregion

	#region #[0] [Synchronization]

	#region #[1] [Wait Functions]

		#region #[Import] [WaitForSingleObject]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForSingleObject(
			HANDLE hHandle,
			uint dwMilliseconds
		)
		{
			int __lastError;
            WaitResult __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__WaitForSingleObject(
					hHandle,
					dwMilliseconds
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "WaitForSingleObject", ExactSpelling = true)]
			static extern WaitResult __WaitForSingleObject(
				HANDLE hHandle,
				uint dwMilliseconds
			);
		}

		#endregion

		#region #[Import] [WaitForSingleObjectEx]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForSingleObjectEx(
			HANDLE hHandle,
			uint dwMilliseconds,
			BOOL bAlertable
		)
		{
			int __lastError;
            WaitResult __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__WaitForSingleObjectEx(
					hHandle,
					dwMilliseconds,
					bAlertable
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "WaitForSingleObjectEx", ExactSpelling = true)]
			static extern WaitResult __WaitForSingleObjectEx(
				HANDLE hHandle,
				uint dwMilliseconds,
				BOOL bAlertable
			);
		}

		#endregion

		#region #[Import] [WaitForMultipleObjects]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForMultipleObjects(
			uint nCount,
			HANDLE* lpHandles,
			BOOL bWaitAll,
			uint dwMilliseconds
		)
		{
			int __lastError;
            WaitResult __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__WaitForMultipleObjects(
					nCount,
					lpHandles,
					bWaitAll,
					dwMilliseconds
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "WaitForMultipleObjects", ExactSpelling = true)]
			static extern WaitResult __WaitForMultipleObjects(
				uint nCount,
				HANDLE* lpHandles,
				BOOL bWaitAll,
				uint dwMilliseconds
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForMultipleObjects(
			uint nCount,
			ReadOnlySpan<HANDLE> lpHandles,
			BOOL bWaitAll,
			uint dwMilliseconds
		)
		{
			fixed (HANDLE* fixed_lpHandles = lpHandles)
				return WaitForMultipleObjects(
					nCount,
					fixed_lpHandles,
					bWaitAll,
					dwMilliseconds
				);
		}

		#endregion

		#endregion

		#region #[Import] [WaitForMultipleObjectsEx]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForMultipleObjectsEx(
			uint nCount,
			HANDLE* lpHandles,
			BOOL bWaitAll,
			uint dwMilliseconds,
			BOOL bAlertable
		)
		{
			int __lastError;
            WaitResult __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__WaitForMultipleObjectsEx(
					nCount,
					lpHandles,
					bWaitAll,
					dwMilliseconds,
					bAlertable
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "WaitForMultipleObjectsEx", ExactSpelling = true)]
			static extern WaitResult __WaitForMultipleObjectsEx(
				uint nCount,
				HANDLE* lpHandles,
				BOOL bWaitAll,
				uint dwMilliseconds,
				BOOL bAlertable
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForMultipleObjectsEx(
			uint nCount,
			ReadOnlySpan<HANDLE> lpHandles,
			BOOL bWaitAll,
			uint dwMilliseconds,
			BOOL bAlertable
		)
		{
			fixed (HANDLE* fixed_lpHandles = lpHandles)
				return WaitForMultipleObjectsEx(
					nCount,
					fixed_lpHandles,
					bWaitAll,
					dwMilliseconds,
					bAlertable
				);
		}

		#endregion

		#endregion

		#region #[Import] [SignalObjectAndWait]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult SignalObjectAndWait(
			HANDLE hObjectToSignal,
			HANDLE hObjectToWaitOn,
			uint dwMilliseconds,
			BOOL bAlertable
		)
		{
			int __lastError;
            WaitResult __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SignalObjectAndWait(
					hObjectToSignal,
					hObjectToWaitOn,
					dwMilliseconds,
					bAlertable
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SignalObjectAndWait", ExactSpelling = true)]
			static extern WaitResult __SignalObjectAndWait(
				HANDLE hObjectToSignal,
				HANDLE hObjectToWaitOn,
				uint dwMilliseconds,
				BOOL bAlertable
			);
		}

		#endregion

	#endregion

	#region #[1] [Events]

		#region #[Import] [CreateEventW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle CreateEventW(
			SECURITY_ATTRIBUTES* lpEventAttributes,
			BOOL bManualReset,
			BOOL bInitialState,
			char* lpName
		)
		{
			int __lastError;
            EventHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__CreateEventW(
					lpEventAttributes,
					bManualReset,
					bInitialState,
					lpName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "CreateEventW", ExactSpelling = true)]
			static extern EventHandle __CreateEventW(
				SECURITY_ATTRIBUTES* lpEventAttributes,
				BOOL bManualReset,
				BOOL bInitialState,
				char* lpName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle CreateEventW(
			SECURITY_ATTRIBUTES* lpEventAttributes,
			BOOL bManualReset,
			BOOL bInitialState,
			ReadOnlySpan<char> lpName
		)
		{
			fixed (char* fixed_lpName = lpName)
				return CreateEventW(
					lpEventAttributes,
					bManualReset,
					bInitialState,
					fixed_lpName
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle CreateEventW(
			scoped in SECURITY_ATTRIBUTES lpEventAttributes,
			BOOL bManualReset,
			BOOL bInitialState,
			char* lpName
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpEventAttributes = &lpEventAttributes)
				return CreateEventW(
					fixed_lpEventAttributes,
					bManualReset,
					bInitialState,
					lpName
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle CreateEventW(
			scoped in SECURITY_ATTRIBUTES lpEventAttributes,
			BOOL bManualReset,
			BOOL bInitialState,
			ReadOnlySpan<char> lpName
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpEventAttributes = &lpEventAttributes)
			fixed (char* fixed_lpName = lpName)
				return CreateEventW(
					fixed_lpEventAttributes,
					bManualReset,
					bInitialState,
					fixed_lpName
				);
		}

		#endregion

		#endregion

		#region #[Import] [OpenEventW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle OpenEventW(
			uint dwDesiredAccess,
			BOOL bInheritHandle,
			char* lpName
		)
		{
			int __lastError;
            EventHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__OpenEventW(
					dwDesiredAccess,
					bInheritHandle,
					lpName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "OpenEventW", ExactSpelling = true)]
			static extern EventHandle __OpenEventW(
				uint dwDesiredAccess,
				BOOL bInheritHandle,
				char* lpName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle OpenEventW(
			uint dwDesiredAccess,
			BOOL bInheritHandle,
			ReadOnlySpan<char> lpName
		)
		{
			fixed (char* fixed_lpName = lpName)
				return OpenEventW(
					dwDesiredAccess,
					bInheritHandle,
					fixed_lpName
				);
		}

		#endregion

		#endregion

		#region #[Import] [SetEvent]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL SetEvent(
			EventHandle hEvent
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetEvent(
					hEvent
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetEvent", ExactSpelling = true)]
			static extern BOOL __SetEvent(
				EventHandle hEvent
			);
		}

		#endregion

		#region #[Import] [ResetEvent]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL ResetEvent(
			EventHandle hEvent
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__ResetEvent(
					hEvent
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "ResetEvent", ExactSpelling = true)]
			static extern BOOL __ResetEvent(
				EventHandle hEvent
			);
		}

		#endregion

		#region #[Import] [PulseEvent]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL PulseEvent(
			EventHandle hEvent
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__PulseEvent(
					hEvent
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "PulseEvent", ExactSpelling = true)]
			static extern BOOL __PulseEvent(
				EventHandle hEvent
			);
		}

		#endregion

	#endregion

	#region #[1] [Mutexes]

		#region #[Import] [CreateMutexW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle CreateMutexW(
			SECURITY_ATTRIBUTES* lpMutexAttributes,
			BOOL bInitialOwner,
			char* lpName
		)
		{
			int __lastError;
            MutexHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__CreateMutexW(
					lpMutexAttributes,
					bInitialOwner,
					lpName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "CreateMutexW", ExactSpelling = true)]
			static extern MutexHandle __CreateMutexW(
				SECURITY_ATTRIBUTES* lpMutexAttributes,
				BOOL bInitialOwner,
				char* lpName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle CreateMutexW(
			SECURITY_ATTRIBUTES* lpMutexAttributes,
			BOOL bInitialOwner,
			ReadOnlySpan<char> lpName
		)
		{
			fixed (char* fixed_lpName = lpName)
				return CreateMutexW(
					lpMutexAttributes,
					bInitialOwner,
					fixed_lpName
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle CreateMutexW(
			scoped in SECURITY_ATTRIBUTES lpMutexAttributes,
			BOOL bInitialOwner,
			char* lpName
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpMutexAttributes = &lpMutexAttributes)
				return CreateMutexW(
					fixed_lpMutexAttributes,
					bInitialOwner,
					lpName
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle CreateMutexW(
			scoped in SECURITY_ATTRIBUTES lpMutexAttributes,
			BOOL bInitialOwner,
			ReadOnlySpan<char> lpName
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpMutexAttributes = &lpMutexAttributes)
			fixed (char* fixed_lpName = lpName)
				return CreateMutexW(
					fixed_lpMutexAttributes,
					bInitialOwner,
					fixed_lpName
				);
		}

		#endregion

		#endregion

		#region #[Import] [OpenMutexW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle OpenMutexW(
			uint dwDesiredAccess,
			BOOL bInheritHandle,
			char* lpName
		)
		{
			int __lastError;
            MutexHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__OpenMutexW(
					dwDesiredAccess,
					bInheritHandle,
					lpName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "OpenMutexW", ExactSpelling = true)]
			static extern MutexHandle __OpenMutexW(
				uint dwDesiredAccess,
				BOOL bInheritHandle,
				char* lpName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle OpenMutexW(
			uint dwDesiredAccess,
			BOOL bInheritHandle,
			ReadOnlySpan<char> lpName
		)
		{
			fixed (char* fixed_lpName = lpName)
				return OpenMutexW(
					dwDesiredAccess,
					bInheritHandle,
					fixed_lpName
				);
		}

		#endregion

		#endregion

		#region #[Import] [ReleaseMutex]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL ReleaseMutex(
			MutexHandle hMutex
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__ReleaseMutex(
					hMutex
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "ReleaseMutex", ExactSpelling = true)]
			static extern BOOL __ReleaseMutex(
				MutexHandle hMutex
			);
		}

		#endregion

	#endregion

	#region #[1] [Semaphores]

		#region #[Import] [CreateSemaphoreW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SemaphoreHandle CreateSemaphoreW(
			SECURITY_ATTRIBUTES* lpSemaphoreAttributes,
			int lInitialCount,
			int lMaximumCount,
			char* lpName
		)
		{
			int __lastError;
            SemaphoreHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__CreateSemaphoreW(
					lpSemaphoreAttributes,
					lInitialCount,
					lMaximumCount,
					lpName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "CreateSemaphoreW", ExactSpelling = true)]
			static extern SemaphoreHandle __CreateSemaphoreW(
				SECURITY_ATTRIBUTES* lpSemaphoreAttributes,
				int lInitialCount,
				int lMaximumCount,
				char* lpName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SemaphoreHandle CreateSemaphoreW(
			SECURITY_ATTRIBUTES* lpSemaphoreAttributes,
			int lInitialCount,
			int lMaximumCount,
			ReadOnlySpan<char> lpName
		)
		{
			fixed (char* fixed_lpName = lpName)
				return CreateSemaphoreW(
					lpSemaphoreAttributes,
					lInitialCount,
					lMaximumCount,
					fixed_lpName
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SemaphoreHandle CreateSemaphoreW(
			scoped in SECURITY_ATTRIBUTES lpSemaphoreAttributes,
			int lInitialCount,
			int lMaximumCount,
			char* lpName
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpSemaphoreAttributes = &lpSemaphoreAttributes)
				return CreateSemaphoreW(
					fixed_lpSemaphoreAttributes,
					lInitialCount,
					lMaximumCount,
					lpName
				);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SemaphoreHandle CreateSemaphoreW(
			scoped in SECURITY_ATTRIBUTES lpSemaphoreAttributes,
			int lInitialCount,
			int lMaximumCount,
			ReadOnlySpan<char> lpName
		)
		{
			fixed (SECURITY_ATTRIBUTES* fixed_lpSemaphoreAttributes = &lpSemaphoreAttributes)
			fixed (char* fixed_lpName = lpName)
				return CreateSemaphoreW(
					fixed_lpSemaphoreAttributes,
					lInitialCount,
					lMaximumCount,
					fixed_lpName
				);
		}

		#endregion

		#endregion

		#region #[Import] [OpenSemaphoreW]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SemaphoreHandle OpenSemaphoreW(
			uint dwDesiredAccess,
			BOOL bInheritHandle,
			char* lpName
		)
		{
			int __lastError;
            SemaphoreHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__OpenSemaphoreW(
					dwDesiredAccess,
					bInheritHandle,
					lpName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "OpenSemaphoreW", ExactSpelling = true)]
			static extern SemaphoreHandle __OpenSemaphoreW(
				uint dwDesiredAccess,
				BOOL bInheritHandle,
				char* lpName
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SemaphoreHandle OpenSemaphoreW(
			uint dwDesiredAccess,
			BOOL bInheritHandle,
			ReadOnlySpan<char> lpName
		)
		{
			fixed (char* fixed_lpName = lpName)
				return OpenSemaphoreW(
					dwDesiredAccess,
					bInheritHandle,
					fixed_lpName
				);
		}

		#endregion

		#endregion

		#region #[Import] [ReleaseSemaphore]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL ReleaseSemaphore(
			SemaphoreHandle hSemaphore,
			int lReleaseCount,
			int* lpPreviousCount
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__ReleaseSemaphore(
					hSemaphore,
					lReleaseCount,
					lpPreviousCount
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "ReleaseSemaphore", ExactSpelling = true)]
			static extern BOOL __ReleaseSemaphore(
				SemaphoreHandle hSemaphore,
				int lReleaseCount,
				int* lpPreviousCount
			);
		}
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL ReleaseSemaphore(
			SemaphoreHandle hSemaphore,
			int lReleaseCount,
			scoped out int lpPreviousCount
		)
		{
			Unsafe.SkipInit(out lpPreviousCount);

			fixed (int* fixed_lpPreviousCount = &lpPreviousCount)
				return ReleaseSemaphore(
					hSemaphore,
					lReleaseCount,
					fixed_lpPreviousCount
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Critical Sections]

		#region #[Import] [InitializeCriticalSection]

		[DllImport(LibName, EntryPoint = "InitializeCriticalSection", ExactSpelling = true)]
		public static extern void InitializeCriticalSection(
			CRITICAL_SECTION* lpCriticalSection
		);
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void InitializeCriticalSection(
			out CRITICAL_SECTION lpCriticalSection
		)
		{
			Unsafe.SkipInit(out lpCriticalSection);

			fixed (CRITICAL_SECTION* fixed_lpCriticalSection = &lpCriticalSection)
				InitializeCriticalSection(
					fixed_lpCriticalSection
				);
		}

		#endregion

		#endregion

		#region #[Import] [EnterCriticalSection]

		[DllImport(LibName, EntryPoint = "EnterCriticalSection", ExactSpelling = true)]
		public static extern void EnterCriticalSection(
			CRITICAL_SECTION* lpCriticalSection
		);
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void EnterCriticalSection(
			ref CRITICAL_SECTION lpCriticalSection
		)
		{
			fixed (CRITICAL_SECTION* fixed_lpCriticalSection = &lpCriticalSection)
				EnterCriticalSection(
					fixed_lpCriticalSection
				);
		}

		#endregion

		#endregion

		#region #[Import] [TryEnterCriticalSection]

		[DllImport(LibName, EntryPoint = "TryEnterCriticalSection", ExactSpelling = true)]
		public static extern BOOL TryEnterCriticalSection(
			CRITICAL_SECTION* lpCriticalSection
		);
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL TryEnterCriticalSection(
			ref CRITICAL_SECTION lpCriticalSection
		)
		{
			fixed (CRITICAL_SECTION* fixed_lpCriticalSection = &lpCriticalSection)
				return TryEnterCriticalSection(
					fixed_lpCriticalSection
				);
		}

		#endregion

		#endregion

		#region #[Import] [LeaveCriticalSection]

		[DllImport(LibName, EntryPoint = "LeaveCriticalSection", ExactSpelling = true)]
		public static extern void LeaveCriticalSection(
			CRITICAL_SECTION* lpCriticalSection
		);
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void LeaveCriticalSection(
			ref CRITICAL_SECTION lpCriticalSection
		)
		{
			fixed (CRITICAL_SECTION* fixed_lpCriticalSection = &lpCriticalSection)
				LeaveCriticalSection(
					fixed_lpCriticalSection
				);
		}

		#endregion

		#endregion

		#region #[Import] [DeleteCriticalSection]

		[DllImport(LibName, EntryPoint = "DeleteCriticalSection", ExactSpelling = true)]
		public static extern void DeleteCriticalSection(
			CRITICAL_SECTION* lpCriticalSection
		);
		#region [Variants]

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void DeleteCriticalSection(
			ref CRITICAL_SECTION lpCriticalSection
		)
		{
			fixed (CRITICAL_SECTION* fixed_lpCriticalSection = &lpCriticalSection)
				DeleteCriticalSection(
					fixed_lpCriticalSection
				);
		}

		#endregion

		#endregion

	#endregion

	#endregion

	#region #[0] [Other]

		#region #[Import] [CloseHandle]


		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static BOOL CloseHandle(
			HANDLE hObject
		)
		{
			int __lastError;
            BOOL __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__CloseHandle(
					hObject
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "CloseHandle", ExactSpelling = true)]
			static extern BOOL __CloseHandle(
				HANDLE hObject
			);
		}

		#endregion

	#endregion
}
#nullable disable
