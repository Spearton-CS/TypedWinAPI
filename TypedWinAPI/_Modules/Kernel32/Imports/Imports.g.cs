

#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Kernel32;

/// <summary>
/// API imports from <![CDATA[kernel32.dll]]>
/// </summary>
public static unsafe partial class Kernel32
{
	public const string LibName = "kernel32.dll";

	#region #[0] [DeviceIoControl]

		#region #[Import] [DeviceIoControl]


		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
            Bool32 __retVal;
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
			static extern Bool32 __DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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
		/// <summary>
		/// <![CDATA[DeviceIoControl]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hDevice">[Value] </param>
		/// <param name="dwIoControlCode">[Value] </param>
		/// <param name="lpInBuffer">[Pointer] [Optional] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nInBufferSize">[Value] </param>
		/// <param name="lpOutBuffer">[Pointer] [Optional] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nOutBufferSize">[Value] </param>
		/// <param name="lpBytesReturned">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeviceIoControl(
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


		/// <summary>
		/// Does not increment the module reference count.
		/// </summary>
		/// <param name="lpModuleName">[String] [Utf16] [Optional] [In] Null-terminated. If null, returns handle to current executable.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ModuleHandle GetModuleHandleW(
			char* lpModuleName
		)
		{
			int __lastError;
            ModuleHandle __retVal;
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
			static extern ModuleHandle __GetModuleHandleW(
				char* lpModuleName
			);
		}

		#region [Variants]
		/// <summary>
		/// Does not increment the module reference count.
		/// </summary>
		/// <param name="lpModuleName">[String] [Utf16] [Optional] [In] Null-terminated. If null, returns handle to current executable.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ModuleHandle GetModuleHandleW(
			scoped ReadOnlySpan<char> lpModuleName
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


		/// <summary>
		/// <![CDATA[LoadLibraryW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpLibFileName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ModuleHandle LoadLibraryW(
			char* lpLibFileName
		)
		{
			int __lastError;
            ModuleHandle __retVal;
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
			static extern ModuleHandle __LoadLibraryW(
				char* lpLibFileName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[LoadLibraryW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpLibFileName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static ModuleHandle LoadLibraryW(
			scoped ReadOnlySpan<char> lpLibFileName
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


		/// <summary>
		/// <![CDATA[GetProcAddress]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hModule">[Value] </param>
		/// <param name="lpProcName">[String] [Utf8] [In] Null-terminated, or ordinal in low-order word (high-order word must be 0).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void* GetProcAddress(
			ModuleHandle hModule,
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
				ModuleHandle hModule,
				byte* lpProcName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetProcAddress]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hModule">[Value] </param>
		/// <param name="lpProcName">[String] [Utf8] [In] Null-terminated, or ordinal in low-order word (high-order word must be 0).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void* GetProcAddress(
			ModuleHandle hModule,
			scoped ReadOnlySpan<byte> lpProcName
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


		/// <summary>
		/// <![CDATA[FreeLibrary]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hLibModule">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 FreeLibrary(
			ModuleHandle hLibModule
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __FreeLibrary(
				ModuleHandle hLibModule
			);
		}

		#endregion

	#endregion

	#region #[0] [FileSystem]

	#region #[1] [Create, Delete or Close]

		#region #[Import] [CreateFileW]


		/// <summary>
		/// <![CDATA[CreateFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="dwDesiredAccess">[Value] </param>
		/// <param name="dwShareMode">[Value] </param>
		/// <param name="lpSecurityAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="dwCreationDisposition">[Value] </param>
		/// <param name="dwFlagsAndAttributes">[Value] </param>
		/// <param name="hTemplateFile">[Value] Optional. Must have GENERIC_READ access.</param>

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
		/// <summary>
		/// <![CDATA[CreateFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="dwDesiredAccess">[Value] </param>
		/// <param name="dwShareMode">[Value] </param>
		/// <param name="lpSecurityAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="dwCreationDisposition">[Value] </param>
		/// <param name="dwFlagsAndAttributes">[Value] </param>
		/// <param name="hTemplateFile">[Value] Optional. Must have GENERIC_READ access.</param>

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
		/// <summary>
		/// <![CDATA[CreateFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="dwDesiredAccess">[Value] </param>
		/// <param name="dwShareMode">[Value] </param>
		/// <param name="lpSecurityAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="dwCreationDisposition">[Value] </param>
		/// <param name="dwFlagsAndAttributes">[Value] </param>
		/// <param name="hTemplateFile">[Value] Optional. Must have GENERIC_READ access.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileHandle CreateFileW(
			scoped ReadOnlySpan<char> lpFileName,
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
		/// <summary>
		/// <![CDATA[CreateFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="dwDesiredAccess">[Value] </param>
		/// <param name="dwShareMode">[Value] </param>
		/// <param name="lpSecurityAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="dwCreationDisposition">[Value] </param>
		/// <param name="dwFlagsAndAttributes">[Value] </param>
		/// <param name="hTemplateFile">[Value] Optional. Must have GENERIC_READ access.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileHandle CreateFileW(
			scoped ReadOnlySpan<char> lpFileName,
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


		/// <summary>
		/// <![CDATA[DeleteFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeleteFileW(
			char* lpFileName
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __DeleteFileW(
				char* lpFileName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[DeleteFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DeleteFileW(
			scoped ReadOnlySpan<char> lpFileName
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


		/// <summary>
		/// <![CDATA[CreateDirectoryW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpPathName">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpSecurityAttributes">[Pointer] [Optional] [In] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateDirectoryW(
			char* lpPathName,
			SECURITY_ATTRIBUTES* lpSecurityAttributes
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __CreateDirectoryW(
				char* lpPathName,
				SECURITY_ATTRIBUTES* lpSecurityAttributes
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[CreateDirectoryW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpPathName">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpSecurityAttributes">[Pointer] [Optional] [In] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateDirectoryW(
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
		/// <summary>
		/// <![CDATA[CreateDirectoryW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpPathName">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpSecurityAttributes">[Pointer] [Optional] [In] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateDirectoryW(
			scoped ReadOnlySpan<char> lpPathName,
			SECURITY_ATTRIBUTES* lpSecurityAttributes
		)
		{
			fixed (char* fixed_lpPathName = lpPathName)
				return CreateDirectoryW(
					fixed_lpPathName,
					lpSecurityAttributes
				);
		}
		/// <summary>
		/// <![CDATA[CreateDirectoryW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpPathName">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpSecurityAttributes">[Pointer] [Optional] [In] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateDirectoryW(
			scoped ReadOnlySpan<char> lpPathName,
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


		/// <summary>
		/// <![CDATA[RemoveDirectoryW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpPathName">[String] [Utf16] [In] Null-terminated. Directory must be empty.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 RemoveDirectoryW(
			char* lpPathName
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __RemoveDirectoryW(
				char* lpPathName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[RemoveDirectoryW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpPathName">[String] [Utf16] [In] Null-terminated. Directory must be empty.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 RemoveDirectoryW(
			scoped ReadOnlySpan<char> lpPathName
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


		/// <summary>
		/// <![CDATA[SetFilePointerEx]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="liDistanceToMove">[Value] </param>
		/// <param name="lpNewFilePointer">[Pointer] [Optional] [Out] </param>
		/// <param name="dwMoveMethod">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetFilePointerEx(
			FileHandle hFile,
			long liDistanceToMove,
			long* lpNewFilePointer,
			SeekOrigin dwMoveMethod
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __SetFilePointerEx(
				FileHandle hFile,
				long liDistanceToMove,
				long* lpNewFilePointer,
				SeekOrigin dwMoveMethod
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[SetFilePointerEx]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="liDistanceToMove">[Value] </param>
		/// <param name="lpNewFilePointer">[Pointer] [Optional] [Out] </param>
		/// <param name="dwMoveMethod">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetFilePointerEx(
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


		/// <summary>
		/// <![CDATA[GetFileSizeEx]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpFileSize">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetFileSizeEx(
			FileHandle hFile,
			long* lpFileSize
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __GetFileSizeEx(
				FileHandle hFile,
				long* lpFileSize
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetFileSizeEx]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpFileSize">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetFileSizeEx(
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


		/// <summary>
		/// <![CDATA[GetFileInformationByHandle]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpFileInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetFileInformationByHandle(
			FileHandle hFile,
			BY_HANDLE_FILE_INFORMATION* lpFileInformation
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __GetFileInformationByHandle(
				FileHandle hFile,
				BY_HANDLE_FILE_INFORMATION* lpFileInformation
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetFileInformationByHandle]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpFileInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetFileInformationByHandle(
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


		/// <summary>
		/// <![CDATA[GetFileAttributesW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated.</param>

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
		/// <summary>
		/// <![CDATA[GetFileAttributesW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileAttributes GetFileAttributesW(
			scoped ReadOnlySpan<char> lpFileName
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


		/// <summary>
		/// <![CDATA[SetFileAttributesW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="dwFileAttributes">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetFileAttributesW(
			char* lpFileName,
			FileAttributes dwFileAttributes
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __SetFileAttributesW(
				char* lpFileName,
				FileAttributes dwFileAttributes
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[SetFileAttributesW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="dwFileAttributes">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetFileAttributesW(
			scoped ReadOnlySpan<char> lpFileName,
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


		/// <summary>
		/// <![CDATA[FindFirstFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated. Supports wildcards (* and ?).</param>
		/// <param name="lpFindFileData">[Pointer] [Out] </param>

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
		/// <summary>
		/// <![CDATA[FindFirstFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated. Supports wildcards (* and ?).</param>
		/// <param name="lpFindFileData">[Pointer] [Out] </param>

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
		/// <summary>
		/// <![CDATA[FindFirstFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated. Supports wildcards (* and ?).</param>
		/// <param name="lpFindFileData">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileFindHandle FindFirstFileW(
			scoped ReadOnlySpan<char> lpFileName,
			WIN32_FIND_DATAW* lpFindFileData
		)
		{
			fixed (char* fixed_lpFileName = lpFileName)
				return FindFirstFileW(
					fixed_lpFileName,
					lpFindFileData
				);
		}
		/// <summary>
		/// <![CDATA[FindFirstFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpFileName">[String] [Utf16] [In] Null-terminated. Supports wildcards (* and ?).</param>
		/// <param name="lpFindFileData">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static FileFindHandle FindFirstFileW(
			scoped ReadOnlySpan<char> lpFileName,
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


		/// <summary>
		/// <![CDATA[FindNextFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFindFile">[Value] </param>
		/// <param name="lpFindFileData">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 FindNextFileW(
			FileFindHandle hFindFile,
			WIN32_FIND_DATAW* lpFindFileData
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __FindNextFileW(
				FileFindHandle hFindFile,
				WIN32_FIND_DATAW* lpFindFileData
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[FindNextFileW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFindFile">[Value] </param>
		/// <param name="lpFindFileData">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 FindNextFileW(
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


		/// <summary>
		/// <![CDATA[FindClose]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFindFile">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 FindClose(
			FileFindHandle hFindFile
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __FindClose(
				FileFindHandle hFindFile
			);
		}

		#endregion

	#endregion

	#region #[1] [IO]

		#region #[Import] [ReadFile]


		/// <summary>
		/// <![CDATA[ReadFile]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpBuffer">[Array] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nNumberOfBytesToRead">[Value] </param>
		/// <param name="lpNumberOfBytesRead">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ReadFile(
			FileHandle hFile,
			void* lpBuffer,
			uint nNumberOfBytesToRead,
			uint* lpNumberOfBytesRead,
			OVERLAPPED* lpOverlapped
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __ReadFile(
				FileHandle hFile,
				void* lpBuffer,
				uint nNumberOfBytesToRead,
				uint* lpNumberOfBytesRead,
				OVERLAPPED* lpOverlapped
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[ReadFile]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpBuffer">[Array] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nNumberOfBytesToRead">[Value] </param>
		/// <param name="lpNumberOfBytesRead">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ReadFile(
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
		/// <summary>
		/// <![CDATA[ReadFile]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpBuffer">[Array] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nNumberOfBytesToRead">[Value] </param>
		/// <param name="lpNumberOfBytesRead">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ReadFile(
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
		/// <summary>
		/// <![CDATA[ReadFile]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpBuffer">[Array] [Escapes] [Out] Must remain pinned until async I/O completes.</param>
		/// <param name="nNumberOfBytesToRead">[Value] </param>
		/// <param name="lpNumberOfBytesRead">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ReadFile(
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


		/// <summary>
		/// <![CDATA[WriteFile]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpBuffer">[Array] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nNumberOfBytesToWrite">[Value] </param>
		/// <param name="lpNumberOfBytesWritten">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 WriteFile(
			FileHandle hFile,
			void* lpBuffer,
			uint nNumberOfBytesToWrite,
			uint* lpNumberOfBytesWritten,
			OVERLAPPED* lpOverlapped
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __WriteFile(
				FileHandle hFile,
				void* lpBuffer,
				uint nNumberOfBytesToWrite,
				uint* lpNumberOfBytesWritten,
				OVERLAPPED* lpOverlapped
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[WriteFile]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpBuffer">[Array] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nNumberOfBytesToWrite">[Value] </param>
		/// <param name="lpNumberOfBytesWritten">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 WriteFile(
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
		/// <summary>
		/// <![CDATA[WriteFile]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpBuffer">[Array] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nNumberOfBytesToWrite">[Value] </param>
		/// <param name="lpNumberOfBytesWritten">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 WriteFile(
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
		/// <summary>
		/// <![CDATA[WriteFile]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>
		/// <param name="lpBuffer">[Array] [Escapes] [In] Must remain pinned until async I/O completes.</param>
		/// <param name="nNumberOfBytesToWrite">[Value] </param>
		/// <param name="lpNumberOfBytesWritten">[Pointer] [Optional] [Out] Required if lpOverlapped is null.</param>
		/// <param name="lpOverlapped">[Pointer] [Optional] [Escapes] [InOut] Must remain pinned until async I/O completes.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 WriteFile(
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


		/// <summary>
		/// <![CDATA[FlushFileBuffers]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hFile">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 FlushFileBuffers(
			FileHandle hFile
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __FlushFileBuffers(
				FileHandle hFile
			);
		}

		#endregion

	#endregion

	#endregion

	#region #[0] [Memory Management]

	#region #[1] [Virtual*]

		#region #[Import] [VirtualAlloc]


		/// <summary>
		/// <![CDATA[VirtualAlloc]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpAddress">[Pointer] [Optional] [In] If null, the system chooses the address.</param>
		/// <param name="dwSize">[Value] </param>
		/// <param name="flAllocationType">[Value] </param>
		/// <param name="flProtect">[Value] </param>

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


		/// <summary>
		/// <![CDATA[VirtualFree]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpAddress">[Pointer] [In] </param>
		/// <param name="dwSize">[Value] Must be 0 if dwFreeType is MEM_RELEASE.</param>
		/// <param name="dwFreeType">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 VirtualFree(
			void* lpAddress,
			ulong dwSize,
			FreeType dwFreeType
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __VirtualFree(
				void* lpAddress,
				ulong dwSize,
				FreeType dwFreeType
			);
		}

		#endregion

		#region #[Import] [VirtualProtect]


		/// <summary>
		/// <![CDATA[VirtualProtect]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpAddress">[Pointer] [In] </param>
		/// <param name="dwSize">[Value] </param>
		/// <param name="flNewProtect">[Value] </param>
		/// <param name="lpflOldProtect">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 VirtualProtect(
			void* lpAddress,
			ulong dwSize,
			MemoryProtection flNewProtect,
			MemoryProtection* lpflOldProtect
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __VirtualProtect(
				void* lpAddress,
				ulong dwSize,
				MemoryProtection flNewProtect,
				MemoryProtection* lpflOldProtect
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[VirtualProtect]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpAddress">[Pointer] [In] </param>
		/// <param name="dwSize">[Value] </param>
		/// <param name="flNewProtect">[Value] </param>
		/// <param name="lpflOldProtect">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 VirtualProtect(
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


		/// <summary>
		/// <![CDATA[VirtualQuery]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpAddress">[Pointer] [Optional] [In] </param>
		/// <param name="lpBuffer">[Pointer] [Out] </param>
		/// <param name="dwLength">[Value] </param>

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
		/// <summary>
		/// <![CDATA[VirtualQuery]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpAddress">[Pointer] [Optional] [In] </param>
		/// <param name="lpBuffer">[Pointer] [Out] </param>
		/// <param name="dwLength">[Value] </param>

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


		/// <summary>
		/// <![CDATA[GetProcessHeap]]> from <![CDATA[kernel32.dll]]>
		/// </summary>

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

		/// <summary>
		/// Does not set LastError.
		/// </summary>
		/// <param name="hHeap">[Value] </param>
		/// <param name="dwFlags">[Value] </param>
		/// <param name="dwBytes">[Value] </param>

		[DllImport(LibName, EntryPoint = "HeapAlloc", ExactSpelling = true)]
		public static extern void* HeapAlloc(
			HeapHandle hHeap,
			HeapAllocFlags dwFlags,
			ulong dwBytes
		);

		#endregion

		#region #[Import] [HeapFree]


		/// <summary>
		/// <![CDATA[HeapFree]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hHeap">[Value] </param>
		/// <param name="dwFlags">[Value] </param>
		/// <param name="lpMem">[Pointer] [Optional] [In] Null is safely ignored.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 HeapFree(
			HeapHandle hHeap,
			HeapFreeFlags dwFlags,
			void* lpMem
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __HeapFree(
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


		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			char* lpCurrentDirectory,
			STARTUPINFOW* lpStartupInfo,
			PROCESS_INFORMATION* lpProcessInformation
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __CreateProcessW(
				char* lpApplicationName,
				char* lpCommandLine,
				SECURITY_ATTRIBUTES* lpProcessAttributes,
				SECURITY_ATTRIBUTES* lpThreadAttributes,
				Bool32 bInheritHandles,
				ProcessCreationFlags dwCreationFlags,
				void* lpEnvironment,
				char* lpCurrentDirectory,
				STARTUPINFOW* lpStartupInfo,
				PROCESS_INFORMATION* lpProcessInformation
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			char* lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			char* lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			SECURITY_ATTRIBUTES* lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			SECURITY_ATTRIBUTES* lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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
		/// <summary>
		/// <![CDATA[CreateProcessW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpApplicationName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpCommandLine">[String] [Utf16] [Optional] [InOut] Null-terminated. May be modified in-place.</param>
		/// <param name="lpProcessAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInheritHandles">[Value] </param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpEnvironment">[Pointer] [Optional] [In] If null, inherits caller's environment.</param>
		/// <param name="lpCurrentDirectory">[String] [Utf16] [Optional] [In] Null-terminated. If null, inherits caller's directory.</param>
		/// <param name="lpStartupInfo">[Pointer] [In] </param>
		/// <param name="lpProcessInformation">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CreateProcessW(
			scoped ReadOnlySpan<char> lpApplicationName,
			scoped Span<char> lpCommandLine,
			scoped in SECURITY_ATTRIBUTES lpProcessAttributes,
			scoped in SECURITY_ATTRIBUTES lpThreadAttributes,
			Bool32 bInheritHandles,
			ProcessCreationFlags dwCreationFlags,
			void* lpEnvironment,
			scoped ReadOnlySpan<char> lpCurrentDirectory,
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

		/// <summary>
		/// Returns a pseudo handle (-1); does not need to be closed.
		/// </summary>

		[DllImport(LibName, EntryPoint = "GetCurrentProcess", ExactSpelling = true)]
		public static extern ProcessHandle GetCurrentProcess(
			
		);

		#endregion

		#region #[Import] [GetCurrentProcessId]

		/// <summary>
		/// <![CDATA[GetCurrentProcessId]]> from <![CDATA[kernel32.dll]]>
		/// </summary>

		[DllImport(LibName, EntryPoint = "GetCurrentProcessId", ExactSpelling = true)]
		public static extern uint GetCurrentProcessId(
			
		);

		#endregion

		#region #[Import] [TerminateProcess]


		/// <summary>
		/// <![CDATA[TerminateProcess]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hProcess">[Value] </param>
		/// <param name="uExitCode">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 TerminateProcess(
			ProcessHandle hProcess,
			uint uExitCode
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __TerminateProcess(
				ProcessHandle hProcess,
				uint uExitCode
			);
		}

		#endregion

		#region #[Import] [GetExitCodeProcess]


		/// <summary>
		/// <![CDATA[GetExitCodeProcess]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hProcess">[Value] </param>
		/// <param name="lpExitCode">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetExitCodeProcess(
			ProcessHandle hProcess,
			uint* lpExitCode
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __GetExitCodeProcess(
				ProcessHandle hProcess,
				uint* lpExitCode
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetExitCodeProcess]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hProcess">[Value] </param>
		/// <param name="lpExitCode">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetExitCodeProcess(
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


		/// <summary>
		/// <![CDATA[CreateThread]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="dwStackSize">[Value] 0 uses default executable stack size.</param>
		/// <param name="lpStartAddress">[Value] </param>
		/// <param name="lpParameter">[Pointer] [Optional] [Escapes] [In] Must remain valid for the lifetime of the thread.</param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpThreadId">[Pointer] [Optional] [Out] </param>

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
		/// <summary>
		/// <![CDATA[CreateThread]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="dwStackSize">[Value] 0 uses default executable stack size.</param>
		/// <param name="lpStartAddress">[Value] </param>
		/// <param name="lpParameter">[Pointer] [Optional] [Escapes] [In] Must remain valid for the lifetime of the thread.</param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpThreadId">[Pointer] [Optional] [Out] </param>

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
		/// <summary>
		/// <![CDATA[CreateThread]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="dwStackSize">[Value] 0 uses default executable stack size.</param>
		/// <param name="lpStartAddress">[Value] </param>
		/// <param name="lpParameter">[Pointer] [Optional] [Escapes] [In] Must remain valid for the lifetime of the thread.</param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpThreadId">[Pointer] [Optional] [Out] </param>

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
		/// <summary>
		/// <![CDATA[CreateThread]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpThreadAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="dwStackSize">[Value] 0 uses default executable stack size.</param>
		/// <param name="lpStartAddress">[Value] </param>
		/// <param name="lpParameter">[Pointer] [Optional] [Escapes] [In] Must remain valid for the lifetime of the thread.</param>
		/// <param name="dwCreationFlags">[Value] </param>
		/// <param name="lpThreadId">[Pointer] [Optional] [Out] </param>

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

		/// <summary>
		/// Returns a pseudo handle (-2); does not need to be closed.
		/// </summary>

		[DllImport(LibName, EntryPoint = "GetCurrentThread", ExactSpelling = true)]
		public static extern ThreadHandle GetCurrentThread(
			
		);

		#endregion

		#region #[Import] [GetCurrentThreadId]

		/// <summary>
		/// <![CDATA[GetCurrentThreadId]]> from <![CDATA[kernel32.dll]]>
		/// </summary>

		[DllImport(LibName, EntryPoint = "GetCurrentThreadId", ExactSpelling = true)]
		public static extern uint GetCurrentThreadId(
			
		);

		#endregion

		#region #[Import] [GetExitCodeThread]


		/// <summary>
		/// <![CDATA[GetExitCodeThread]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hThread">[Value] </param>
		/// <param name="lpExitCode">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetExitCodeThread(
			ThreadHandle hThread,
			uint* lpExitCode
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __GetExitCodeThread(
				ThreadHandle hThread,
				uint* lpExitCode
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetExitCodeThread]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hThread">[Value] </param>
		/// <param name="lpExitCode">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetExitCodeThread(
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


		/// <summary>
		/// <![CDATA[SuspendThread]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hThread">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SuspendThread(
			ThreadHandle hThread
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __SuspendThread(
				ThreadHandle hThread
			);
		}

		#endregion

		#region #[Import] [ResumeThread]


		/// <summary>
		/// <![CDATA[ResumeThread]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hThread">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ResumeThread(
			ThreadHandle hThread
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __ResumeThread(
				ThreadHandle hThread
			);
		}

		#endregion

	#endregion

	#endregion

	#region #[0] [Synchronization]

	#region #[1] [Wait Functions]

		#region #[Import] [WaitForSingleObject]


		/// <summary>
		/// <![CDATA[WaitForSingleObject]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hHandle">[Value] </param>
		/// <param name="dwMilliseconds">[Value] 0xFFFFFFFF = INFINITE.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForSingleObject(
			Handle hHandle,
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
				Handle hHandle,
				uint dwMilliseconds
			);
		}

		#endregion

		#region #[Import] [WaitForSingleObjectEx]


		/// <summary>
		/// <![CDATA[WaitForSingleObjectEx]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hHandle">[Value] </param>
		/// <param name="dwMilliseconds">[Value] 0xFFFFFFFF = INFINITE.</param>
		/// <param name="bAlertable">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForSingleObjectEx(
			Handle hHandle,
			uint dwMilliseconds,
			Bool32 bAlertable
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
				Handle hHandle,
				uint dwMilliseconds,
				Bool32 bAlertable
			);
		}

		#endregion

		#region #[Import] [WaitForMultipleObjects]


		/// <summary>
		/// <![CDATA[WaitForMultipleObjects]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="nCount">[Value] Max 64 (MAXIMUM_WAIT_OBJECTS).</param>
		/// <param name="lpHandles">[Array] [In] </param>
		/// <param name="bWaitAll">[Value] </param>
		/// <param name="dwMilliseconds">[Value] 0xFFFFFFFF = INFINITE.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForMultipleObjects(
			uint nCount,
			Handle* lpHandles,
			Bool32 bWaitAll,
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
				Handle* lpHandles,
				Bool32 bWaitAll,
				uint dwMilliseconds
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[WaitForMultipleObjects]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="nCount">[Value] Max 64 (MAXIMUM_WAIT_OBJECTS).</param>
		/// <param name="lpHandles">[Array] [In] </param>
		/// <param name="bWaitAll">[Value] </param>
		/// <param name="dwMilliseconds">[Value] 0xFFFFFFFF = INFINITE.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForMultipleObjects(
			uint nCount,
			scoped ReadOnlySpan<Handle> lpHandles,
			Bool32 bWaitAll,
			uint dwMilliseconds
		)
		{
			fixed (Handle* fixed_lpHandles = lpHandles)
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


		/// <summary>
		/// <![CDATA[WaitForMultipleObjectsEx]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="nCount">[Value] Max 64 (MAXIMUM_WAIT_OBJECTS).</param>
		/// <param name="lpHandles">[Array] [In] </param>
		/// <param name="bWaitAll">[Value] </param>
		/// <param name="dwMilliseconds">[Value] 0xFFFFFFFF = INFINITE.</param>
		/// <param name="bAlertable">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForMultipleObjectsEx(
			uint nCount,
			Handle* lpHandles,
			Bool32 bWaitAll,
			uint dwMilliseconds,
			Bool32 bAlertable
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
				Handle* lpHandles,
				Bool32 bWaitAll,
				uint dwMilliseconds,
				Bool32 bAlertable
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[WaitForMultipleObjectsEx]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="nCount">[Value] Max 64 (MAXIMUM_WAIT_OBJECTS).</param>
		/// <param name="lpHandles">[Array] [In] </param>
		/// <param name="bWaitAll">[Value] </param>
		/// <param name="dwMilliseconds">[Value] 0xFFFFFFFF = INFINITE.</param>
		/// <param name="bAlertable">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult WaitForMultipleObjectsEx(
			uint nCount,
			scoped ReadOnlySpan<Handle> lpHandles,
			Bool32 bWaitAll,
			uint dwMilliseconds,
			Bool32 bAlertable
		)
		{
			fixed (Handle* fixed_lpHandles = lpHandles)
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


		/// <summary>
		/// <![CDATA[SignalObjectAndWait]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hObjectToSignal">[Value] </param>
		/// <param name="hObjectToWaitOn">[Value] </param>
		/// <param name="dwMilliseconds">[Value] 0xFFFFFFFF = INFINITE.</param>
		/// <param name="bAlertable">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WaitResult SignalObjectAndWait(
			Handle hObjectToSignal,
			Handle hObjectToWaitOn,
			uint dwMilliseconds,
			Bool32 bAlertable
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
				Handle hObjectToSignal,
				Handle hObjectToWaitOn,
				uint dwMilliseconds,
				Bool32 bAlertable
			);
		}

		#endregion

	#endregion

	#region #[1] [Events]

		#region #[Import] [CreateEventW]


		/// <summary>
		/// <![CDATA[CreateEventW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpEventAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bManualReset">[Value] </param>
		/// <param name="bInitialState">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle CreateEventW(
			SECURITY_ATTRIBUTES* lpEventAttributes,
			Bool32 bManualReset,
			Bool32 bInitialState,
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
				Bool32 bManualReset,
				Bool32 bInitialState,
				char* lpName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[CreateEventW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpEventAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bManualReset">[Value] </param>
		/// <param name="bInitialState">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle CreateEventW(
			SECURITY_ATTRIBUTES* lpEventAttributes,
			Bool32 bManualReset,
			Bool32 bInitialState,
			scoped ReadOnlySpan<char> lpName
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
		/// <summary>
		/// <![CDATA[CreateEventW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpEventAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bManualReset">[Value] </param>
		/// <param name="bInitialState">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle CreateEventW(
			scoped in SECURITY_ATTRIBUTES lpEventAttributes,
			Bool32 bManualReset,
			Bool32 bInitialState,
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
		/// <summary>
		/// <![CDATA[CreateEventW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpEventAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bManualReset">[Value] </param>
		/// <param name="bInitialState">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle CreateEventW(
			scoped in SECURITY_ATTRIBUTES lpEventAttributes,
			Bool32 bManualReset,
			Bool32 bInitialState,
			scoped ReadOnlySpan<char> lpName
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


		/// <summary>
		/// <![CDATA[OpenEventW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="dwDesiredAccess">[Value] </param>
		/// <param name="bInheritHandle">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle OpenEventW(
			uint dwDesiredAccess,
			Bool32 bInheritHandle,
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
				Bool32 bInheritHandle,
				char* lpName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[OpenEventW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="dwDesiredAccess">[Value] </param>
		/// <param name="bInheritHandle">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static EventHandle OpenEventW(
			uint dwDesiredAccess,
			Bool32 bInheritHandle,
			scoped ReadOnlySpan<char> lpName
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


		/// <summary>
		/// <![CDATA[SetEvent]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hEvent">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetEvent(
			EventHandle hEvent
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __SetEvent(
				EventHandle hEvent
			);
		}

		#endregion

		#region #[Import] [ResetEvent]


		/// <summary>
		/// <![CDATA[ResetEvent]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hEvent">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ResetEvent(
			EventHandle hEvent
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __ResetEvent(
				EventHandle hEvent
			);
		}

		#endregion

		#region #[Import] [PulseEvent]


		/// <summary>
		/// Unreliable (can miss threads removed from wait state by kernel APC); prefer SetEvent.
		/// </summary>
		/// <param name="hEvent">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 PulseEvent(
			EventHandle hEvent
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __PulseEvent(
				EventHandle hEvent
			);
		}

		#endregion

	#endregion

	#region #[1] [Mutexes]

		#region #[Import] [CreateMutexW]


		/// <summary>
		/// <![CDATA[CreateMutexW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpMutexAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInitialOwner">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle CreateMutexW(
			SECURITY_ATTRIBUTES* lpMutexAttributes,
			Bool32 bInitialOwner,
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
				Bool32 bInitialOwner,
				char* lpName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[CreateMutexW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpMutexAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInitialOwner">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle CreateMutexW(
			SECURITY_ATTRIBUTES* lpMutexAttributes,
			Bool32 bInitialOwner,
			scoped ReadOnlySpan<char> lpName
		)
		{
			fixed (char* fixed_lpName = lpName)
				return CreateMutexW(
					lpMutexAttributes,
					bInitialOwner,
					fixed_lpName
				);
		}
		/// <summary>
		/// <![CDATA[CreateMutexW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpMutexAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInitialOwner">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle CreateMutexW(
			scoped in SECURITY_ATTRIBUTES lpMutexAttributes,
			Bool32 bInitialOwner,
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
		/// <summary>
		/// <![CDATA[CreateMutexW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpMutexAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="bInitialOwner">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle CreateMutexW(
			scoped in SECURITY_ATTRIBUTES lpMutexAttributes,
			Bool32 bInitialOwner,
			scoped ReadOnlySpan<char> lpName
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


		/// <summary>
		/// <![CDATA[OpenMutexW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="dwDesiredAccess">[Value] </param>
		/// <param name="bInheritHandle">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle OpenMutexW(
			uint dwDesiredAccess,
			Bool32 bInheritHandle,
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
				Bool32 bInheritHandle,
				char* lpName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[OpenMutexW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="dwDesiredAccess">[Value] </param>
		/// <param name="bInheritHandle">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MutexHandle OpenMutexW(
			uint dwDesiredAccess,
			Bool32 bInheritHandle,
			scoped ReadOnlySpan<char> lpName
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


		/// <summary>
		/// <![CDATA[ReleaseMutex]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hMutex">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ReleaseMutex(
			MutexHandle hMutex
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __ReleaseMutex(
				MutexHandle hMutex
			);
		}

		#endregion

	#endregion

	#region #[1] [Semaphores]

		#region #[Import] [CreateSemaphoreW]


		/// <summary>
		/// <![CDATA[CreateSemaphoreW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpSemaphoreAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lInitialCount">[Value] Must be in [0, lMaximumCount].</param>
		/// <param name="lMaximumCount">[Value] Must be > 0.</param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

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
		/// <summary>
		/// <![CDATA[CreateSemaphoreW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpSemaphoreAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lInitialCount">[Value] Must be in [0, lMaximumCount].</param>
		/// <param name="lMaximumCount">[Value] Must be > 0.</param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SemaphoreHandle CreateSemaphoreW(
			SECURITY_ATTRIBUTES* lpSemaphoreAttributes,
			int lInitialCount,
			int lMaximumCount,
			scoped ReadOnlySpan<char> lpName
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
		/// <summary>
		/// <![CDATA[CreateSemaphoreW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpSemaphoreAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lInitialCount">[Value] Must be in [0, lMaximumCount].</param>
		/// <param name="lMaximumCount">[Value] Must be > 0.</param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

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
		/// <summary>
		/// <![CDATA[CreateSemaphoreW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpSemaphoreAttributes">[Pointer] [Optional] [In] </param>
		/// <param name="lInitialCount">[Value] Must be in [0, lMaximumCount].</param>
		/// <param name="lMaximumCount">[Value] Must be > 0.</param>
		/// <param name="lpName">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SemaphoreHandle CreateSemaphoreW(
			scoped in SECURITY_ATTRIBUTES lpSemaphoreAttributes,
			int lInitialCount,
			int lMaximumCount,
			scoped ReadOnlySpan<char> lpName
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


		/// <summary>
		/// <![CDATA[OpenSemaphoreW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="dwDesiredAccess">[Value] </param>
		/// <param name="bInheritHandle">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SemaphoreHandle OpenSemaphoreW(
			uint dwDesiredAccess,
			Bool32 bInheritHandle,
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
				Bool32 bInheritHandle,
				char* lpName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[OpenSemaphoreW]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="dwDesiredAccess">[Value] </param>
		/// <param name="bInheritHandle">[Value] </param>
		/// <param name="lpName">[String] [Utf16] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static SemaphoreHandle OpenSemaphoreW(
			uint dwDesiredAccess,
			Bool32 bInheritHandle,
			scoped ReadOnlySpan<char> lpName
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


		/// <summary>
		/// <![CDATA[ReleaseSemaphore]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hSemaphore">[Value] </param>
		/// <param name="lReleaseCount">[Value] Must be > 0.</param>
		/// <param name="lpPreviousCount">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ReleaseSemaphore(
			SemaphoreHandle hSemaphore,
			int lReleaseCount,
			int* lpPreviousCount
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __ReleaseSemaphore(
				SemaphoreHandle hSemaphore,
				int lReleaseCount,
				int* lpPreviousCount
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[ReleaseSemaphore]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hSemaphore">[Value] </param>
		/// <param name="lReleaseCount">[Value] Must be > 0.</param>
		/// <param name="lpPreviousCount">[Pointer] [Optional] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ReleaseSemaphore(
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

		/// <summary>
		/// <![CDATA[InitializeCriticalSection]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpCriticalSection">[Pointer] [Escapes] [Out] Must remain at a fixed memory address until deleted.</param>

		[DllImport(LibName, EntryPoint = "InitializeCriticalSection", ExactSpelling = true)]
		public static extern void InitializeCriticalSection(
			CRITICAL_SECTION* lpCriticalSection
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[InitializeCriticalSection]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpCriticalSection">[Pointer] [Escapes] [Out] Must remain at a fixed memory address until deleted.</param>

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

		/// <summary>
		/// <![CDATA[EnterCriticalSection]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpCriticalSection">[Pointer] [Escapes] [InOut] Must remain at a fixed memory address.</param>

		[DllImport(LibName, EntryPoint = "EnterCriticalSection", ExactSpelling = true)]
		public static extern void EnterCriticalSection(
			CRITICAL_SECTION* lpCriticalSection
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[EnterCriticalSection]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpCriticalSection">[Pointer] [Escapes] [InOut] Must remain at a fixed memory address.</param>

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

		/// <summary>
		/// <![CDATA[TryEnterCriticalSection]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpCriticalSection">[Pointer] [Escapes] [InOut] Must remain at a fixed memory address.</param>

		[DllImport(LibName, EntryPoint = "TryEnterCriticalSection", ExactSpelling = true)]
		public static extern Bool32 TryEnterCriticalSection(
			CRITICAL_SECTION* lpCriticalSection
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[TryEnterCriticalSection]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpCriticalSection">[Pointer] [Escapes] [InOut] Must remain at a fixed memory address.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 TryEnterCriticalSection(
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

		/// <summary>
		/// <![CDATA[LeaveCriticalSection]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpCriticalSection">[Pointer] [Escapes] [InOut] Must remain at a fixed memory address.</param>

		[DllImport(LibName, EntryPoint = "LeaveCriticalSection", ExactSpelling = true)]
		public static extern void LeaveCriticalSection(
			CRITICAL_SECTION* lpCriticalSection
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[LeaveCriticalSection]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpCriticalSection">[Pointer] [Escapes] [InOut] Must remain at a fixed memory address.</param>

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

		/// <summary>
		/// <![CDATA[DeleteCriticalSection]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpCriticalSection">[Pointer] [Escapes] [InOut] Must remain at a fixed memory address.</param>

		[DllImport(LibName, EntryPoint = "DeleteCriticalSection", ExactSpelling = true)]
		public static extern void DeleteCriticalSection(
			CRITICAL_SECTION* lpCriticalSection
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[DeleteCriticalSection]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="lpCriticalSection">[Pointer] [Escapes] [InOut] Must remain at a fixed memory address.</param>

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


		/// <summary>
		/// <![CDATA[CloseHandle]]> from <![CDATA[kernel32.dll]]>
		/// </summary>
		/// <param name="hObject">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 CloseHandle(
			Handle hObject
		)
		{
			int __lastError;
            Bool32 __retVal;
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
			static extern Bool32 __CloseHandle(
				Handle hObject
			);
		}

		#endregion

	#endregion
}
#nullable disable
