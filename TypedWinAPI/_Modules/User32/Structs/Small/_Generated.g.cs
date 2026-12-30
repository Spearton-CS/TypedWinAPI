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
LParam LParam
	)
	{
		this.LParam = LParam;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly LParam LParam;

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
		a.LParam == b.LParam
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(KeyEventArgsFlags a, KeyEventArgsFlags b)
	{
		return
		!(a.LParam == b.LParam)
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
		LParam: {{LParam}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 24. Used by TrackMouseEvent to track mouse hover/leave. WinAPI: TRACKMOUSEEVENT
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe readonly partial struct TrackMouseEvent :
	IEqualityOperators<TrackMouseEvent, TrackMouseEvent, bool>, IEquatable<TrackMouseEvent>
{

	#region Fields

	[FieldOffset(0)] public readonly uint Size;

	[FieldOffset(4)] public readonly TrackMouseEventFlags Flags;

	[FieldOffset(8)] public readonly WindowHandle Window;

	[FieldOffset(16)] public readonly uint HoverTime;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is TrackMouseEvent other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(TrackMouseEvent other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(TrackMouseEvent a, TrackMouseEvent b)
	{
		return
		a.Size == b.Size &&

		a.Flags == b.Flags &&

		a.Window == b.Window &&

		a.HoverTime == b.HoverTime
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(TrackMouseEvent a, TrackMouseEvent b)
	{
		return
		!(a.Size == b.Size) ||

		!(a.Flags == b.Flags) ||

		!(a.Window == b.Window) ||

		!(a.HoverTime == b.HoverTime)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	TrackMouseEvent
	{
		Size: {{Size}},

		Flags: {{Flags}},

		Window: {{Window}},

		HoverTime: {{HoverTime}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 40. Contains maximized size/position and tracking bounds. WinAPI: MINMAXINFO
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct MinMaxInfo :
	IEqualityOperators<MinMaxInfo, MinMaxInfo, bool>, IEquatable<MinMaxInfo>
{
	#region Construct

	public MinMaxInfo(
Point32 Reserved,
Point32 MaxSize,
Point32 MaxPosition,
Point32 MinTrackSize,
Point32 MaxTrackSize
	)
	{
		this.Reserved = Reserved;

		this.MaxSize = MaxSize;

		this.MaxPosition = MaxPosition;

		this.MinTrackSize = MinTrackSize;

		this.MaxTrackSize = MaxTrackSize;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public Point32 Reserved;

	[FieldOffset(8)] public Point32 MaxSize;

	[FieldOffset(16)] public Point32 MaxPosition;

	[FieldOffset(24)] public Point32 MinTrackSize;

	[FieldOffset(32)] public Point32 MaxTrackSize;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is MinMaxInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(MinMaxInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(MinMaxInfo a, MinMaxInfo b)
	{
		return
		a.Reserved == b.Reserved &&

		a.MaxSize == b.MaxSize &&

		a.MaxPosition == b.MaxPosition &&

		a.MinTrackSize == b.MinTrackSize &&

		a.MaxTrackSize == b.MaxTrackSize
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(MinMaxInfo a, MinMaxInfo b)
	{
		return
		!(a.Reserved == b.Reserved) ||

		!(a.MaxSize == b.MaxSize) ||

		!(a.MaxPosition == b.MaxPosition) ||

		!(a.MinTrackSize == b.MinTrackSize) ||

		!(a.MaxTrackSize == b.MaxTrackSize)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	MinMaxInfo
	{
		Reserved: {{Reserved}},

		MaxSize: {{MaxSize}},

		MaxPosition: {{MaxPosition}},

		MinTrackSize: {{MinTrackSize}},

		MaxTrackSize: {{MaxTrackSize}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 48. Contains message information from a thread's message queue. WinAPI: MSG
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 48)]
public unsafe partial struct Message :
	IEqualityOperators<Message, Message, bool>, IEquatable<Message>
{
	#region Construct

	public Message(
WindowHandle Window,
WindowMessage Type,
WParam WParam,
LParam LParam,
uint Time,
Point32 Point
	)
	{
		this.Window = Window;

		this.Type = Type;

		this.WParam = WParam;

		this.LParam = LParam;

		this.Time = Time;

		this.Point = Point;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public WindowHandle Window;

	[FieldOffset(8)] public WindowMessage Type;

	[FieldOffset(16)] public WParam WParam;

	[FieldOffset(24)] public LParam LParam;

	[FieldOffset(32)] public uint Time;

	[FieldOffset(36)] public Point32 Point;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is Message other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(Message other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(Message a, Message b)
	{
		return
		a.Window == b.Window &&

		a.Type == b.Type &&

		a.WParam == b.WParam &&

		a.LParam == b.LParam &&

		a.Time == b.Time &&

		a.Point == b.Point
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(Message a, Message b)
	{
		return
		!(a.Window == b.Window) ||

		!(a.Type == b.Type) ||

		!(a.WParam == b.WParam) ||

		!(a.LParam == b.LParam) ||

		!(a.Time == b.Time) ||

		!(a.Point == b.Point)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	Message
	{
		Window: {{Window}},

		Type: {{Type}},

		WParam: {{WParam}},

		LParam: {{LParam}},

		Time: {{Time}},

		Point: {{Point}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) struct with size 40. Contains information about an item for which context-sensitive help was requested. WinAPI: HELPINFO
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 40)]
public unsafe partial struct HelpInfo :
	IEqualityOperators<HelpInfo, HelpInfo, bool>, IEquatable<HelpInfo>
{

	#region Fields

	[FieldOffset(0)] public uint Size;

	[FieldOffset(4)] public HelpInfoContextType ContextType;

	[FieldOffset(8)] public int ControlId;

	[FieldOffset(16)] public Handle ItemHandle;

	[FieldOffset(16)] public WindowHandle ItemWindow;

	[FieldOffset(16)] public MenuHandle ItemMenu;

	[FieldOffset(24)] public ulong ContextId;

	[FieldOffset(32)] public Point32 MousePosition;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is HelpInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(HelpInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(HelpInfo a, HelpInfo b)
	{
		return
		a.Size == b.Size &&

		a.ContextType == b.ContextType &&

		a.ControlId == b.ControlId &&

		a.ItemHandle == b.ItemHandle &&

		a.ContextId == b.ContextId &&

		a.MousePosition == b.MousePosition
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(HelpInfo a, HelpInfo b)
	{
		return
		!(a.Size == b.Size) ||

		!(a.ContextType == b.ContextType) ||

		!(a.ControlId == b.ControlId) ||

		!(a.ItemHandle == b.ItemHandle) ||

		!(a.ContextId == b.ContextId) ||

		!(a.MousePosition == b.MousePosition)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	HelpInfo
	{
		Size: {{Size}},

		ContextType: {{ContextType}},

		ControlId: {{ControlId}},

		ItemHandle: {{ItemHandle}},

		ItemWindow: {{ItemWindow}},

		ItemMenu: {{ItemMenu}},

		ContextId: {{ContextId}},

		MousePosition: {{MousePosition}}
	}
	""";

	#endregion
#endif
}
#nullable disable


