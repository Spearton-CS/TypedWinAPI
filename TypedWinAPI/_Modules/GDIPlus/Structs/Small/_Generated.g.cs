#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.GDIPlus;

/// <summary>
/// Blittable (unmanaged) small struct with size 16. Abstraction over Win32 GpRectangle32
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public unsafe readonly partial struct GpRectangle32 :
	IEqualityOperators<GpRectangle32, GpRectangle32, bool>, IEquatable<GpRectangle32>
{

	#region Fields

	[FieldOffset(0)] public readonly Point32 Location;

	[FieldOffset(0)] public readonly int X;

	[FieldOffset(4)] public readonly int Y;

	[FieldOffset(8)] public readonly Size32 Size;

	[FieldOffset(8)] public readonly int Width;

	[FieldOffset(12)] public readonly int Height;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is GpRectangle32 other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GpRectangle32 other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GpRectangle32 a, GpRectangle32 b)
	{
		return
		a.Location == b.Location &&

		a.Size == b.Size
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GpRectangle32 a, GpRectangle32 b)
	{
		return
		!(a.Location == b.Location) ||

		!(a.Size == b.Size)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	GpRectangle32
	{
		Location: {{Location}},

		X: {{X}},

		Y: {{Y}},

		Size: {{Size}},

		Width: {{Width}},

		Height: {{Height}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 16. Abstraction over Win32 GpRectangle32F
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public unsafe readonly partial struct GpRectangle32F :
	IEqualityOperators<GpRectangle32F, GpRectangle32F, bool>, IEquatable<GpRectangle32F>
{

	#region Fields

	[FieldOffset(0)] public readonly Point32F Location;

	[FieldOffset(0)] public readonly float X;

	[FieldOffset(4)] public readonly float Y;

	[FieldOffset(8)] public readonly Size32F Size;

	[FieldOffset(8)] public readonly float Width;

	[FieldOffset(12)] public readonly float Height;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is GpRectangle32F other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GpRectangle32F other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GpRectangle32F a, GpRectangle32F b)
	{
		return
		a.Location == b.Location &&

		a.Size == b.Size
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GpRectangle32F a, GpRectangle32F b)
	{
		return
		!(a.Location == b.Location) ||

		!(a.Size == b.Size)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	GpRectangle32F
	{
		Location: {{Location}},

		X: {{X}},

		Y: {{Y}},

		Size: {{Size}},

		Width: {{Width}},

		Height: {{Height}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 24. Abstraction over Win32 GpStartupInput
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct GpStartupInput :
	IEqualityOperators<GpStartupInput, GpStartupInput, bool>, IEquatable<GpStartupInput>
{
	#region Construct

	public GpStartupInput(
uint GpVersion,
delegate* unmanaged<GpDebugEventLevel, sbyte*, void> DebugEventCallback,
Bool32 SuppressBackgroundThread,
Bool32 SuppressExternalCodecs
	)
	{
		this.GpVersion = GpVersion;

		this.DebugEventCallback = DebugEventCallback;

		this.SuppressBackgroundThread = SuppressBackgroundThread;

		this.SuppressExternalCodecs = SuppressExternalCodecs;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public uint GpVersion;

	[FieldOffset(8)] public delegate* unmanaged<GpDebugEventLevel, sbyte*, void> DebugEventCallback;

	[FieldOffset(16)] public Bool32 SuppressBackgroundThread;

	[FieldOffset(20)] public Bool32 SuppressExternalCodecs;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is GpStartupInput other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GpStartupInput other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GpStartupInput a, GpStartupInput b)
	{
		return
		a.GpVersion == b.GpVersion &&

		a.DebugEventCallback == b.DebugEventCallback &&

		a.SuppressBackgroundThread == b.SuppressBackgroundThread &&

		a.SuppressExternalCodecs == b.SuppressExternalCodecs
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GpStartupInput a, GpStartupInput b)
	{
		return
		!(a.GpVersion == b.GpVersion) ||

		!(a.DebugEventCallback == b.DebugEventCallback) ||

		!(a.SuppressBackgroundThread == b.SuppressBackgroundThread) ||

		!(a.SuppressExternalCodecs == b.SuppressExternalCodecs)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	GpStartupInput
	{
		GpVersion: {{GpVersion}},

		DebugEventCallback: {{(ulong)DebugEventCallback:X16}},

		SuppressBackgroundThread: {{SuppressBackgroundThread}},

		SuppressExternalCodecs: {{SuppressExternalCodecs}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 16. Abstraction over Win32 GpStartupOutput
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public unsafe readonly partial struct GpStartupOutput :
	IEqualityOperators<GpStartupOutput, GpStartupOutput, bool>, IEquatable<GpStartupOutput>
{
	#region Construct

	public GpStartupOutput(
delegate* unmanaged<out ulong, GpStatus> NotificationHook,
delegate* unmanaged<ulong, void> NotificationUnhook
	)
	{
		this.NotificationHook = NotificationHook;

		this.NotificationUnhook = NotificationUnhook;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly delegate* unmanaged<out ulong, GpStatus> NotificationHook;

	[FieldOffset(8)] public readonly delegate* unmanaged<ulong, void> NotificationUnhook;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is GpStartupOutput other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(GpStartupOutput other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(GpStartupOutput a, GpStartupOutput b)
	{
		return
		a.NotificationHook == b.NotificationHook &&

		a.NotificationUnhook == b.NotificationUnhook
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(GpStartupOutput a, GpStartupOutput b)
	{
		return
		!(a.NotificationHook == b.NotificationHook) ||

		!(a.NotificationUnhook == b.NotificationUnhook)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	GpStartupOutput
	{
		NotificationHook: {{(ulong)NotificationHook:X16}},

		NotificationUnhook: {{(ulong)NotificationUnhook:X16}}
	}
	""";

	#endregion
#endif
}
#nullable disable


