#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

namespace TypedWinAPI.GDIPlus;

/// <summary>
/// Blittable (unmanaged) small struct with size 16. Abstraction over Win32 RectF
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public unsafe readonly partial struct RectF :
	IEqualityOperators<RectF, RectF, bool>, IEquatable<RectF>
{

	#region Fields

	[FieldOffset(0)] public readonly PointF Location;

	[FieldOffset(0)] public readonly float X;

	[FieldOffset(4)] public readonly float Y;

	[FieldOffset(8)] public readonly float Width;

	[FieldOffset(12)] public readonly float Height;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is RectF other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(RectF other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(RectF a, RectF b)
	{
		return
		a.Location == b.Location &&

		a.Width == b.Width &&

		a.Height == b.Height
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(RectF a, RectF b)
	{
		return
		!(a.Location == b.Location) ||

		!(a.Width == b.Width) ||

		!(a.Height == b.Height)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	RectF
	{
		Location: {{Location}},

		X: {{X}},

		Y: {{Y}},

		Width: {{Width}},

		Height: {{Height}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 24. Abstraction over Win32 StartupInput
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 24)]
public unsafe partial struct StartupInput :
	IEqualityOperators<StartupInput, StartupInput, bool>, IEquatable<StartupInput>
{
	#region Construct

	public StartupInput(
uint GdiplusVersion,
delegate* unmanaged<DebugEventLevel, nint, void> DebugEventCallback,
Bool4 SuppressBackgroundThread,
Bool4 SuppressExternalCodecs
	)
	{
		this.GdiplusVersion = GdiplusVersion;

		this.DebugEventCallback = DebugEventCallback;

		this.SuppressBackgroundThread = SuppressBackgroundThread;

		this.SuppressExternalCodecs = SuppressExternalCodecs;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public uint GdiplusVersion;

	[FieldOffset(8)] public delegate* unmanaged<DebugEventLevel, nint, void> DebugEventCallback;

	[FieldOffset(16)] public Bool4 SuppressBackgroundThread;

	[FieldOffset(20)] public Bool4 SuppressExternalCodecs;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is StartupInput other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(StartupInput other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(StartupInput a, StartupInput b)
	{
		return
		a.GdiplusVersion == b.GdiplusVersion &&

		a.DebugEventCallback == b.DebugEventCallback &&

		a.SuppressBackgroundThread == b.SuppressBackgroundThread &&

		a.SuppressExternalCodecs == b.SuppressExternalCodecs
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(StartupInput a, StartupInput b)
	{
		return
		!(a.GdiplusVersion == b.GdiplusVersion) ||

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
	StartupInput
	{
		GdiplusVersion: {{GdiplusVersion}},

		DebugEventCallback: {{(nuint)DebugEventCallback:X16}},

		SuppressBackgroundThread: {{SuppressBackgroundThread}},

		SuppressExternalCodecs: {{SuppressExternalCodecs}}
	}
	""";

	#endregion
#endif
}
/// <summary>
/// Blittable (unmanaged) small struct with size 16. Abstraction over Win32 StartupOutput
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public unsafe readonly partial struct StartupOutput :
	IEqualityOperators<StartupOutput, StartupOutput, bool>, IEquatable<StartupOutput>
{
	#region Construct

	public StartupOutput(
delegate* unmanaged<out nint, delegate* unmanaged<void>, Status> NotificationHook,
delegate* unmanaged<nint, void> NotificationUnhook
	)
	{
		this.NotificationHook = NotificationHook;

		this.NotificationUnhook = NotificationUnhook;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly delegate* unmanaged<out nint, delegate* unmanaged<void>, Status> NotificationHook;

	[FieldOffset(8)] public readonly delegate* unmanaged<nint, void> NotificationUnhook;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is StartupOutput other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(StartupOutput other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(StartupOutput a, StartupOutput b)
	{
		return
		a.NotificationHook == b.NotificationHook &&

		a.NotificationUnhook == b.NotificationUnhook
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(StartupOutput a, StartupOutput b)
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
	StartupOutput
	{
		NotificationHook: {{(nuint)NotificationHook:X16}},

		NotificationUnhook: {{(nuint)NotificationUnhook:X16}}
	}
	""";

	#endregion
#endif
}
#nullable disable

