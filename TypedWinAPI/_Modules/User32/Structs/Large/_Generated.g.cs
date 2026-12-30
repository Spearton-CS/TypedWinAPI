#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.User32;

/// <summary>
/// Blittable (unmanaged) struct with size 80. Defines initialization parameters passed to WM_CREATE / WM_NCCREATE. WinAPI: CREATESTRUCTW
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 80)]
public unsafe partial struct CreateStruct
{
	#region Construct

	public CreateStruct(
void* CreateParams,
Kernel32.InstanceHandle Instance,
MenuHandle Menu,
WindowHandle Parent,
int Height,
int Width,
int Y,
int X,
WindowStyles Style,
char* Name,
char* ClassName,
WindowExStyles ExStyle
	)
	{
		this.CreateParams = CreateParams;

		this.Instance = Instance;

		this.Menu = Menu;

		this.Parent = Parent;

		this.Height = Height;

		this.Width = Width;

		this.Y = Y;

		this.X = X;

		this.Style = Style;

		this.Name = Name;

		this.ClassName = ClassName;

		this.ExStyle = ExStyle;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public void* CreateParams;

	[FieldOffset(8)] public Kernel32.InstanceHandle Instance;

	[FieldOffset(16)] public MenuHandle Menu;

	[FieldOffset(24)] public WindowHandle Parent;

	[FieldOffset(32)] public int Height;

	[FieldOffset(36)] public int Width;

	[FieldOffset(40)] public int Y;

	[FieldOffset(44)] public int X;

	[FieldOffset(48)] public WindowStyles Style;

	[FieldOffset(56)] public char* Name;

	[FieldOffset(64)] public char* ClassName;

	[FieldOffset(72)] public WindowExStyles ExStyle;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is CreateStruct other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in CreateStruct other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in CreateStruct a, scoped in CreateStruct b)
	{
		return
		a.CreateParams == b.CreateParams &&

		a.Instance == b.Instance &&

		a.Menu == b.Menu &&

		a.Parent == b.Parent &&

		a.Height == b.Height &&

		a.Width == b.Width &&

		a.Y == b.Y &&

		a.X == b.X &&

		a.Style == b.Style &&

		a.Name == b.Name &&

		a.ClassName == b.ClassName &&

		a.ExStyle == b.ExStyle
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in CreateStruct a, scoped in CreateStruct b)
	{
		return
		!(a.CreateParams == b.CreateParams) ||

		!(a.Instance == b.Instance) ||

		!(a.Menu == b.Menu) ||

		!(a.Parent == b.Parent) ||

		!(a.Height == b.Height) ||

		!(a.Width == b.Width) ||

		!(a.Y == b.Y) ||

		!(a.X == b.X) ||

		!(a.Style == b.Style) ||

		!(a.Name == b.Name) ||

		!(a.ClassName == b.ClassName) ||

		!(a.ExStyle == b.ExStyle)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	CreateStruct
	{
		CreateParams: {{(ulong)CreateParams:X16}},

		Instance: {{Instance}},

		Menu: {{Menu}},

		Parent: {{Parent}},

		Height: {{Height}},

		Width: {{Width}},

		Y: {{Y}},

		X: {{X}},

		Style: {{Style}},

		Name: {{(ulong)Name:X16}},

		ClassName: {{(ulong)ClassName:X16}},

		ExStyle: {{ExStyle}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 72. Contains painting information used by BeginPaint / EndPaint. WinAPI: PAINTSTRUCT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 72)]
public unsafe partial struct PaintStruct
{

	#region Fields

	[FieldOffset(0)] public GDI32.DeviceContextHandle DeviceContext;

	[FieldOffset(8)] public Bool32 Erase;

	[FieldOffset(12)] public Rectangle32 PaintRectangle;

	[FieldOffset(28)] public Bool32 Restore;

	[FieldOffset(32)] public Bool32 IncrementalUpdate;

	[FieldOffset(36)] public fixed byte Reserved[32];

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is PaintStruct other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in PaintStruct other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in PaintStruct a, scoped in PaintStruct b)
	{
		return
		a.DeviceContext == b.DeviceContext &&

		a.Erase == b.Erase &&

		a.PaintRectangle == b.PaintRectangle &&

		a.Restore == b.Restore &&

		a.IncrementalUpdate == b.IncrementalUpdate &&

		MemoryMarshal.CreateReadOnlySpan< byte>(in a.Reserved[0], 32).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< byte>(in b.Reserved[0], 32))
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in PaintStruct a, scoped in PaintStruct b)
	{
		return
		!(a.DeviceContext == b.DeviceContext) ||

		!(a.Erase == b.Erase) ||

		!(a.PaintRectangle == b.PaintRectangle) ||

		!(a.Restore == b.Restore) ||

		!(a.IncrementalUpdate == b.IncrementalUpdate) ||

		!(MemoryMarshal.CreateReadOnlySpan< byte>(in a.Reserved[0], 32).SequenceEqual(MemoryMarshal.CreateReadOnlySpan< byte>(in b.Reserved[0], 32)))
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	PaintStruct
	{
		DeviceContext: {{DeviceContext}},

		Erase: {{Erase}},

		PaintRectangle: {{PaintRectangle}},

		Restore: {{Restore}},

		IncrementalUpdate: {{IncrementalUpdate}},

		Reserved: {{"fixed byte[32]"}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 80. Contains window class information for RegisterClassExW. WinAPI: WNDCLASSEXW
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 80)]
public unsafe partial struct WindowClassEx
{

	#region Fields

	[FieldOffset(0)] public uint Size;

	[FieldOffset(4)] public ClassStyles Style;

	[FieldOffset(8)] public delegate* unmanaged[Stdcall]<WindowHandle, WindowMessage, WParam, LParam, LResult> WindowProc;

	[FieldOffset(16)] public int ClassExtraBytes;

	[FieldOffset(20)] public int WindowExtraBytes;

	[FieldOffset(24)] public Kernel32.InstanceHandle Instance;

	[FieldOffset(32)] public IconHandle Icon;

	[FieldOffset(40)] public CursorHandle Cursor;

	[FieldOffset(48)] public GDI32.BrushHandle BackgroundBrush;

	[FieldOffset(56)] public char* MenuName;

	[FieldOffset(64)] public char* ClassName;

	[FieldOffset(72)] public IconHandle SmallIcon;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is WindowClassEx other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in WindowClassEx other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in WindowClassEx a, scoped in WindowClassEx b)
	{
		return
		a.Size == b.Size &&

		a.Style == b.Style &&

		a.WindowProc == b.WindowProc &&

		a.ClassExtraBytes == b.ClassExtraBytes &&

		a.WindowExtraBytes == b.WindowExtraBytes &&

		a.Instance == b.Instance &&

		a.Icon == b.Icon &&

		a.Cursor == b.Cursor &&

		a.BackgroundBrush == b.BackgroundBrush &&

		a.MenuName == b.MenuName &&

		a.ClassName == b.ClassName &&

		a.SmallIcon == b.SmallIcon
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in WindowClassEx a, scoped in WindowClassEx b)
	{
		return
		!(a.Size == b.Size) ||

		!(a.Style == b.Style) ||

		!(a.WindowProc == b.WindowProc) ||

		!(a.ClassExtraBytes == b.ClassExtraBytes) ||

		!(a.WindowExtraBytes == b.WindowExtraBytes) ||

		!(a.Instance == b.Instance) ||

		!(a.Icon == b.Icon) ||

		!(a.Cursor == b.Cursor) ||

		!(a.BackgroundBrush == b.BackgroundBrush) ||

		!(a.MenuName == b.MenuName) ||

		!(a.ClassName == b.ClassName) ||

		!(a.SmallIcon == b.SmallIcon)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	WindowClassEx
	{
		Size: {{Size}},

		Style: {{Style}},

		WindowProc: {{(ulong)WindowProc:X16}},

		ClassExtraBytes: {{ClassExtraBytes}},

		WindowExtraBytes: {{WindowExtraBytes}},

		Instance: {{Instance}},

		Icon: {{Icon}},

		Cursor: {{Cursor}},

		BackgroundBrush: {{BackgroundBrush}},

		MenuName: {{(ulong)MenuName:X16}},

		ClassName: {{(ulong)ClassName:X16}},

		SmallIcon: {{SmallIcon}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 80. Contains information used by MessageBoxIndirectW. WinAPI: MSGBOXPARAMSW
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 80)]
public unsafe partial struct MessageBoxParams
{

	#region Fields

	[FieldOffset(0)] public uint Size;

	[FieldOffset(8)] public WindowHandle Owner;

	[FieldOffset(16)] public Kernel32.InstanceHandle Instance;

	[FieldOffset(24)] public char* Text;

	[FieldOffset(32)] public char* Caption;

	[FieldOffset(40)] public MessageBoxStyles Style;

	[FieldOffset(48)] public char* Icon;

	[FieldOffset(56)] public ulong ContextHelpId;

	[FieldOffset(64)] public delegate* unmanaged[Stdcall]<HelpInfo*, void> Callback;

	[FieldOffset(72)] public Kernel32.LanguageId LanguageId;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is MessageBoxParams other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in MessageBoxParams other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in MessageBoxParams a, scoped in MessageBoxParams b)
	{
		return
		a.Size == b.Size &&

		a.Owner == b.Owner &&

		a.Instance == b.Instance &&

		a.Text == b.Text &&

		a.Caption == b.Caption &&

		a.Style == b.Style &&

		a.Icon == b.Icon &&

		a.ContextHelpId == b.ContextHelpId &&

		a.Callback == b.Callback &&

		a.LanguageId == b.LanguageId
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in MessageBoxParams a, scoped in MessageBoxParams b)
	{
		return
		!(a.Size == b.Size) ||

		!(a.Owner == b.Owner) ||

		!(a.Instance == b.Instance) ||

		!(a.Text == b.Text) ||

		!(a.Caption == b.Caption) ||

		!(a.Style == b.Style) ||

		!(a.Icon == b.Icon) ||

		!(a.ContextHelpId == b.ContextHelpId) ||

		!(a.Callback == b.Callback) ||

		!(a.LanguageId == b.LanguageId)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	MessageBoxParams
	{
		Size: {{Size}},

		Owner: {{Owner}},

		Instance: {{Instance}},

		Text: {{(ulong)Text:X16}},

		Caption: {{(ulong)Caption:X16}},

		Style: {{Style}},

		Icon: {{(ulong)Icon:X16}},

		ContextHelpId: {{ContextHelpId}},

		Callback: {{(ulong)Callback:X16}},

		LanguageId: {{LanguageId}}
	}
	""";

	#endregion
#endif
}
#nullable disable


