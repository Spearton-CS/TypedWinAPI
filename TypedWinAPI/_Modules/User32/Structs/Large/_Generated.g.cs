#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.User32;

/// <summary>
/// Blittable (unmanaged) large struct with size 80. Abstraction over Win32 CREATESTRUCTW
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 80)]
public unsafe partial struct CREATESTRUCTW
{
	#region Construct

	public CREATESTRUCTW(
void* lpCreateParams,
Kernel32.InstanceHandle hInstance,
MenuHandle hMenu,
WindowHandle hwndParent,
int cy,
int cx,
int y,
int x,
WindowStyles style,
char* lpszName,
char* lpszClass,
WindowExStyles dwExStyle
	)
	{
		this.lpCreateParams = lpCreateParams;

		this.hInstance = hInstance;

		this.hMenu = hMenu;

		this.hwndParent = hwndParent;

		this.cy = cy;

		this.cx = cx;

		this.y = y;

		this.x = x;

		this.style = style;

		this.lpszName = lpszName;

		this.lpszClass = lpszClass;

		this.dwExStyle = dwExStyle;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public void* lpCreateParams;

	[FieldOffset(8)] public Kernel32.InstanceHandle hInstance;

	[FieldOffset(16)] public MenuHandle hMenu;

	[FieldOffset(24)] public WindowHandle hwndParent;

	[FieldOffset(32)] public int cy;

	[FieldOffset(36)] public int cx;

	[FieldOffset(40)] public int y;

	[FieldOffset(44)] public int x;

	[FieldOffset(48)] public WindowStyles style;

	[FieldOffset(56)] public char* lpszName;

	[FieldOffset(64)] public char* lpszClass;

	[FieldOffset(72)] public WindowExStyles dwExStyle;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is CREATESTRUCTW other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in CREATESTRUCTW other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in CREATESTRUCTW a, scoped in CREATESTRUCTW b)
	{
		return
		a.lpCreateParams == b.lpCreateParams &&

		a.hInstance == b.hInstance &&

		a.hMenu == b.hMenu &&

		a.hwndParent == b.hwndParent &&

		a.cy == b.cy &&

		a.cx == b.cx &&

		a.y == b.y &&

		a.x == b.x &&

		a.style == b.style &&

		a.lpszName == b.lpszName &&

		a.lpszClass == b.lpszClass &&

		a.dwExStyle == b.dwExStyle
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in CREATESTRUCTW a, scoped in CREATESTRUCTW b)
	{
		return
		!(a.lpCreateParams == b.lpCreateParams) ||

		!(a.hInstance == b.hInstance) ||

		!(a.hMenu == b.hMenu) ||

		!(a.hwndParent == b.hwndParent) ||

		!(a.cy == b.cy) ||

		!(a.cx == b.cx) ||

		!(a.y == b.y) ||

		!(a.x == b.x) ||

		!(a.style == b.style) ||

		!(a.lpszName == b.lpszName) ||

		!(a.lpszClass == b.lpszClass) ||

		!(a.dwExStyle == b.dwExStyle)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	CREATESTRUCTW
	{
		lpCreateParams: {{(ulong)lpCreateParams:X16}},

		hInstance: {{hInstance}},

		hMenu: {{hMenu}},

		hwndParent: {{hwndParent}},

		cy: {{cy}},

		cx: {{cx}},

		y: {{y}},

		x: {{x}},

		style: {{style}},

		lpszName: {{(ulong)lpszName:X16}},

		lpszClass: {{(ulong)lpszClass:X16}},

		dwExStyle: {{dwExStyle}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) large struct with size 72. Abstraction over Win32 PAINTSTRUCT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 72)]
public unsafe partial struct PAINTSTRUCT
{

	#region Fields

	[FieldOffset(0)] public GDI32.DeviceContextHandle hdc;

	[FieldOffset(8)] public Bool32 fErase;

