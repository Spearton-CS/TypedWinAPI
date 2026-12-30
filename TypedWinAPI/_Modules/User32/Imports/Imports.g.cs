


#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

using TypedWinAPI.GDI32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.User32;

/// <summary>
/// API imports from <![CDATA[user32.dll]]>
/// </summary>
public static unsafe partial class User32
{
	public const string LibName = "user32.dll";

	#region #[0] [System & environment]

	#region #[1] [System metrics]

		#region #[Import] [GetSystemMetrics]


		/// <summary>
		/// <![CDATA[GetSystemMetrics]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="index">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetSystemMetrics(
			SystemMetricIndex index
		)
		{
			int __lastError;
            int __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetSystemMetrics(
					index
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetSystemMetrics", ExactSpelling = true)]
			static extern int __GetSystemMetrics(
				SystemMetricIndex index
			);
		}

		#endregion

		#region #[Import] [GetSystemMetricsForDpi]


		/// <summary>
		/// <![CDATA[GetSystemMetricsForDpi]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="index">[Value] </param>
		/// <param name="dpi">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetSystemMetricsForDpi(
			SystemMetricIndex index,
			uint dpi
		)
		{
			int __lastError;
            int __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetSystemMetricsForDpi(
					index,
					dpi
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetSystemMetricsForDpi", ExactSpelling = true)]
			static extern int __GetSystemMetricsForDpi(
				SystemMetricIndex index,
				uint dpi
			);
		}

		#endregion

	#endregion

	#region #[1] [DPI (Windows 10 and 11 only)]

		#region #[Import] [GetDpiForWindow]


		/// <summary>
		/// <![CDATA[GetDpiForWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint GetDpiForWindow(
			WindowHandle hwnd
		)
		{
			int __lastError;
            uint __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetDpiForWindow(
					hwnd
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetDpiForWindow", ExactSpelling = true)]
			static extern uint __GetDpiForWindow(
				WindowHandle hwnd
			);
		}

		#endregion

		#region #[Import] [SetProcessDpiAwarenessContext]


		/// <summary>
		/// <![CDATA[SetProcessDpiAwarenessContext]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="value">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetProcessDpiAwarenessContext(
			DpiAwarenessContext value
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetProcessDpiAwarenessContext(
					value
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetProcessDpiAwarenessContext", ExactSpelling = true)]
			static extern Bool32 __SetProcessDpiAwarenessContext(
				DpiAwarenessContext value
			);
		}

		#endregion

	#endregion

	#endregion

	#region #[0] [Windowing]

	#region #[1] [Device Context (DC)]

		#region #[Import] [GetDC]

		/// <summary>
		/// <![CDATA[GetDC]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] If null, retrieves the DC for the entire screen.</param>

		[DllImport(LibName, EntryPoint = "GetDC", ExactSpelling = true)]
		public static extern DeviceContextHandle GetDC(
			WindowHandle hwnd
		);

		#endregion

		#region #[Import] [GetWindowDC]

		/// <summary>
		/// <![CDATA[GetWindowDC]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] If null, retrieves the DC for the entire screen.</param>

		[DllImport(LibName, EntryPoint = "GetWindowDC", ExactSpelling = true)]
		public static extern DeviceContextHandle GetWindowDC(
			WindowHandle hwnd
		);

		#endregion

		#region #[Import] [ReleaseDC]

		/// <summary>
		/// Returns 1 if released, 0 otherwise.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dcHandle">[Value] </param>

		[DllImport(LibName, EntryPoint = "ReleaseDC", ExactSpelling = true)]
		public static extern int ReleaseDC(
			WindowHandle hwnd,
			DeviceContextHandle dcHandle
		);

		#endregion

	#endregion

	#region #[1] [Registration and unregistration]

		#region #[Import] [RegisterClassExW]


		/// <summary>
		/// <![CDATA[RegisterClassExW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="classEx">[Pointer] [In] cbSize must be set to sizeof(WindowClassEx).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Atom RegisterClassExW(
			WindowClassEx* classEx
		)
		{
			int __lastError;
            Atom __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__RegisterClassExW(
					classEx
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "RegisterClassExW", ExactSpelling = true)]
			static extern Atom __RegisterClassExW(
				WindowClassEx* classEx
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[RegisterClassExW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="classEx">[Pointer] [In] cbSize must be set to sizeof(WindowClassEx).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Atom RegisterClassExW(
			scoped in WindowClassEx classEx
		)
		{
			fixed (WindowClassEx* fixed_classEx = &classEx)
				return RegisterClassExW(
					fixed_classEx
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Creation]

		#region #[Import] [CreateWindowExW]


		/// <summary>
		/// <![CDATA[CreateWindowExW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="exStyle">[Value] </param>
		/// <param name="className">[String] [Utf16] [Optional] [In] Null-terminated, or an Atom in the low-order word.</param>
		/// <param name="windowName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="style">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="parentHWND">[Value] </param>
		/// <param name="menuHandle">[Value] </param>
		/// <param name="instanceHandle">[Value] </param>
		/// <param name="param">[Pointer] [Optional] [Escapes] [In] Passed to WM_CREATE via CREATESTRUCT.lpCreateParams.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle CreateWindowExW(
			WindowExStyles exStyle,
			char* className,
			char* windowName,
			WindowStyles style,
			int x,
			int y,
			int width,
			int height,
			WindowHandle parentHWND,
			MenuHandle menuHandle,
			InstanceHandle instanceHandle,
			void* param
		)
		{
			int __lastError;
            WindowHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__CreateWindowExW(
					exStyle,
					className,
					windowName,
					style,
					x,
					y,
					width,
					height,
					parentHWND,
					menuHandle,
					instanceHandle,
					param
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "CreateWindowExW", ExactSpelling = true)]
			static extern WindowHandle __CreateWindowExW(
				WindowExStyles exStyle,
				char* className,
				char* windowName,
				WindowStyles style,
				int x,
				int y,
				int width,
				int height,
				WindowHandle parentHWND,
				MenuHandle menuHandle,
				InstanceHandle instanceHandle,
				void* param
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[CreateWindowExW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="exStyle">[Value] </param>
		/// <param name="className">[String] [Utf16] [Optional] [In] Null-terminated, or an Atom in the low-order word.</param>
		/// <param name="windowName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="style">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="parentHWND">[Value] </param>
		/// <param name="menuHandle">[Value] </param>
		/// <param name="instanceHandle">[Value] </param>
		/// <param name="param">[Pointer] [Optional] [Escapes] [In] Passed to WM_CREATE via CREATESTRUCT.lpCreateParams.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle CreateWindowExW(
			WindowExStyles exStyle,
			char* className,
			scoped ReadOnlySpan<char> windowName,
			WindowStyles style,
			int x,
			int y,
			int width,
			int height,
			WindowHandle parentHWND,
			MenuHandle menuHandle,
			InstanceHandle instanceHandle,
			void* param
		)
		{
			fixed (char* fixed_windowName = windowName)
				return CreateWindowExW(
					exStyle,
					className,
					fixed_windowName,
					style,
					x,
					y,
					width,
					height,
					parentHWND,
					menuHandle,
					instanceHandle,
					param
				);
		}
		/// <summary>
		/// <![CDATA[CreateWindowExW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="exStyle">[Value] </param>
		/// <param name="className">[String] [Utf16] [Optional] [In] Null-terminated, or an Atom in the low-order word.</param>
		/// <param name="windowName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="style">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="parentHWND">[Value] </param>
		/// <param name="menuHandle">[Value] </param>
		/// <param name="instanceHandle">[Value] </param>
		/// <param name="param">[Pointer] [Optional] [Escapes] [In] Passed to WM_CREATE via CREATESTRUCT.lpCreateParams.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle CreateWindowExW(
			WindowExStyles exStyle,
			scoped ReadOnlySpan<char> className,
			char* windowName,
			WindowStyles style,
			int x,
			int y,
			int width,
			int height,
			WindowHandle parentHWND,
			MenuHandle menuHandle,
			InstanceHandle instanceHandle,
			void* param
		)
		{
			fixed (char* fixed_className = className)
				return CreateWindowExW(
					exStyle,
					fixed_className,
					windowName,
					style,
					x,
					y,
					width,
					height,
					parentHWND,
					menuHandle,
					instanceHandle,
					param
				);
		}
		/// <summary>
		/// <![CDATA[CreateWindowExW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="exStyle">[Value] </param>
		/// <param name="className">[String] [Utf16] [Optional] [In] Null-terminated, or an Atom in the low-order word.</param>
		/// <param name="windowName">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="style">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="parentHWND">[Value] </param>
		/// <param name="menuHandle">[Value] </param>
		/// <param name="instanceHandle">[Value] </param>
		/// <param name="param">[Pointer] [Optional] [Escapes] [In] Passed to WM_CREATE via CREATESTRUCT.lpCreateParams.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle CreateWindowExW(
			WindowExStyles exStyle,
			scoped ReadOnlySpan<char> className,
			scoped ReadOnlySpan<char> windowName,
			WindowStyles style,
			int x,
			int y,
			int width,
			int height,
			WindowHandle parentHWND,
			MenuHandle menuHandle,
			InstanceHandle instanceHandle,
			void* param
		)
		{
			fixed (char* fixed_className = className)
			fixed (char* fixed_windowName = windowName)
				return CreateWindowExW(
					exStyle,
					fixed_className,
					fixed_windowName,
					style,
					x,
					y,
					width,
					height,
					parentHWND,
					menuHandle,
					instanceHandle,
					param
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Destroying]

		#region #[Import] [DestroyWindow]


		/// <summary>
		/// <![CDATA[DestroyWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 DestroyWindow(
			WindowHandle hwnd
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__DestroyWindow(
					hwnd
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "DestroyWindow", ExactSpelling = true)]
			static extern Bool32 __DestroyWindow(
				WindowHandle hwnd
			);
		}

		#endregion

	#endregion

	#region #[1] [WndProc]

		#region #[Import] [DefWindowProcW]


		/// <summary>
		/// <![CDATA[DefWindowProcW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="msg">[Value] </param>
		/// <param name="wParam">[Value] </param>
		/// <param name="lParam">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static LResult DefWindowProcW(
			WindowHandle hwnd,
			WindowMessage msg,
			WParam wParam,
			LParam lParam
		)
		{
			int __lastError;
            LResult __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__DefWindowProcW(
					hwnd,
					msg,
					wParam,
					lParam
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "DefWindowProcW", ExactSpelling = true)]
			static extern LResult __DefWindowProcW(
				WindowHandle hwnd,
				WindowMessage msg,
				WParam wParam,
				LParam lParam
			);
		}

		#endregion

		#region #[Import] [PostQuitMessage]

		/// <summary>
		/// <![CDATA[PostQuitMessage]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="exitCode">[Value] </param>

		[DllImport(LibName, EntryPoint = "PostQuitMessage", ExactSpelling = true)]
		public static extern void PostQuitMessage(
			int exitCode
		);

		#endregion

		#region #[Import] [GetMessageW]


		/// <summary>
		/// Returns 0 on WM_QUIT, -1 on error, positive otherwise.
		/// </summary>
		/// <param name="msg">[Pointer] [Out] </param>
		/// <param name="hwnd">[Value] If null, retrieves messages for any window on the current thread.</param>
		/// <param name="msgFilterMin">[Value] 0 with msgFilterMax = 0 disables filtering.</param>
		/// <param name="msgFilterMax">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetMessageW(
			Message* msg,
			WindowHandle hwnd,
			uint msgFilterMin,
			uint msgFilterMax
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetMessageW(
					msg,
					hwnd,
					msgFilterMin,
					msgFilterMax
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetMessageW", ExactSpelling = true)]
			static extern Bool32 __GetMessageW(
				Message* msg,
				WindowHandle hwnd,
				uint msgFilterMin,
				uint msgFilterMax
			);
		}

		#region [Variants]
		/// <summary>
		/// Returns 0 on WM_QUIT, -1 on error, positive otherwise.
		/// </summary>
		/// <param name="msg">[Pointer] [Out] </param>
		/// <param name="hwnd">[Value] If null, retrieves messages for any window on the current thread.</param>
		/// <param name="msgFilterMin">[Value] 0 with msgFilterMax = 0 disables filtering.</param>
		/// <param name="msgFilterMax">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetMessageW(
			scoped out Message msg,
			WindowHandle hwnd,
			uint msgFilterMin,
			uint msgFilterMax
		)
		{
			Unsafe.SkipInit(out msg);

			fixed (Message* fixed_msg = &msg)
				return GetMessageW(
					fixed_msg,
					hwnd,
					msgFilterMin,
					msgFilterMax
				);
		}

		#endregion

		#endregion

		#region #[Import] [TranslateMessage]

		/// <summary>
		/// <![CDATA[TranslateMessage]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="msg">[Pointer] [In] </param>

		[DllImport(LibName, EntryPoint = "TranslateMessage", ExactSpelling = true)]
		public static extern Bool32 TranslateMessage(
			Message* msg
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[TranslateMessage]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="msg">[Pointer] [In] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 TranslateMessage(
			scoped in Message msg
		)
		{
			fixed (Message* fixed_msg = &msg)
				return TranslateMessage(
					fixed_msg
				);
		}

		#endregion

		#endregion

		#region #[Import] [DispatchMessageW]


		/// <summary>
		/// <![CDATA[DispatchMessageW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="msg">[Pointer] [In] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static LResult DispatchMessageW(
			Message* msg
		)
		{
			int __lastError;
            LResult __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__DispatchMessageW(
					msg
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "DispatchMessageW", ExactSpelling = true)]
			static extern LResult __DispatchMessageW(
				Message* msg
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[DispatchMessageW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="msg">[Pointer] [In] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static LResult DispatchMessageW(
			scoped in Message msg
		)
		{
			fixed (Message* fixed_msg = &msg)
				return DispatchMessageW(
					fixed_msg
				);
		}

		#endregion

		#endregion

		#region #[Import] [PostMessageW]


		/// <summary>
		/// <![CDATA[PostMessageW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="msg">[Value] </param>
		/// <param name="wParam">[Value] </param>
		/// <param name="lParam">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 PostMessageW(
			WindowHandle hwnd,
			WindowMessage msg,
			WParam wParam,
			LParam lParam
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__PostMessageW(
					hwnd,
					msg,
					wParam,
					lParam
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "PostMessageW", ExactSpelling = true)]
			static extern Bool32 __PostMessageW(
				WindowHandle hwnd,
				WindowMessage msg,
				WParam wParam,
				LParam lParam
			);
		}

		#endregion

		#region #[Import] [PeekMessageW]

		/// <summary>
		/// <![CDATA[PeekMessageW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="msg">[Pointer] [Out] </param>
		/// <param name="hwnd">[Value] If null, retrieves messages for any window on the current thread.</param>
		/// <param name="msgFilterMin">[Value] 0 with msgFilterMax = 0 disables filtering.</param>
		/// <param name="msgFilterMax">[Value] </param>
		/// <param name="removeMsg">[Value] </param>

		[DllImport(LibName, EntryPoint = "PeekMessageW", ExactSpelling = true)]
		public static extern Bool32 PeekMessageW(
			Message* msg,
			WindowHandle hwnd,
			uint msgFilterMin,
			uint msgFilterMax,
			PeekMessageRemoveFlags removeMsg
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[PeekMessageW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="msg">[Pointer] [Out] </param>
		/// <param name="hwnd">[Value] If null, retrieves messages for any window on the current thread.</param>
		/// <param name="msgFilterMin">[Value] 0 with msgFilterMax = 0 disables filtering.</param>
		/// <param name="msgFilterMax">[Value] </param>
		/// <param name="removeMsg">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 PeekMessageW(
			scoped out Message msg,
			WindowHandle hwnd,
			uint msgFilterMin,
			uint msgFilterMax,
			PeekMessageRemoveFlags removeMsg
		)
		{
			Unsafe.SkipInit(out msg);

			fixed (Message* fixed_msg = &msg)
				return PeekMessageW(
					fixed_msg,
					hwnd,
					msgFilterMin,
					msgFilterMax,
					removeMsg
				);
		}

		#endregion

		#endregion

		#region #[Import] [SendMessageW]


		/// <summary>
		/// <![CDATA[SendMessageW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="msg">[Value] </param>
		/// <param name="wParam">[Value] </param>
		/// <param name="lParam">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static LResult SendMessageW(
			WindowHandle hwnd,
			WindowMessage msg,
			WParam wParam,
			LParam lParam
		)
		{
			int __lastError;
            LResult __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SendMessageW(
					hwnd,
					msg,
					wParam,
					lParam
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SendMessageW", ExactSpelling = true)]
			static extern LResult __SendMessageW(
				WindowHandle hwnd,
				WindowMessage msg,
				WParam wParam,
				LParam lParam
			);
		}

		#endregion

		#region #[Import] [GetWindowLongPtrW]


		/// <summary>
		/// Return value of 0 is ambiguous; check GetLastError() to distinguish failure.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="index">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void* GetWindowLongPtrW(
			WindowHandle hwnd,
			WindowLongIndex index
		)
		{
			int __lastError;
            void* __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetWindowLongPtrW(
					hwnd,
					index
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetWindowLongPtrW", ExactSpelling = true)]
			static extern void* __GetWindowLongPtrW(
				WindowHandle hwnd,
				WindowLongIndex index
			);
		}

		#endregion

		#region #[Import] [SetWindowLongPtrW]


		/// <summary>
		/// Return value of 0 is ambiguous; check GetLastError() to distinguish failure.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="index">[Value] </param>
		/// <param name="newLong">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void* SetWindowLongPtrW(
			WindowHandle hwnd,
			WindowLongIndex index,
			long newLong
		)
		{
			int __lastError;
            void* __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetWindowLongPtrW(
					hwnd,
					index,
					newLong
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetWindowLongPtrW", ExactSpelling = true)]
			static extern void* __SetWindowLongPtrW(
				WindowHandle hwnd,
				WindowLongIndex index,
				long newLong
			);
		}

		#region [Variants]
		/// <summary>
		/// Return value of 0 is ambiguous; check GetLastError() to distinguish failure.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="index">[Value] </param>
		/// <param name="newLong">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static void* SetWindowLongPtrW(
			WindowHandle hwnd,
			WindowLongIndex index,
			void* newLong
		)
		{
				return SetWindowLongPtrW(
					hwnd,
					index,
					(long)newLong
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Window size & position]

		#region #[Import] [ShowWindow]

		/// <summary>
		/// <![CDATA[ShowWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="cmdShow">[Value] </param>

		[DllImport(LibName, EntryPoint = "ShowWindow", ExactSpelling = true)]
		public static extern Bool32 ShowWindow(
			WindowHandle hwnd,
			ShowWindowCommand cmdShow
		);

		#endregion

		#region #[Import] [IsWindowVisible]

		/// <summary>
		/// <![CDATA[IsWindowVisible]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>

		[DllImport(LibName, EntryPoint = "IsWindowVisible", ExactSpelling = true)]
		public static extern Bool32 IsWindowVisible(
			WindowHandle hwnd
		);

		#endregion

		#region #[Import] [MoveWindow]


		/// <summary>
		/// <![CDATA[MoveWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="width">[Value] </param>
		/// <param name="height">[Value] </param>
		/// <param name="repaintFlag">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 MoveWindow(
			WindowHandle hwnd,
			int x,
			int y,
			int width,
			int height,
			Bool32 repaintFlag
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__MoveWindow(
					hwnd,
					x,
					y,
					width,
					height,
					repaintFlag
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "MoveWindow", ExactSpelling = true)]
			static extern Bool32 __MoveWindow(
				WindowHandle hwnd,
				int x,
				int y,
				int width,
				int height,
				Bool32 repaintFlag
			);
		}

		#endregion

		#region #[Import] [SetWindowPos]


		/// <summary>
		/// <![CDATA[SetWindowPos]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="insertAfterHWND">[Value] </param>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>
		/// <param name="xCount">[Value] </param>
		/// <param name="yCount">[Value] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetWindowPos(
			WindowHandle hwnd,
			WindowHandle insertAfterHWND,
			int x,
			int y,
			int xCount,
			int yCount,
			SetWindowPosFlags flags
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetWindowPos(
					hwnd,
					insertAfterHWND,
					x,
					y,
					xCount,
					yCount,
					flags
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetWindowPos", ExactSpelling = true)]
			static extern Bool32 __SetWindowPos(
				WindowHandle hwnd,
				WindowHandle insertAfterHWND,
				int x,
				int y,
				int xCount,
				int yCount,
				SetWindowPosFlags flags
			);
		}

		#endregion

		#region #[Import] [GetWindowRect]


		/// <summary>
		/// <![CDATA[GetWindowRect]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="rect">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetWindowRect(
			WindowHandle hwnd,
			Rectangle32* rect
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetWindowRect(
					hwnd,
					rect
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetWindowRect", ExactSpelling = true)]
			static extern Bool32 __GetWindowRect(
				WindowHandle hwnd,
				Rectangle32* rect
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetWindowRect]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="rect">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetWindowRect(
			WindowHandle hwnd,
			scoped out Rectangle32 rect
		)
		{
			Unsafe.SkipInit(out rect);

			fixed (Rectangle32* fixed_rect = &rect)
				return GetWindowRect(
					hwnd,
					fixed_rect
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetClientRect]


		/// <summary>
		/// <![CDATA[GetClientRect]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="rect">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetClientRect(
			WindowHandle hwnd,
			Rectangle32* rect
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetClientRect(
					hwnd,
					rect
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetClientRect", ExactSpelling = true)]
			static extern Bool32 __GetClientRect(
				WindowHandle hwnd,
				Rectangle32* rect
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetClientRect]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="rect">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetClientRect(
			WindowHandle hwnd,
			scoped out Rectangle32 rect
		)
		{
			Unsafe.SkipInit(out rect);

			fixed (Rectangle32* fixed_rect = &rect)
				return GetClientRect(
					hwnd,
					fixed_rect
				);
		}

		#endregion

		#endregion

		#region #[Import] [AdjustWindowRectEx]


		/// <summary>
		/// <![CDATA[AdjustWindowRectEx]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="rect">[Pointer] [InOut] </param>
		/// <param name="style">[Value] </param>
		/// <param name="menuFlag">[Value] </param>
		/// <param name="exStyle">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 AdjustWindowRectEx(
			Rectangle32* rect,
			WindowStyles style,
			Bool32 menuFlag,
			WindowExStyles exStyle
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__AdjustWindowRectEx(
					rect,
					style,
					menuFlag,
					exStyle
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "AdjustWindowRectEx", ExactSpelling = true)]
			static extern Bool32 __AdjustWindowRectEx(
				Rectangle32* rect,
				WindowStyles style,
				Bool32 menuFlag,
				WindowExStyles exStyle
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[AdjustWindowRectEx]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="rect">[Pointer] [InOut] </param>
		/// <param name="style">[Value] </param>
		/// <param name="menuFlag">[Value] </param>
		/// <param name="exStyle">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 AdjustWindowRectEx(
			scoped ref Rectangle32 rect,
			WindowStyles style,
			Bool32 menuFlag,
			WindowExStyles exStyle
		)
		{
			fixed (Rectangle32* fixed_rect = &rect)
				return AdjustWindowRectEx(
					fixed_rect,
					style,
					menuFlag,
					exStyle
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Coordinates & Mapping]

		#region #[Import] [ClientToScreen]

		/// <summary>
		/// <![CDATA[ClientToScreen]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="point">[Pointer] [InOut] </param>

		[DllImport(LibName, EntryPoint = "ClientToScreen", ExactSpelling = true)]
		public static extern Bool32 ClientToScreen(
			WindowHandle hwnd,
			Point32* point
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[ClientToScreen]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="point">[Pointer] [InOut] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ClientToScreen(
			WindowHandle hwnd,
			scoped ref Point32 point
		)
		{
			fixed (Point32* fixed_point = &point)
				return ClientToScreen(
					hwnd,
					fixed_point
				);
		}

		#endregion

		#endregion

		#region #[Import] [ScreenToClient]

		/// <summary>
		/// <![CDATA[ScreenToClient]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="point">[Pointer] [InOut] </param>

		[DllImport(LibName, EntryPoint = "ScreenToClient", ExactSpelling = true)]
		public static extern Bool32 ScreenToClient(
			WindowHandle hwnd,
			Point32* point
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[ScreenToClient]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="point">[Pointer] [InOut] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ScreenToClient(
			WindowHandle hwnd,
			scoped ref Point32 point
		)
		{
			fixed (Point32* fixed_point = &point)
				return ScreenToClient(
					hwnd,
					fixed_point
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Non-Client area]

		#region #[Import] [SetWindowTextW]


		/// <summary>
		/// <![CDATA[SetWindowTextW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="text">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetWindowTextW(
			WindowHandle hwnd,
			char* text
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetWindowTextW(
					hwnd,
					text
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetWindowTextW", ExactSpelling = true)]
			static extern Bool32 __SetWindowTextW(
				WindowHandle hwnd,
				char* text
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[SetWindowTextW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="text">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetWindowTextW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> text
		)
		{
			fixed (char* fixed_text = text)
				return SetWindowTextW(
					hwnd,
					fixed_text
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetWindowTextW]


		/// <summary>
		/// <![CDATA[GetWindowTextW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="text">[String] [Utf16] [Out] Receives null-terminated text.</param>
		/// <param name="maxCount">[Value] Max characters to copy, including null terminator.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetWindowTextW(
			WindowHandle hwnd,
			char* text,
			int maxCount
		)
		{
			int __lastError;
            int __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetWindowTextW(
					hwnd,
					text,
					maxCount
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetWindowTextW", ExactSpelling = true)]
			static extern int __GetWindowTextW(
				WindowHandle hwnd,
				char* text,
				int maxCount
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetWindowTextW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="text">[String] [Utf16] [Out] Receives null-terminated text.</param>
		/// <param name="maxCount">[Value] Max characters to copy, including null terminator.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetWindowTextW(
			WindowHandle hwnd,
			scoped Span<char> text,
			int maxCount
		)
		{
			fixed (char* fixed_text = text)
				return GetWindowTextW(
					hwnd,
					fixed_text,
					maxCount
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetWindowTextLengthW]


		/// <summary>
		/// <![CDATA[GetWindowTextLengthW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int GetWindowTextLengthW(
			WindowHandle hwnd
		)
		{
			int __lastError;
            int __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetWindowTextLengthW(
					hwnd
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetWindowTextLengthW", ExactSpelling = true)]
			static extern int __GetWindowTextLengthW(
				WindowHandle hwnd
			);
		}

		#endregion

	#endregion

	#region #[1] [Z-Order]

		#region #[Import] [SetFocus]


		/// <summary>
		/// <![CDATA[SetFocus]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle SetFocus(
			WindowHandle hwnd
		)
		{
			int __lastError;
            WindowHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetFocus(
					hwnd
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetFocus", ExactSpelling = true)]
			static extern WindowHandle __SetFocus(
				WindowHandle hwnd
			);
		}

		#endregion

		#region #[Import] [GetFocus]

		/// <summary>
		/// <![CDATA[GetFocus]]> from <![CDATA[user32.dll]]>
		/// </summary>

		[DllImport(LibName, EntryPoint = "GetFocus", ExactSpelling = true)]
		public static extern WindowHandle GetFocus(
			
		);

		#endregion

		#region #[Import] [SetForegroundWindow]

		/// <summary>
		/// <![CDATA[SetForegroundWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>

		[DllImport(LibName, EntryPoint = "SetForegroundWindow", ExactSpelling = true)]
		public static extern Bool32 SetForegroundWindow(
			WindowHandle hwnd
		);

		#endregion

		#region #[Import] [GetForegroundWindow]

		/// <summary>
		/// <![CDATA[GetForegroundWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>

		[DllImport(LibName, EntryPoint = "GetForegroundWindow", ExactSpelling = true)]
		public static extern WindowHandle GetForegroundWindow(
			
		);

		#endregion

		#region #[Import] [EnumChildWindows]

		/// <summary>
		/// <![CDATA[EnumChildWindows]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="parentHWND">[Value] If null, enumerates all top-level windows.</param>
		/// <param name="enumFuncPointer">[Value] </param>
		/// <param name="lParam">[Value] </param>

		[DllImport(LibName, EntryPoint = "EnumChildWindows", ExactSpelling = true)]
		public static extern Bool32 EnumChildWindows(
			WindowHandle parentHWND,
			delegate* unmanaged[Fastcall]<WindowHandle, LParam, Bool32> enumFuncPointer,
			LParam lParam
		);

		#endregion

		#region #[Import] [FindWindowExW]


		/// <summary>
		/// <![CDATA[FindWindowExW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="parentHWND">[Value] </param>
		/// <param name="childAfterHWND">[Value] </param>
		/// <param name="className">[String] [Utf16] [Optional] [In] Null-terminated, or an Atom in the low-order word.</param>
		/// <param name="windowText">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle FindWindowExW(
			WindowHandle parentHWND,
			WindowHandle childAfterHWND,
			char* className,
			char* windowText
		)
		{
			int __lastError;
            WindowHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__FindWindowExW(
					parentHWND,
					childAfterHWND,
					className,
					windowText
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "FindWindowExW", ExactSpelling = true)]
			static extern WindowHandle __FindWindowExW(
				WindowHandle parentHWND,
				WindowHandle childAfterHWND,
				char* className,
				char* windowText
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[FindWindowExW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="parentHWND">[Value] </param>
		/// <param name="childAfterHWND">[Value] </param>
		/// <param name="className">[String] [Utf16] [Optional] [In] Null-terminated, or an Atom in the low-order word.</param>
		/// <param name="windowText">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle FindWindowExW(
			WindowHandle parentHWND,
			WindowHandle childAfterHWND,
			char* className,
			scoped ReadOnlySpan<char> windowText
		)
		{
			fixed (char* fixed_windowText = windowText)
				return FindWindowExW(
					parentHWND,
					childAfterHWND,
					className,
					fixed_windowText
				);
		}
		/// <summary>
		/// <![CDATA[FindWindowExW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="parentHWND">[Value] </param>
		/// <param name="childAfterHWND">[Value] </param>
		/// <param name="className">[String] [Utf16] [Optional] [In] Null-terminated, or an Atom in the low-order word.</param>
		/// <param name="windowText">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle FindWindowExW(
			WindowHandle parentHWND,
			WindowHandle childAfterHWND,
			scoped ReadOnlySpan<char> className,
			char* windowText
		)
		{
			fixed (char* fixed_className = className)
				return FindWindowExW(
					parentHWND,
					childAfterHWND,
					fixed_className,
					windowText
				);
		}
		/// <summary>
		/// <![CDATA[FindWindowExW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="parentHWND">[Value] </param>
		/// <param name="childAfterHWND">[Value] </param>
		/// <param name="className">[String] [Utf16] [Optional] [In] Null-terminated, or an Atom in the low-order word.</param>
		/// <param name="windowText">[String] [Utf16] [Optional] [In] Null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle FindWindowExW(
			WindowHandle parentHWND,
			WindowHandle childAfterHWND,
			scoped ReadOnlySpan<char> className,
			scoped ReadOnlySpan<char> windowText
		)
		{
			fixed (char* fixed_className = className)
			fixed (char* fixed_windowText = windowText)
				return FindWindowExW(
					parentHWND,
					childAfterHWND,
					fixed_className,
					fixed_windowText
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetWindow]


		/// <summary>
		/// <![CDATA[GetWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="cmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle GetWindow(
			WindowHandle hwnd,
			GetWindowCommand cmd
		)
		{
			int __lastError;
            WindowHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetWindow(
					hwnd,
					cmd
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetWindow", ExactSpelling = true)]
			static extern WindowHandle __GetWindow(
				WindowHandle hwnd,
				GetWindowCommand cmd
			);
		}

		#endregion

	#endregion

	#region #[1] [Parenting]

		#region #[Import] [GetParent]


		/// <summary>
		/// <![CDATA[GetParent]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle GetParent(
			WindowHandle hwnd
		)
		{
			int __lastError;
            WindowHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetParent(
					hwnd
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetParent", ExactSpelling = true)]
			static extern WindowHandle __GetParent(
				WindowHandle hwnd
			);
		}

		#endregion

		#region #[Import] [SetParent]


		/// <summary>
		/// <![CDATA[SetParent]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="childHWND">[Value] </param>
		/// <param name="newParentHWND">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static WindowHandle SetParent(
			WindowHandle childHWND,
			WindowHandle newParentHWND
		)
		{
			int __lastError;
            WindowHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetParent(
					childHWND,
					newParentHWND
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetParent", ExactSpelling = true)]
			static extern WindowHandle __SetParent(
				WindowHandle childHWND,
				WindowHandle newParentHWND
			);
		}

		#endregion

	#endregion

	#region #[1] [Painting]

		#region #[Import] [InvalidateRect]

		/// <summary>
		/// <![CDATA[InvalidateRect]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] If null, invalidates and redraws all windows.</param>
		/// <param name="rect">[Pointer] [Optional] [In] If null, invalidates the entire client area.</param>
		/// <param name="eraseFlag">[Value] </param>

		[DllImport(LibName, EntryPoint = "InvalidateRect", ExactSpelling = true)]
		public static extern Bool32 InvalidateRect(
			WindowHandle hwnd,
			Rectangle32* rect,
			Bool32 eraseFlag
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[InvalidateRect]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] If null, invalidates and redraws all windows.</param>
		/// <param name="rect">[Pointer] [Optional] [In] If null, invalidates the entire client area.</param>
		/// <param name="eraseFlag">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 InvalidateRect(
			WindowHandle hwnd,
			scoped in Rectangle32 rect,
			Bool32 eraseFlag
		)
		{
			fixed (Rectangle32* fixed_rect = &rect)
				return InvalidateRect(
					hwnd,
					fixed_rect,
					eraseFlag
				);
		}

		#endregion

		#endregion

		#region #[Import] [UpdateWindow]

		/// <summary>
		/// <![CDATA[UpdateWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>

		[DllImport(LibName, EntryPoint = "UpdateWindow", ExactSpelling = true)]
		public static extern Bool32 UpdateWindow(
			WindowHandle hwnd
		);

		#endregion

		#region #[Import] [BeginPaint]

		/// <summary>
		/// <![CDATA[BeginPaint]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="paint">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "BeginPaint", ExactSpelling = true)]
		public static extern DeviceContextHandle BeginPaint(
			WindowHandle hwnd,
			PaintStruct* paint
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[BeginPaint]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="paint">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static DeviceContextHandle BeginPaint(
			WindowHandle hwnd,
			scoped out PaintStruct paint
		)
		{
			Unsafe.SkipInit(out paint);

			fixed (PaintStruct* fixed_paint = &paint)
				return BeginPaint(
					hwnd,
					fixed_paint
				);
		}

		#endregion

		#endregion

		#region #[Import] [EndPaint]

		/// <summary>
		/// <![CDATA[EndPaint]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="paint">[Pointer] [In] </param>

		[DllImport(LibName, EntryPoint = "EndPaint", ExactSpelling = true)]
		public static extern Bool32 EndPaint(
			WindowHandle hwnd,
			PaintStruct* paint
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[EndPaint]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="paint">[Pointer] [In] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 EndPaint(
			WindowHandle hwnd,
			scoped in PaintStruct paint
		)
		{
			fixed (PaintStruct* fixed_paint = &paint)
				return EndPaint(
					hwnd,
					fixed_paint
				);
		}

		#endregion

		#endregion

		#region #[Import] [FillRect]

		/// <summary>
		/// <![CDATA[FillRect]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="dcHandle">[Value] </param>
		/// <param name="rect">[Pointer] [In] </param>
		/// <param name="brushHandle">[Value] </param>

		[DllImport(LibName, EntryPoint = "FillRect", ExactSpelling = true)]
		public static extern int FillRect(
			DeviceContextHandle dcHandle,
			Rectangle32* rect,
			BrushHandle brushHandle
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[FillRect]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="dcHandle">[Value] </param>
		/// <param name="rect">[Pointer] [In] </param>
		/// <param name="brushHandle">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int FillRect(
			DeviceContextHandle dcHandle,
			scoped in Rectangle32 rect,
			BrushHandle brushHandle
		)
		{
			fixed (Rectangle32* fixed_rect = &rect)
				return FillRect(
					dcHandle,
					fixed_rect,
					brushHandle
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Input]

		#region #[Import] [TrackMouseEvent]


		/// <summary>
		/// <![CDATA[TrackMouseEvent]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="eventTrack">[Pointer] [InOut] cbSize must be set to sizeof(TrackMouseEvent).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 TrackMouseEvent(
			TrackMouseEvent* eventTrack
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__TrackMouseEvent(
					eventTrack
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "TrackMouseEvent", ExactSpelling = true)]
			static extern Bool32 __TrackMouseEvent(
				TrackMouseEvent* eventTrack
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[TrackMouseEvent]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="eventTrack">[Pointer] [InOut] cbSize must be set to sizeof(TrackMouseEvent).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 TrackMouseEvent(
			scoped ref TrackMouseEvent eventTrack
		)
		{
			fixed (TrackMouseEvent* fixed_eventTrack = &eventTrack)
				return TrackMouseEvent(
					fixed_eventTrack
				);
		}

		#endregion

		#endregion

		#region #[Import] [SetCapture]

		/// <summary>
		/// <![CDATA[SetCapture]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>

		[DllImport(LibName, EntryPoint = "SetCapture", ExactSpelling = true)]
		public static extern WindowHandle SetCapture(
			WindowHandle hwnd
		);

		#endregion

		#region #[Import] [ReleaseCapture]


		/// <summary>
		/// <![CDATA[ReleaseCapture]]> from <![CDATA[user32.dll]]>
		/// </summary>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ReleaseCapture(
			
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__ReleaseCapture(
					
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "ReleaseCapture", ExactSpelling = true)]
			static extern Bool32 __ReleaseCapture(
				
			);
		}

		#endregion

		#region #[Import] [GetAsyncKeyState]

		/// <summary>
		/// <![CDATA[GetAsyncKeyState]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="vKey">[Value] </param>

		[DllImport(LibName, EntryPoint = "GetAsyncKeyState", ExactSpelling = true)]
		public static extern KeyState GetAsyncKeyState(
			VirtualKey vKey
		);

		#endregion

		#region #[Import] [GetKeyState]

		/// <summary>
		/// <![CDATA[GetKeyState]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="vKey">[Value] </param>

		[DllImport(LibName, EntryPoint = "GetKeyState", ExactSpelling = true)]
		public static extern KeyState GetKeyState(
			VirtualKey vKey
		);

		#endregion

		#region #[Import] [GetCursorPos]


		/// <summary>
		/// <![CDATA[GetCursorPos]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="point">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetCursorPos(
			Point32* point
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__GetCursorPos(
					point
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "GetCursorPos", ExactSpelling = true)]
			static extern Bool32 __GetCursorPos(
				Point32* point
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetCursorPos]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="point">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 GetCursorPos(
			scoped out Point32 point
		)
		{
			Unsafe.SkipInit(out point);

			fixed (Point32* fixed_point = &point)
				return GetCursorPos(
					fixed_point
				);
		}

		#endregion

		#endregion

		#region #[Import] [SetCursorPos]


		/// <summary>
		/// <![CDATA[SetCursorPos]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="x">[Value] </param>
		/// <param name="y">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetCursorPos(
			int x,
			int y
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetCursorPos(
					x,
					y
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetCursorPos", ExactSpelling = true)]
			static extern Bool32 __SetCursorPos(
				int x,
				int y
			);
		}

		#endregion

		#region #[Import] [SetCursor]

		/// <summary>
		/// <![CDATA[SetCursor]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="cursorHandle">[Value] If null, removes the cursor from the screen.</param>

		[DllImport(LibName, EntryPoint = "SetCursor", ExactSpelling = true)]
		public static extern CursorHandle SetCursor(
			CursorHandle cursorHandle
		);

		#endregion

	#endregion

	#region #[1] [Layered windows]

		#region #[Import] [SetLayeredWindowAttributes]


		/// <summary>
		/// <![CDATA[SetLayeredWindowAttributes]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="alphaFlag">[Value] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SetLayeredWindowAttributes(
			WindowHandle hwnd,
			ColorRGBX32 keyColor,
			Bool8 alphaFlag,
			LayeredWindowFlags flags
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__SetLayeredWindowAttributes(
					hwnd,
					keyColor,
					alphaFlag,
					flags
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "SetLayeredWindowAttributes", ExactSpelling = true)]
			static extern Bool32 __SetLayeredWindowAttributes(
				WindowHandle hwnd,
				ColorRGBX32 keyColor,
				Bool8 alphaFlag,
				LayeredWindowFlags flags
			);
		}

		#endregion

		#region #[Import] [UpdateLayeredWindow]


		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			Point32* destPoint,
			Size32* size,
			DeviceContextHandle srcDCHandle,
			Point32* srcPoint,
			ColorRGBX32 keyColor,
			MSimg32.BlendFunction* blend,
			UpdateLayeredWindowFlags flags
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					destPoint,
					size,
					srcDCHandle,
					srcPoint,
					keyColor,
					blend,
					flags
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "UpdateLayeredWindow", ExactSpelling = true)]
			static extern Bool32 __UpdateLayeredWindow(
				WindowHandle hwnd,
				DeviceContextHandle dstDCHandle,
				Point32* destPoint,
				Size32* size,
				DeviceContextHandle srcDCHandle,
				Point32* srcPoint,
				ColorRGBX32 keyColor,
				MSimg32.BlendFunction* blend,
				UpdateLayeredWindowFlags flags
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			Point32* destPoint,
			Size32* size,
			DeviceContextHandle srcDCHandle,
			Point32* srcPoint,
			ColorRGBX32 keyColor,
			scoped in MSimg32.BlendFunction blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (MSimg32.BlendFunction* fixed_blend = &blend)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					destPoint,
					size,
					srcDCHandle,
					srcPoint,
					keyColor,
					fixed_blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			Point32* destPoint,
			Size32* size,
			DeviceContextHandle srcDCHandle,
			scoped in Point32 srcPoint,
			ColorRGBX32 keyColor,
			MSimg32.BlendFunction* blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Point32* fixed_srcPoint = &srcPoint)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					destPoint,
					size,
					srcDCHandle,
					fixed_srcPoint,
					keyColor,
					blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			Point32* destPoint,
			Size32* size,
			DeviceContextHandle srcDCHandle,
			scoped in Point32 srcPoint,
			ColorRGBX32 keyColor,
			scoped in MSimg32.BlendFunction blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Point32* fixed_srcPoint = &srcPoint)
			fixed (MSimg32.BlendFunction* fixed_blend = &blend)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					destPoint,
					size,
					srcDCHandle,
					fixed_srcPoint,
					keyColor,
					fixed_blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			Point32* destPoint,
			scoped in Size32 size,
			DeviceContextHandle srcDCHandle,
			Point32* srcPoint,
			ColorRGBX32 keyColor,
			MSimg32.BlendFunction* blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Size32* fixed_size = &size)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					destPoint,
					fixed_size,
					srcDCHandle,
					srcPoint,
					keyColor,
					blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			Point32* destPoint,
			scoped in Size32 size,
			DeviceContextHandle srcDCHandle,
			Point32* srcPoint,
			ColorRGBX32 keyColor,
			scoped in MSimg32.BlendFunction blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Size32* fixed_size = &size)
			fixed (MSimg32.BlendFunction* fixed_blend = &blend)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					destPoint,
					fixed_size,
					srcDCHandle,
					srcPoint,
					keyColor,
					fixed_blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			Point32* destPoint,
			scoped in Size32 size,
			DeviceContextHandle srcDCHandle,
			scoped in Point32 srcPoint,
			ColorRGBX32 keyColor,
			MSimg32.BlendFunction* blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Size32* fixed_size = &size)
			fixed (Point32* fixed_srcPoint = &srcPoint)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					destPoint,
					fixed_size,
					srcDCHandle,
					fixed_srcPoint,
					keyColor,
					blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			Point32* destPoint,
			scoped in Size32 size,
			DeviceContextHandle srcDCHandle,
			scoped in Point32 srcPoint,
			ColorRGBX32 keyColor,
			scoped in MSimg32.BlendFunction blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Size32* fixed_size = &size)
			fixed (Point32* fixed_srcPoint = &srcPoint)
			fixed (MSimg32.BlendFunction* fixed_blend = &blend)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					destPoint,
					fixed_size,
					srcDCHandle,
					fixed_srcPoint,
					keyColor,
					fixed_blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			scoped in Point32 destPoint,
			Size32* size,
			DeviceContextHandle srcDCHandle,
			Point32* srcPoint,
			ColorRGBX32 keyColor,
			MSimg32.BlendFunction* blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Point32* fixed_destPoint = &destPoint)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					fixed_destPoint,
					size,
					srcDCHandle,
					srcPoint,
					keyColor,
					blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			scoped in Point32 destPoint,
			Size32* size,
			DeviceContextHandle srcDCHandle,
			Point32* srcPoint,
			ColorRGBX32 keyColor,
			scoped in MSimg32.BlendFunction blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Point32* fixed_destPoint = &destPoint)
			fixed (MSimg32.BlendFunction* fixed_blend = &blend)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					fixed_destPoint,
					size,
					srcDCHandle,
					srcPoint,
					keyColor,
					fixed_blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			scoped in Point32 destPoint,
			Size32* size,
			DeviceContextHandle srcDCHandle,
			scoped in Point32 srcPoint,
			ColorRGBX32 keyColor,
			MSimg32.BlendFunction* blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Point32* fixed_destPoint = &destPoint)
			fixed (Point32* fixed_srcPoint = &srcPoint)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					fixed_destPoint,
					size,
					srcDCHandle,
					fixed_srcPoint,
					keyColor,
					blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			scoped in Point32 destPoint,
			Size32* size,
			DeviceContextHandle srcDCHandle,
			scoped in Point32 srcPoint,
			ColorRGBX32 keyColor,
			scoped in MSimg32.BlendFunction blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Point32* fixed_destPoint = &destPoint)
			fixed (Point32* fixed_srcPoint = &srcPoint)
			fixed (MSimg32.BlendFunction* fixed_blend = &blend)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					fixed_destPoint,
					size,
					srcDCHandle,
					fixed_srcPoint,
					keyColor,
					fixed_blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			scoped in Point32 destPoint,
			scoped in Size32 size,
			DeviceContextHandle srcDCHandle,
			Point32* srcPoint,
			ColorRGBX32 keyColor,
			MSimg32.BlendFunction* blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Point32* fixed_destPoint = &destPoint)
			fixed (Size32* fixed_size = &size)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					fixed_destPoint,
					fixed_size,
					srcDCHandle,
					srcPoint,
					keyColor,
					blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			scoped in Point32 destPoint,
			scoped in Size32 size,
			DeviceContextHandle srcDCHandle,
			Point32* srcPoint,
			ColorRGBX32 keyColor,
			scoped in MSimg32.BlendFunction blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Point32* fixed_destPoint = &destPoint)
			fixed (Size32* fixed_size = &size)
			fixed (MSimg32.BlendFunction* fixed_blend = &blend)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					fixed_destPoint,
					fixed_size,
					srcDCHandle,
					srcPoint,
					keyColor,
					fixed_blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			scoped in Point32 destPoint,
			scoped in Size32 size,
			DeviceContextHandle srcDCHandle,
			scoped in Point32 srcPoint,
			ColorRGBX32 keyColor,
			MSimg32.BlendFunction* blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Point32* fixed_destPoint = &destPoint)
			fixed (Size32* fixed_size = &size)
			fixed (Point32* fixed_srcPoint = &srcPoint)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					fixed_destPoint,
					fixed_size,
					srcDCHandle,
					fixed_srcPoint,
					keyColor,
					blend,
					flags
				);
		}
		/// <summary>
		/// <![CDATA[UpdateLayeredWindow]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="dstDCHandle">[Value] </param>
		/// <param name="destPoint">[Pointer] [Optional] [In] </param>
		/// <param name="size">[Pointer] [Optional] [In] </param>
		/// <param name="srcDCHandle">[Value] </param>
		/// <param name="srcPoint">[Pointer] [Optional] [In] </param>
		/// <param name="keyColor">[Value] </param>
		/// <param name="blend">[Pointer] [Optional] [In] </param>
		/// <param name="flags">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 UpdateLayeredWindow(
			WindowHandle hwnd,
			DeviceContextHandle dstDCHandle,
			scoped in Point32 destPoint,
			scoped in Size32 size,
			DeviceContextHandle srcDCHandle,
			scoped in Point32 srcPoint,
			ColorRGBX32 keyColor,
			scoped in MSimg32.BlendFunction blend,
			UpdateLayeredWindowFlags flags
		)
		{
			fixed (Point32* fixed_destPoint = &destPoint)
			fixed (Size32* fixed_size = &size)
			fixed (Point32* fixed_srcPoint = &srcPoint)
			fixed (MSimg32.BlendFunction* fixed_blend = &blend)
				return UpdateLayeredWindow(
					hwnd,
					dstDCHandle,
					fixed_destPoint,
					fixed_size,
					srcDCHandle,
					fixed_srcPoint,
					keyColor,
					fixed_blend,
					flags
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [MessageBox]

		#region #[Import] [MessageBoxW]


		/// <summary>
		/// <![CDATA[MessageBoxW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="text">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="caption">[String] [Utf16] [Optional] [In] Null-terminated. If null, defaults to 'Error'.</param>
		/// <param name="type">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MessageBoxResult MessageBoxW(
			WindowHandle hwnd,
			char* text,
			char* caption,
			MessageBoxStyles type
		)
		{
			int __lastError;
            MessageBoxResult __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__MessageBoxW(
					hwnd,
					text,
					caption,
					type
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "MessageBoxW", ExactSpelling = true)]
			static extern MessageBoxResult __MessageBoxW(
				WindowHandle hwnd,
				char* text,
				char* caption,
				MessageBoxStyles type
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[MessageBoxW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="text">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="caption">[String] [Utf16] [Optional] [In] Null-terminated. If null, defaults to 'Error'.</param>
		/// <param name="type">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MessageBoxResult MessageBoxW(
			WindowHandle hwnd,
			char* text,
			scoped ReadOnlySpan<char> caption,
			MessageBoxStyles type
		)
		{
			fixed (char* fixed_caption = caption)
				return MessageBoxW(
					hwnd,
					text,
					fixed_caption,
					type
				);
		}
		/// <summary>
		/// <![CDATA[MessageBoxW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="text">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="caption">[String] [Utf16] [Optional] [In] Null-terminated. If null, defaults to 'Error'.</param>
		/// <param name="type">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MessageBoxResult MessageBoxW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> text,
			char* caption,
			MessageBoxStyles type
		)
		{
			fixed (char* fixed_text = text)
				return MessageBoxW(
					hwnd,
					fixed_text,
					caption,
					type
				);
		}
		/// <summary>
		/// <![CDATA[MessageBoxW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="text">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="caption">[String] [Utf16] [Optional] [In] Null-terminated. If null, defaults to 'Error'.</param>
		/// <param name="type">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MessageBoxResult MessageBoxW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> text,
			scoped ReadOnlySpan<char> caption,
			MessageBoxStyles type
		)
		{
			fixed (char* fixed_text = text)
			fixed (char* fixed_caption = caption)
				return MessageBoxW(
					hwnd,
					fixed_text,
					fixed_caption,
					type
				);
		}

		#endregion

		#endregion

		#region #[Import] [MessageBoxIndirectW]


		/// <summary>
		/// <![CDATA[MessageBoxIndirectW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="mbp">[Pointer] [In] cbSize must be set to sizeof(MessageBoxParams).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MessageBoxResult MessageBoxIndirectW(
			MessageBoxParams* mbp
		)
		{
			int __lastError;
            MessageBoxResult __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__MessageBoxIndirectW(
					mbp
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "MessageBoxIndirectW", ExactSpelling = true)]
			static extern MessageBoxResult __MessageBoxIndirectW(
				MessageBoxParams* mbp
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[MessageBoxIndirectW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="mbp">[Pointer] [In] cbSize must be set to sizeof(MessageBoxParams).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static MessageBoxResult MessageBoxIndirectW(
			scoped in MessageBoxParams mbp
		)
		{
			fixed (MessageBoxParams* fixed_mbp = &mbp)
				return MessageBoxIndirectW(
					fixed_mbp
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Cursor]

		#region #[Import] [LoadCursorW]


		/// <summary>
		/// <![CDATA[LoadCursorW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="instanceHandle">[Value] If null, loads a predefined system cursor.</param>
		/// <param name="cursorName">[String] [Utf16] [In] Null-terminated, or resource ID in low-order word.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static CursorHandle LoadCursorW(
			InstanceHandle instanceHandle,
			char* cursorName
		)
		{
			int __lastError;
            CursorHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__LoadCursorW(
					instanceHandle,
					cursorName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "LoadCursorW", ExactSpelling = true)]
			static extern CursorHandle __LoadCursorW(
				InstanceHandle instanceHandle,
				char* cursorName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[LoadCursorW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="instanceHandle">[Value] If null, loads a predefined system cursor.</param>
		/// <param name="cursorName">[String] [Utf16] [In] Null-terminated, or resource ID in low-order word.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static CursorHandle LoadCursorW(
			InstanceHandle instanceHandle,
			scoped ReadOnlySpan<char> cursorName
		)
		{
			fixed (char* fixed_cursorName = cursorName)
				return LoadCursorW(
					instanceHandle,
					fixed_cursorName
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[1] [Icons]

		#region #[Import] [LoadIconW]


		/// <summary>
		/// <![CDATA[LoadIconW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="instanceHandle">[Value] If null, loads a predefined system icon.</param>
		/// <param name="iconName">[String] [Utf16] [In] Null-terminated, or resource ID in low-order word.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IconHandle LoadIconW(
			InstanceHandle instanceHandle,
			char* iconName
		)
		{
			int __lastError;
            IconHandle __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__LoadIconW(
					instanceHandle,
					iconName
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "LoadIconW", ExactSpelling = true)]
			static extern IconHandle __LoadIconW(
				InstanceHandle instanceHandle,
				char* iconName
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[LoadIconW]]> from <![CDATA[user32.dll]]>
		/// </summary>
		/// <param name="instanceHandle">[Value] If null, loads a predefined system icon.</param>
		/// <param name="iconName">[String] [Utf16] [In] Null-terminated, or resource ID in low-order word.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static IconHandle LoadIconW(
			InstanceHandle instanceHandle,
			scoped ReadOnlySpan<char> iconName
		)
		{
			fixed (char* fixed_iconName = iconName)
				return LoadIconW(
					instanceHandle,
					fixed_iconName
				);
		}

		#endregion

		#endregion

	#endregion

	#endregion
}
#nullable disable
