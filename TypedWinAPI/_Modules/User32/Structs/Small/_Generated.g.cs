#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.User32;

/// <summary>
/// Helper structure to decode keyboard message flags contained in lParam.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct KeyEventArgsFlags :
	IEqualityOperators<KeyEventArgsFlags, KeyEventArgsFlags, bool>, IEquatable<KeyEventArgsFlags>
{
	#region Construct

	public KeyEventArgsFlags(
LParam lParam
	)
	{
		this.lParam = lParam;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly LParam lParam;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is KeyEventArgsFlags other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(KeyEventArgsFlags other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(KeyEventArgsFlags a, KeyEventArgsFlags b)
	{
		return
		a.lParam == b.lParam
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(KeyEventArgsFlags a, KeyEventArgsFlags b)
	{
		return
		!(a.lParam == b.lParam)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	KeyEventArgsFlags
	{
		lParam: {{lParam}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 24. Abstraction over Win32 TRACKMOUSEEVENT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe readonly partial struct TRACKMOUSEEVENT :
	IEqualityOperators<TRACKMOUSEEVENT, TRACKMOUSEEVENT, bool>, IEquatable<TRACKMOUSEEVENT>
{

	#region Fields

	[FieldOffset(0)] public readonly uint cbSize;

	[FieldOffset(4)] public readonly TrackMouseEventFlags dwFlags;

	[FieldOffset(8)] public readonly WindowHandle hwndTrack;

	[FieldOffset(16)] public readonly uint dwHoverTime;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is TRACKMOUSEEVENT other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(TRACKMOUSEEVENT other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(TRACKMOUSEEVENT a, TRACKMOUSEEVENT b)
	{
		return
		a.cbSize == b.cbSize &&

		a.dwFlags == b.dwFlags &&

		a.hwndTrack == b.hwndTrack &&

		a.dwHoverTime == b.dwHoverTime
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(TRACKMOUSEEVENT a, TRACKMOUSEEVENT b)
	{
		return
		!(a.cbSize == b.cbSize) ||

		!(a.dwFlags == b.dwFlags) ||

		!(a.hwndTrack == b.hwndTrack) ||

		!(a.dwHoverTime == b.dwHoverTime)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	TRACKMOUSEEVENT
	{
		cbSize: {{cbSize}},

		dwFlags: {{dwFlags}},

		hwndTrack: {{hwndTrack}},

		dwHoverTime: {{dwHoverTime}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 40. Abstraction over Win32 MINMAXINFO
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct MINMAXINFO :
	IEqualityOperators<MINMAXINFO, MINMAXINFO, bool>, IEquatable<MINMAXINFO>
{
	#region Construct

	public MINMAXINFO(
Point32 ptReserved,
Point32 ptMaxSize,
Point32 ptMaxPosition,
Point32 ptMinTrackSize,
Point32 ptMaxTrackSize
	)
	{
		this.ptReserved = ptReserved;

		this.ptMaxSize = ptMaxSize;

		this.ptMaxPosition = ptMaxPosition;

		this.ptMinTrackSize = ptMinTrackSize;

		this.ptMaxTrackSize = ptMaxTrackSize;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public Point32 ptReserved;

	[FieldOffset(8)] public Point32 ptMaxSize;

	[FieldOffset(16)] public Point32 ptMaxPosition;

	[FieldOffset(24)] public Point32 ptMinTrackSize;

	[FieldOffset(32)] public Point32 ptMaxTrackSize;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is MINMAXINFO other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(MINMAXINFO other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(MINMAXINFO a, MINMAXINFO b)
	{
		return
		a.ptReserved == b.ptReserved &&

		a.ptMaxSize == b.ptMaxSize &&

		a.ptMaxPosition == b.ptMaxPosition &&

		a.ptMinTrackSize == b.ptMinTrackSize &&

		a.ptMaxTrackSize == b.ptMaxTrackSize
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(MINMAXINFO a, MINMAXINFO b)
	{
		return
		!(a.ptReserved == b.ptReserved) ||

		!(a.ptMaxSize == b.ptMaxSize) ||

		!(a.ptMaxPosition == b.ptMaxPosition) ||

		!(a.ptMinTrackSize == b.ptMinTrackSize) ||

		!(a.ptMaxTrackSize == b.ptMaxTrackSize)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	MINMAXINFO
	{
		ptReserved: {{ptReserved}},

		ptMaxSize: {{ptMaxSize}},

		ptMaxPosition: {{ptMaxPosition}},

		ptMinTrackSize: {{ptMinTrackSize}},

		ptMaxTrackSize: {{ptMaxTrackSize}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 48. Abstraction over Win32 MSG
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 48)]
public unsafe partial struct MSG :
	IEqualityOperators<MSG, MSG, bool>, IEquatable<MSG>
{
	#region Construct

	public MSG(
WindowHandle hwnd,
uint message,
LParam wParam,
WParam lParam,
uint time,
Point32 pt
	)
	{
		this.hwnd = hwnd;

		this.message = message;

		this.wParam = wParam;

		this.lParam = lParam;

		this.time = time;

		this.pt = pt;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public WindowHandle hwnd;

	[FieldOffset(8)] public uint message;

	[FieldOffset(16)] public LParam wParam;

	[FieldOffset(24)] public WParam lParam;

	[FieldOffset(32)] public uint time;

	[FieldOffset(36)] public Point32 pt;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is MSG other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(MSG other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(MSG a, MSG b)
	{
		return
		a.hwnd == b.hwnd &&

		a.message == b.message &&

		a.wParam == b.wParam &&

		a.lParam == b.lParam &&

		a.time == b.time &&

		a.pt == b.pt
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(MSG a, MSG b)
	{
		return
		!(a.hwnd == b.hwnd) ||

		!(a.message == b.message) ||

		!(a.wParam == b.wParam) ||

		!(a.lParam == b.lParam) ||

		!(a.time == b.time) ||

		!(a.pt == b.pt)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	MSG
	{
		hwnd: {{hwnd}},

		message: {{message}},

		wParam: {{wParam}},

		lParam: {{lParam}},

		time: {{time}},

		pt: {{pt}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 40. Abstraction over Win32 HELPINFO
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct HELPINFO :
	IEqualityOperators<HELPINFO, HELPINFO, bool>, IEquatable<HELPINFO>
{

	#region Fields

	[FieldOffset(0)] public uint cbSize;

	[FieldOffset(4)] public HelpInfoContextType iContextType;

	[FieldOffset(8)] public int iCtrlId;

	[FieldOffset(16)] public Handle hItemHandle;

	[FieldOffset(16)] public WindowHandle hItemHWND;

	[FieldOffset(16)] public MenuHandle hItemHMenu;

	[FieldOffset(24)] public ulong dwContextId;

	[FieldOffset(32)] public Point32 MousePos;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is HELPINFO other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(HELPINFO other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(HELPINFO a, HELPINFO b)
	{
		return
		a.cbSize == b.cbSize &&

		a.iContextType == b.iContextType &&

		a.iCtrlId == b.iCtrlId &&

		a.hItemHandle == b.hItemHandle &&

		a.dwContextId == b.dwContextId &&

		a.MousePos == b.MousePos
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(HELPINFO a, HELPINFO b)
	{
		return
		!(a.cbSize == b.cbSize) ||

		!(a.iContextType == b.iContextType) ||

		!(a.iCtrlId == b.iCtrlId) ||

		!(a.hItemHandle == b.hItemHandle) ||

		!(a.dwContextId == b.dwContextId) ||

		!(a.MousePos == b.MousePos)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	HELPINFO
	{
		cbSize: {{cbSize}},

		iContextType: {{iContextType}},

		iCtrlId: {{iCtrlId}},

		hItemHandle: {{hItemHandle}},

		hItemHWND: {{hItemHWND}},

		hItemHMenu: {{hItemHMenu}},

		dwContextId: {{dwContextId}},

		MousePos: {{MousePos}}
	}
	""";

	#endregion
#endif
}
#nullable disable