	[FieldOffset(12)] public Rectangle32 rcPaint;

	[FieldOffset(28)] public Bool32 fRestore;

	[FieldOffset(32)] public Bool32 fIncUpdate;

	[FieldOffset(36)] public fixed byte rgbReserved[32];

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PAINTSTRUCT other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PAINTSTRUCT other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PAINTSTRUCT a, scoped in PAINTSTRUCT b)
	{
		return
		a.hdc == b.hdc &&

		a.fErase == b.fErase &&

		a.rcPaint == b.rcPaint &&

		a.fRestore == b.fRestore &&

		a.fIncUpdate == b.fIncUpdate &&

		MemoryMarshal.CreateReadOnlySpan< byte>(in a.rgbReserved[0], 32).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< byte>(in b.rgbReserved[0], 32))
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in PAINTSTRUCT a, scoped in PAINTSTRUCT b)
	{
		return
		!(a.hdc == b.hdc) ||

		!(a.fErase == b.fErase) ||

		!(a.rcPaint == b.rcPaint) ||

		!(a.fRestore == b.fRestore) ||

		!(a.fIncUpdate == b.fIncUpdate) ||

		!(MemoryMarshal.CreateReadOnlySpan< byte>(in a.rgbReserved[0], 32).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< byte>(in b.rgbReserved[0], 32)))
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	PAINTSTRUCT
	{
		hdc: {{hdc}},

		fErase: {{fErase}},

		rcPaint: {{rcPaint}},

		fRestore: {{fRestore}},

		fIncUpdate: {{fIncUpdate}},

		rgbReserved: {{"fixed byte[32]"}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) large struct with size 80. Abstraction over Win32 WNDCLASSEXW
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 80)]
public unsafe partial struct WNDCLASSEXW
{

	#region Fields

	[FieldOffset(0)] public uint cbSize;

	[FieldOffset(4)] public ClassStyles style;

	[FieldOffset(8)] public delegate* unmanaged[Stdcall]<WindowHandle, WndProcMsgType, LParam, WParam, LResult> lpfnWndProc;

	[FieldOffset(16)] public int cbClsExtra;

	[FieldOffset(20)] public int cbWndExtra;

	[FieldOffset(24)] public Kernel32.InstanceHandle hInstance;

	[FieldOffset(32)] public IconHandle hIcon;

	[FieldOffset(40)] public CursorHandle hCursor;

	[FieldOffset(48)] public GDI32.BrushHandle hbrBackground;

	[FieldOffset(56)] public char* lpszMenuName;

	[FieldOffset(64)] public char* lpszClassName;

	[FieldOffset(72)] public IconHandle hIconSm;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is WNDCLASSEXW other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in WNDCLASSEXW other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in WNDCLASSEXW a, scoped in WNDCLASSEXW b)
	{
		return
		a.cbSize == b.cbSize &&

		a.style == b.style &&

		a.lpfnWndProc == b.lpfnWndProc &&

		a.cbClsExtra == b.cbClsExtra &&

		a.cbWndExtra == b.cbWndExtra &&

		a.hInstance == b.hInstance &&

		a.hIcon == b.hIcon &&

		a.hCursor == b.hCursor &&

		a.hbrBackground == b.hbrBackground &&

		a.lpszMenuName == b.lpszMenuName &&

		a.lpszClassName == b.lpszClassName &&

		a.hIconSm == b.hIconSm
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in WNDCLASSEXW a, scoped in WNDCLASSEXW b)
	{
		return
		!(a.cbSize == b.cbSize) ||

		!(a.style == b.style) ||

		!(a.lpfnWndProc == b.lpfnWndProc) ||

		!(a.cbClsExtra == b.cbClsExtra) ||

		!(a.cbWndExtra == b.cbWndExtra) ||

		!(a.hInstance == b.hInstance) ||

		!(a.hIcon == b.hIcon) ||

		!(a.hCursor == b.hCursor) ||

		!(a.hbrBackground == b.hbrBackground) ||

		!(a.lpszMenuName == b.lpszMenuName) ||

		!(a.lpszClassName == b.lpszClassName) ||

		!(a.hIconSm == b.hIconSm)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	WNDCLASSEXW
	{
		cbSize: {{cbSize}},

		style: {{style}},

		lpfnWndProc: {{(ulong)lpfnWndProc:X16}},

		cbClsExtra: {{cbClsExtra}},

		cbWndExtra: {{cbWndExtra}},

		hInstance: {{hInstance}},

		hIcon: {{hIcon}},

		hCursor: {{hCursor}},

		hbrBackground: {{hbrBackground}},

		lpszMenuName: {{(ulong)lpszMenuName:X16}},

		lpszClassName: {{(ulong)lpszClassName:X16}},

		hIconSm: {{hIconSm}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) large struct with size 80. Abstraction over Win32 MSGBOXPARAMSW
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 80)]
public unsafe partial struct MSGBOXPARAMSW
{

