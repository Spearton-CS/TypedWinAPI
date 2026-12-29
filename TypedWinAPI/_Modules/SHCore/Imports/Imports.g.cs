

#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

using TypedWinAPI.User32;
using TypedWinAPI.Kernel32;

namespace TypedWinAPI.SHCore;

/// <summary>
/// API imports from <![CDATA[shcore.dll]]>
/// </summary>
public static unsafe partial class SHCore
{
	public const string LibName = "shcore.dll";

	#region #[0] [DPI]

		#region #[Import] [SetProcessDpiAwareness]

		/// <summary>
		/// Returns E_ACCESSDENIED if DPI awareness is already set. Prefer User32.SetProcessDpiAwarenessContext.
		/// </summary>
		/// <param name="value">[Value] </param>

		[DllImport(LibName, EntryPoint = "SetProcessDpiAwareness", ExactSpelling = true)]
		public static extern HRESULT SetProcessDpiAwareness(
			PROCESS_DPI_AWARENESS value
		);

		#endregion

		#region #[Import] [GetProcessDpiAwareness]

		/// <summary>
		/// <![CDATA[GetProcessDpiAwareness]]> from <![CDATA[shcore.dll]]>
		/// </summary>
		/// <param name="hProcess">[Value] If null, retrieves the awareness of the current process.</param>
		/// <param name="value">[Pointer] [Out] </param>

		[DllImport(LibName, EntryPoint = "GetProcessDpiAwareness", ExactSpelling = true)]
		public static extern HRESULT GetProcessDpiAwareness(
			ProcessHandle hProcess,
			PROCESS_DPI_AWARENESS* value
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetProcessDpiAwareness]]> from <![CDATA[shcore.dll]]>
		/// </summary>
		/// <param name="hProcess">[Value] If null, retrieves the awareness of the current process.</param>
		/// <param name="value">[Pointer] [Out] </param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HRESULT GetProcessDpiAwareness(
			ProcessHandle hProcess,
			scoped out PROCESS_DPI_AWARENESS value
		)
		{
			Unsafe.SkipInit(out value);

			fixed (PROCESS_DPI_AWARENESS* fixed_value = &value)
				return GetProcessDpiAwareness(
					hProcess,
					fixed_value
				);
		}

		#endregion

		#endregion

		#region #[Import] [GetDpiForMonitor]

		/// <summary>
		/// <![CDATA[GetDpiForMonitor]]> from <![CDATA[shcore.dll]]>
		/// </summary>
		/// <param name="hmon">[Value] </param>
		/// <param name="dpiType">[Value] </param>
		/// <param name="dpiX">[Pointer] [Out] Always equals dpiY; must not be null.</param>
		/// <param name="dpiY">[Pointer] [Out] Always equals dpiX; must not be null.</param>

		[DllImport(LibName, EntryPoint = "GetDpiForMonitor", ExactSpelling = true)]
		public static extern HRESULT GetDpiForMonitor(
			MonitorHandle hmon,
			MONITOR_DPI_TYPE dpiType,
			uint* dpiX,
			uint* dpiY
		);

		#region [Variants]
		/// <summary>
		/// <![CDATA[GetDpiForMonitor]]> from <![CDATA[shcore.dll]]>
		/// </summary>
		/// <param name="hmon">[Value] </param>
		/// <param name="dpiType">[Value] </param>
		/// <param name="dpiX">[Pointer] [Out] Always equals dpiY; must not be null.</param>
		/// <param name="dpiY">[Pointer] [Out] Always equals dpiX; must not be null.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HRESULT GetDpiForMonitor(
			MonitorHandle hmon,
			MONITOR_DPI_TYPE dpiType,
			uint* dpiX,
			scoped out uint dpiY
		)
		{
			Unsafe.SkipInit(out dpiY);

			fixed (uint* fixed_dpiY = &dpiY)
				return GetDpiForMonitor(
					hmon,
					dpiType,
					dpiX,
					fixed_dpiY
				);
		}
		/// <summary>
		/// <![CDATA[GetDpiForMonitor]]> from <![CDATA[shcore.dll]]>
		/// </summary>
		/// <param name="hmon">[Value] </param>
		/// <param name="dpiType">[Value] </param>
		/// <param name="dpiX">[Pointer] [Out] Always equals dpiY; must not be null.</param>
		/// <param name="dpiY">[Pointer] [Out] Always equals dpiX; must not be null.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HRESULT GetDpiForMonitor(
			MonitorHandle hmon,
			MONITOR_DPI_TYPE dpiType,
			scoped out uint dpiX,
			uint* dpiY
		)
		{
			Unsafe.SkipInit(out dpiX);

			fixed (uint* fixed_dpiX = &dpiX)
				return GetDpiForMonitor(
					hmon,
					dpiType,
					fixed_dpiX,
					dpiY
				);
		}
		/// <summary>
		/// <![CDATA[GetDpiForMonitor]]> from <![CDATA[shcore.dll]]>
		/// </summary>
		/// <param name="hmon">[Value] </param>
		/// <param name="dpiType">[Value] </param>
		/// <param name="dpiX">[Pointer] [Out] Always equals dpiY; must not be null.</param>
		/// <param name="dpiY">[Pointer] [Out] Always equals dpiX; must not be null.</param>

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static HRESULT GetDpiForMonitor(
			MonitorHandle hmon,
			MONITOR_DPI_TYPE dpiType,
			scoped out uint dpiX,
			scoped out uint dpiY
		)
		{
			Unsafe.SkipInit(out dpiX);

			Unsafe.SkipInit(out dpiY);

			fixed (uint* fixed_dpiX = &dpiX)
			fixed (uint* fixed_dpiY = &dpiY)
				return GetDpiForMonitor(
					hmon,
					dpiType,
					fixed_dpiX,
					fixed_dpiY
				);
		}

		#endregion

		#endregion

	#endregion
}
#nullable disable
