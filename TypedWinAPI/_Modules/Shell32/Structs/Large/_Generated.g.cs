#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Shell32;

/// <summary>
/// Blittable (unmanaged) large struct with size 112. Abstraction over Win32 SHELLEXECUTEINFOW
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 112)]
public unsafe partial struct SHELLEXECUTEINFOW
{

	#region Fields

	[FieldOffset(0)] public readonly uint cbSize;

	[FieldOffset(4)] public ExecuteMask fMask;

	[FieldOffset(8)] public User32.WindowHandle hwnd;

	[FieldOffset(16)] public char* lpVerb;

	[FieldOffset(24)] public char* lpFile;

	[FieldOffset(32)] public char* lpParameters;

	[FieldOffset(40)] public char* lpDirectory;

	[FieldOffset(48)] public User32.ShowWindowCommand nShow;

	[FieldOffset(56)] public Kernel32.InstanceHandle hInstApp;

	[FieldOffset(64)] public SHITEMID* lpIDList;

	[FieldOffset(72)] public char* lpClass;

	[FieldOffset(80)] public ADVAPI32.KeyHandle hKeyClass;

	[FieldOffset(88)] public User32.HotKey dwHotKey;

	[FieldOffset(96)] public User32.IconHandle hIcon;

	[FieldOffset(96)] public User32.MonitorHandle hMonitor;

	[FieldOffset(104)] public Kernel32.ProcessHandle hProcess;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is SHELLEXECUTEINFOW other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in SHELLEXECUTEINFOW other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in SHELLEXECUTEINFOW a, scoped in SHELLEXECUTEINFOW b)
	{
		return
		a.cbSize == b.cbSize &&

		a.fMask == b.fMask &&

		a.hwnd == b.hwnd &&

		a.lpVerb == b.lpVerb &&

		a.lpFile == b.lpFile &&

		a.lpParameters == b.lpParameters &&

		a.lpDirectory == b.lpDirectory &&

		a.nShow == b.nShow &&

		a.hInstApp == b.hInstApp &&

		a.lpIDList == b.lpIDList &&

		a.lpClass == b.lpClass &&

		a.hKeyClass == b.hKeyClass &&

		a.dwHotKey == b.dwHotKey &&

		a.hIcon == b.hIcon &&

		a.hProcess == b.hProcess
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in SHELLEXECUTEINFOW a, scoped in SHELLEXECUTEINFOW b)
	{
		return
		!(a.cbSize == b.cbSize) ||

		!(a.fMask == b.fMask) ||

		!(a.hwnd == b.hwnd) ||

		!(a.lpVerb == b.lpVerb) ||

		!(a.lpFile == b.lpFile) ||

		!(a.lpParameters == b.lpParameters) ||

		!(a.lpDirectory == b.lpDirectory) ||

		!(a.nShow == b.nShow) ||

		!(a.hInstApp == b.hInstApp) ||

		!(a.lpIDList == b.lpIDList) ||

		!(a.lpClass == b.lpClass) ||

		!(a.hKeyClass == b.hKeyClass) ||

		!(a.dwHotKey == b.dwHotKey) ||

		!(a.hIcon == b.hIcon) ||

		!(a.hProcess == b.hProcess)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	SHELLEXECUTEINFOW
	{
		cbSize: {{cbSize}},

		fMask: {{fMask}},

		hwnd: {{hwnd}},

		lpVerb: {{(ulong)lpVerb:X16}},

		lpFile: {{(ulong)lpFile:X16}},

		lpParameters: {{(ulong)lpParameters:X16}},

		lpDirectory: {{(ulong)lpDirectory:X16}},

		nShow: {{nShow}},

		hInstApp: {{hInstApp}},

		lpIDList: {{(ulong)lpIDList:X16}},

		lpClass: {{(ulong)lpClass:X16}},

		hKeyClass: {{hKeyClass}},

		dwHotKey: {{dwHotKey}},

		hIcon: {{hIcon}},

		hMonitor: {{hMonitor}},

		hProcess: {{hProcess}}
	}
	""";

	#endregion
#endif
}
#nullable disable