	#region Fields

	[FieldOffset(0)] public uint cbSize;

	[FieldOffset(8)] public WindowHandle hwndOwner;

	[FieldOffset(16)] public Kernel32.InstanceHandle hInstance;

	[FieldOffset(24)] public char* lpszText;

	[FieldOffset(32)] public char* lpszCaption;

	[FieldOffset(40)] public MessageBoxStyle dwStyle;

	[FieldOffset(48)] public char* lpszIcon;

	[FieldOffset(56)] public ulong dwContextHelpId;

	[FieldOffset(64)] public delegate* unmanaged[Stdcall]<HELPINFO*, void> lpfnMsgBoxCallback;

	[FieldOffset(72)] public Kernel32.LanguageId dwLanguageId;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is MSGBOXPARAMSW other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in MSGBOXPARAMSW other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in MSGBOXPARAMSW a, scoped in MSGBOXPARAMSW b)
	{
		return
		a.cbSize == b.cbSize &&

		a.hwndOwner == b.hwndOwner &&

		a.hInstance == b.hInstance &&

		a.lpszText == b.lpszText &&

		a.lpszCaption == b.lpszCaption &&

		a.dwStyle == b.dwStyle &&

		a.lpszIcon == b.lpszIcon &&

		a.dwContextHelpId == b.dwContextHelpId &&

		a.lpfnMsgBoxCallback == b.lpfnMsgBoxCallback &&

		a.dwLanguageId == b.dwLanguageId
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in MSGBOXPARAMSW a, scoped in MSGBOXPARAMSW b)
	{
		return
		!(a.cbSize == b.cbSize) ||

		!(a.hwndOwner == b.hwndOwner) ||

		!(a.hInstance == b.hInstance) ||

		!(a.lpszText == b.lpszText) ||

		!(a.lpszCaption == b.lpszCaption) ||

		!(a.dwStyle == b.dwStyle) ||

		!(a.lpszIcon == b.lpszIcon) ||

		!(a.dwContextHelpId == b.dwContextHelpId) ||

		!(a.lpfnMsgBoxCallback == b.lpfnMsgBoxCallback) ||

		!(a.dwLanguageId == b.dwLanguageId)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	MSGBOXPARAMSW
	{
		cbSize: {{cbSize}},

		hwndOwner: {{hwndOwner}},

		hInstance: {{hInstance}},

		lpszText: {{(ulong)lpszText:X16}},

		lpszCaption: {{(ulong)lpszCaption:X16}},

		dwStyle: {{dwStyle}},

		lpszIcon: {{(ulong)lpszIcon:X16}},

		dwContextHelpId: {{dwContextHelpId}},

		lpfnMsgBoxCallback: {{(ulong)lpfnMsgBoxCallback:X16}},

		dwLanguageId: {{dwLanguageId}}
	}
	""";

	#endregion
#endif
}
#nullable disable


