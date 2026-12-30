


#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

using TypedWinAPI.ADVAPI32;
using TypedWinAPI.User32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.Shell32;

/// <summary>
/// API imports from <![CDATA[shell32.dll]]>
/// </summary>
public static unsafe partial class Shell32
{
	public const string LibName = "shell32.dll";

	#region #[0] [Execution and operations]

		#region #[Import] [ShellExecuteExW]


		/// <summary>
		/// <![CDATA[ShellExecuteExW]]> from <![CDATA[shell32.dll]]>
		/// </summary>
		/// <param name="pExecInfo">[Pointer] [InOut] cbSize must be set to sizeof(ShellExecuteInfo).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ShellExecuteExW(
			ShellExecuteInfo* pExecInfo
		)
		{
			int __lastError;
            Bool32 __retVal;
            {
                Marshal.SetLastSystemError(0);
                __retVal =
				__ShellExecuteExW(
					pExecInfo
				);
                __lastError = Marshal.GetLastSystemError();
            }

            Marshal.SetLastPInvokeError(__lastError);
            return __retVal;

			[DllImport(LibName, EntryPoint = "ShellExecuteExW", ExactSpelling = true)]
			static extern Bool32 __ShellExecuteExW(
				ShellExecuteInfo* pExecInfo
			);
		}

		#region [Variants]
		/// <summary>
		/// <![CDATA[ShellExecuteExW]]> from <![CDATA[shell32.dll]]>
		/// </summary>
		/// <param name="pExecInfo">[Pointer] [InOut] cbSize must be set to sizeof(ShellExecuteInfo).</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 ShellExecuteExW(
			scoped ref ShellExecuteInfo pExecInfo
		)
		{
			fixed (ShellExecuteInfo* fixed_pExecInfo = &pExecInfo)
				return ShellExecuteExW(
					fixed_pExecInfo
				);
		}

		#endregion

		#endregion

		#region #[Import] [ShellExecuteW]

		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[DllImport(LibName, EntryPoint = "ShellExecuteW", ExactSpelling = true)]
		public static extern InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			char* lpOperation,
			char* lpFile,
			char* lpParameters,
			char* lpDirectory,
			ShowWindowCommand nShowCmd
		);

		#region [Variants]
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			char* lpOperation,
			char* lpFile,
			char* lpParameters,
			scoped ReadOnlySpan<char> lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpDirectory = lpDirectory)
				return ShellExecuteW(
					hwnd,
					lpOperation,
					lpFile,
					lpParameters,
					fixed_lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			char* lpOperation,
			char* lpFile,
			scoped ReadOnlySpan<char> lpParameters,
			char* lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpParameters = lpParameters)
				return ShellExecuteW(
					hwnd,
					lpOperation,
					lpFile,
					fixed_lpParameters,
					lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			char* lpOperation,
			char* lpFile,
			scoped ReadOnlySpan<char> lpParameters,
			scoped ReadOnlySpan<char> lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpParameters = lpParameters)
			fixed (char* fixed_lpDirectory = lpDirectory)
				return ShellExecuteW(
					hwnd,
					lpOperation,
					lpFile,
					fixed_lpParameters,
					fixed_lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			char* lpOperation,
			scoped ReadOnlySpan<char> lpFile,
			char* lpParameters,
			char* lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpFile = lpFile)
				return ShellExecuteW(
					hwnd,
					lpOperation,
					fixed_lpFile,
					lpParameters,
					lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			char* lpOperation,
			scoped ReadOnlySpan<char> lpFile,
			char* lpParameters,
			scoped ReadOnlySpan<char> lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpFile = lpFile)
			fixed (char* fixed_lpDirectory = lpDirectory)
				return ShellExecuteW(
					hwnd,
					lpOperation,
					fixed_lpFile,
					lpParameters,
					fixed_lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			char* lpOperation,
			scoped ReadOnlySpan<char> lpFile,
			scoped ReadOnlySpan<char> lpParameters,
			char* lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpFile = lpFile)
			fixed (char* fixed_lpParameters = lpParameters)
				return ShellExecuteW(
					hwnd,
					lpOperation,
					fixed_lpFile,
					fixed_lpParameters,
					lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			char* lpOperation,
			scoped ReadOnlySpan<char> lpFile,
			scoped ReadOnlySpan<char> lpParameters,
			scoped ReadOnlySpan<char> lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpFile = lpFile)
			fixed (char* fixed_lpParameters = lpParameters)
			fixed (char* fixed_lpDirectory = lpDirectory)
				return ShellExecuteW(
					hwnd,
					lpOperation,
					fixed_lpFile,
					fixed_lpParameters,
					fixed_lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> lpOperation,
			char* lpFile,
			char* lpParameters,
			char* lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpOperation = lpOperation)
				return ShellExecuteW(
					hwnd,
					fixed_lpOperation,
					lpFile,
					lpParameters,
					lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> lpOperation,
			char* lpFile,
			char* lpParameters,
			scoped ReadOnlySpan<char> lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpOperation = lpOperation)
			fixed (char* fixed_lpDirectory = lpDirectory)
				return ShellExecuteW(
					hwnd,
					fixed_lpOperation,
					lpFile,
					lpParameters,
					fixed_lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> lpOperation,
			char* lpFile,
			scoped ReadOnlySpan<char> lpParameters,
			char* lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpOperation = lpOperation)
			fixed (char* fixed_lpParameters = lpParameters)
				return ShellExecuteW(
					hwnd,
					fixed_lpOperation,
					lpFile,
					fixed_lpParameters,
					lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> lpOperation,
			char* lpFile,
			scoped ReadOnlySpan<char> lpParameters,
			scoped ReadOnlySpan<char> lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpOperation = lpOperation)
			fixed (char* fixed_lpParameters = lpParameters)
			fixed (char* fixed_lpDirectory = lpDirectory)
				return ShellExecuteW(
					hwnd,
					fixed_lpOperation,
					lpFile,
					fixed_lpParameters,
					fixed_lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> lpOperation,
			scoped ReadOnlySpan<char> lpFile,
			char* lpParameters,
			char* lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpOperation = lpOperation)
			fixed (char* fixed_lpFile = lpFile)
				return ShellExecuteW(
					hwnd,
					fixed_lpOperation,
					fixed_lpFile,
					lpParameters,
					lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> lpOperation,
			scoped ReadOnlySpan<char> lpFile,
			char* lpParameters,
			scoped ReadOnlySpan<char> lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpOperation = lpOperation)
			fixed (char* fixed_lpFile = lpFile)
			fixed (char* fixed_lpDirectory = lpDirectory)
				return ShellExecuteW(
					hwnd,
					fixed_lpOperation,
					fixed_lpFile,
					lpParameters,
					fixed_lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> lpOperation,
			scoped ReadOnlySpan<char> lpFile,
			scoped ReadOnlySpan<char> lpParameters,
			char* lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpOperation = lpOperation)
			fixed (char* fixed_lpFile = lpFile)
			fixed (char* fixed_lpParameters = lpParameters)
				return ShellExecuteW(
					hwnd,
					fixed_lpOperation,
					fixed_lpFile,
					fixed_lpParameters,
					lpDirectory,
					nShowCmd
				);
		}
		/// <summary>
		/// Returns a value <![CDATA[>]]> 32 on success; <![CDATA[<=]]> 32 is an error code (not a real InstanceHandle). Does not set LastError.
		/// </summary>
		/// <param name="hwnd">[Value] </param>
		/// <param name="lpOperation">[String] [Utf16] [Optional] [In] Null-terminated verb (e.g. 'open', 'runas'). If null, uses the default verb.</param>
		/// <param name="lpFile">[String] [Utf16] [In] Null-terminated.</param>
		/// <param name="lpParameters">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="lpDirectory">[String] [Utf16] [Optional] [In] Null-terminated.</param>
		/// <param name="nShowCmd">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static InstanceHandle ShellExecuteW(
			WindowHandle hwnd,
			scoped ReadOnlySpan<char> lpOperation,
			scoped ReadOnlySpan<char> lpFile,
			scoped ReadOnlySpan<char> lpParameters,
			scoped ReadOnlySpan<char> lpDirectory,
			ShowWindowCommand nShowCmd
		)
		{
			fixed (char* fixed_lpOperation = lpOperation)
			fixed (char* fixed_lpFile = lpFile)
			fixed (char* fixed_lpParameters = lpParameters)
			fixed (char* fixed_lpDirectory = lpDirectory)
				return ShellExecuteW(
					hwnd,
					fixed_lpOperation,
					fixed_lpFile,
					fixed_lpParameters,
					fixed_lpDirectory,
					nShowCmd
				);
		}

		#endregion

		#endregion

		#region #[Import] [SHFileOperationW]

		/// <summary>
		/// Returns 0 on success, or an error code (not standard Win32). Deprecated; prefer IFileOperation.
		/// </summary>
		/// <param name="lpFileOp">[Pointer] [InOut] pFrom and pTo must be double-null-terminated.</param>

		[DllImport(LibName, EntryPoint = "SHFileOperationW", ExactSpelling = true)]
		public static extern int SHFileOperationW(
			ShellFileOperationInfo* lpFileOp
		);

		#region [Variants]
		/// <summary>
		/// Returns 0 on success, or an error code (not standard Win32). Deprecated; prefer IFileOperation.
		/// </summary>
		/// <param name="lpFileOp">[Pointer] [InOut] pFrom and pTo must be double-null-terminated.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int SHFileOperationW(
			scoped ref ShellFileOperationInfo lpFileOp
		)
		{
			fixed (ShellFileOperationInfo* fixed_lpFileOp = &lpFileOp)
				return SHFileOperationW(
					fixed_lpFileOp
				);
		}

		#endregion

		#endregion

	#endregion

	#region #[0] [Special folders and Known folders]

		#region #[Import] [SHGetKnownFolderPath]

		/// <summary>
		/// <![CDATA[SHGetKnownFolderPath]]> from <![CDATA[shell32.dll]]>
		/// </summary>
		/// <param name="rfid">[Pointer] [In] </param>
		/// <param name="dwFlags">[Value] </param>
		/// <param name="hToken">[Value] If null, uses current user; -1 uses default user.</param>
		/// <param name="ppszPath">[Pointer] [Out] Must be freed with CoTaskMemFree.</param>

		[DllImport(LibName, EntryPoint = "SHGetKnownFolderPath", ExactSpelling = true)]
		public static extern HResult SHGetKnownFolderPath(
			Guid* rfid,
			KnownFolderFlags dwFlags,
			TokenHandle hToken,
			char** ppszPath
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[SHGetKnownFolderPath]]> from <![CDATA[shell32.dll]]>
		/// </summary>
		/// <param name="rfid">[Pointer] [In] </param>
		/// <param name="dwFlags">[Value] </param>
		/// <param name="hToken">[Value] If null, uses current user; -1 uses default user.</param>
		/// <param name="ppszPath">[Pointer] [Out] Must be freed with CoTaskMemFree.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HResult SHGetKnownFolderPath(
			Guid* rfid,
			KnownFolderFlags dwFlags,
			TokenHandle hToken,
			scoped out char* ppszPath
		)
		{
			ppszPath = null; //Instead of Unsafe.SkipInit(out ppszPath) cause generic can't be pointer type.

			fixed (char** fixed_ppszPath = &ppszPath)
				return SHGetKnownFolderPath(
					rfid,
					dwFlags,
					hToken,
					fixed_ppszPath
				);
		}
		/// <summary>
		/// <![CDATA[SHGetKnownFolderPath]]> from <![CDATA[shell32.dll]]>
		/// </summary>
		/// <param name="rfid">[Pointer] [In] </param>
		/// <param name="dwFlags">[Value] </param>
		/// <param name="hToken">[Value] If null, uses current user; -1 uses default user.</param>
		/// <param name="ppszPath">[Pointer] [Out] Must be freed with CoTaskMemFree.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HResult SHGetKnownFolderPath(
			scoped in Guid rfid,
			KnownFolderFlags dwFlags,
			TokenHandle hToken,
			char** ppszPath
		)
		{
			fixed (Guid* fixed_rfid = &rfid)
				return SHGetKnownFolderPath(
					fixed_rfid,
					dwFlags,
					hToken,
					ppszPath
				);
		}
		/// <summary>
		/// <![CDATA[SHGetKnownFolderPath]]> from <![CDATA[shell32.dll]]>
		/// </summary>
		/// <param name="rfid">[Pointer] [In] </param>
		/// <param name="dwFlags">[Value] </param>
		/// <param name="hToken">[Value] If null, uses current user; -1 uses default user.</param>
		/// <param name="ppszPath">[Pointer] [Out] Must be freed with CoTaskMemFree.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HResult SHGetKnownFolderPath(
			scoped in Guid rfid,
			KnownFolderFlags dwFlags,
			TokenHandle hToken,
			scoped out char* ppszPath
		)
		{
			ppszPath = null; //Instead of Unsafe.SkipInit(out ppszPath) cause generic can't be pointer type.

			fixed (Guid* fixed_rfid = &rfid)
			fixed (char** fixed_ppszPath = &ppszPath)
				return SHGetKnownFolderPath(
					fixed_rfid,
					dwFlags,
					hToken,
					fixed_ppszPath
				);
		}

		#endregion

		#endregion

		#region #[Import] [SHGetFolderPathW]

		/// <summary>
		/// Deprecated; prefer SHGetKnownFolderPath.
		/// </summary>
		/// <param name="hwnd">[Value] Reserved; pass null.</param>
		/// <param name="csidl">[Value] </param>
		/// <param name="hToken">[Value] If null, uses current user; -1 uses default user.</param>
		/// <param name="dwFlags">[Value] </param>
		/// <param name="pszPath">[String] [Utf16] [Out] Buffer of at least MAX_PATH (260) chars.</param>

		[DllImport(LibName, EntryPoint = "SHGetFolderPathW", ExactSpelling = true)]
		public static extern HResult SHGetFolderPathW(
			WindowHandle hwnd,
			SpecialFolder csidl,
			TokenHandle hToken,
			ShellFolderPathType dwFlags,
			char* pszPath
		);

		#region [Variants]
		/// <summary>
		/// Deprecated; prefer SHGetKnownFolderPath.
		/// </summary>
		/// <param name="hwnd">[Value] Reserved; pass null.</param>
		/// <param name="csidl">[Value] </param>
		/// <param name="hToken">[Value] If null, uses current user; -1 uses default user.</param>
		/// <param name="dwFlags">[Value] </param>
		/// <param name="pszPath">[String] [Utf16] [Out] Buffer of at least MAX_PATH (260) chars.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HResult SHGetFolderPathW(
			WindowHandle hwnd,
			SpecialFolder csidl,
			TokenHandle hToken,
			ShellFolderPathType dwFlags,
			scoped Span<char> pszPath
		)
		{
			fixed (char* fixed_pszPath = pszPath)
				return SHGetFolderPathW(
					hwnd,
					csidl,
					hToken,
					dwFlags,
					fixed_pszPath
				);
		}

		#endregion

		#endregion

		#region #[Import] [SHGetSpecialFolderPathW]

		/// <summary>
		/// Deprecated; prefer SHGetKnownFolderPath.
		/// </summary>
		/// <param name="hwnd">[Value] Reserved; pass null.</param>
		/// <param name="pszPath">[String] [Utf16] [Out] Buffer of at least MAX_PATH (260) chars.</param>
		/// <param name="csidl">[Value] </param>
		/// <param name="fCreate">[Value] </param>

		[DllImport(LibName, EntryPoint = "SHGetSpecialFolderPathW", ExactSpelling = true)]
		public static extern Bool32 SHGetSpecialFolderPathW(
			WindowHandle hwnd,
			char* pszPath,
			SpecialFolder csidl,
			Bool32 fCreate
		);

		#region [Variants]
		/// <summary>
		/// Deprecated; prefer SHGetKnownFolderPath.
		/// </summary>
		/// <param name="hwnd">[Value] Reserved; pass null.</param>
		/// <param name="pszPath">[String] [Utf16] [Out] Buffer of at least MAX_PATH (260) chars.</param>
		/// <param name="csidl">[Value] </param>
		/// <param name="fCreate">[Value] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static Bool32 SHGetSpecialFolderPathW(
			WindowHandle hwnd,
			scoped Span<char> pszPath,
			SpecialFolder csidl,
			Bool32 fCreate
		)
		{
			fixed (char* fixed_pszPath = pszPath)
				return SHGetSpecialFolderPathW(
					hwnd,
					fixed_pszPath,
					csidl,
					fCreate
				);
		}

		#endregion

		#endregion

	#endregion
}
#nullable disable
