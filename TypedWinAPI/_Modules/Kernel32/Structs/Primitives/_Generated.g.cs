#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Kernel32;

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 REPARSE_DATA_BUFFER_HEADER
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct REPARSE_DATA_BUFFER_HEADER :
	IEqualityOperators<REPARSE_DATA_BUFFER_HEADER, REPARSE_DATA_BUFFER_HEADER, bool>, IEquatable<REPARSE_DATA_BUFFER_HEADER>
{
	#region Construct

	public REPARSE_DATA_BUFFER_HEADER(
	FsReparseTag ReparseTag,
	ushort ReparseDataLength
	)
	{
		this.ReparseTag = ReparseTag;

		this.ReparseDataLength = ReparseDataLength;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public readonly FsReparseTag ReparseTag;

	[FieldOffset(4)] public readonly ushort ReparseDataLength;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is REPARSE_DATA_BUFFER_HEADER other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(REPARSE_DATA_BUFFER_HEADER other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(REPARSE_DATA_BUFFER_HEADER a, REPARSE_DATA_BUFFER_HEADER b)
	{
		return
		a.ReparseTag == b.ReparseTag &&

		a.ReparseDataLength == b.ReparseDataLength
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(REPARSE_DATA_BUFFER_HEADER a, REPARSE_DATA_BUFFER_HEADER b)
	{
		return
		!(a.ReparseTag == b.ReparseTag) &&

		!(a.ReparseDataLength == b.ReparseDataLength)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	REPARSE_DATA_BUFFER_HEADER
	{
		ReparseTag: {{ReparseTag}},

		ReparseDataLength: {{ReparseDataLength}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 STORAGE_HOTPLUG_INFO
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct STORAGE_HOTPLUG_INFO :
	IEqualityOperators<STORAGE_HOTPLUG_INFO, STORAGE_HOTPLUG_INFO, bool>, IEquatable<STORAGE_HOTPLUG_INFO>
{

	#region Fields

	[FieldOffset(0)] public readonly uint Size;

	[FieldOffset(4)] public readonly BOOLEAN MediaRemovable;

	[FieldOffset(5)] public readonly BOOLEAN MediaHotplug;

	[FieldOffset(6)] public readonly BOOLEAN DeviceHotplug;

	[FieldOffset(7)] public readonly BOOLEAN WriteCacheEnableOverride;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is STORAGE_HOTPLUG_INFO other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(STORAGE_HOTPLUG_INFO other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(STORAGE_HOTPLUG_INFO a, STORAGE_HOTPLUG_INFO b)
	{
		return
		a.Size == b.Size &&

		a.MediaRemovable == b.MediaRemovable &&

		a.MediaHotplug == b.MediaHotplug &&

		a.DeviceHotplug == b.DeviceHotplug &&

		a.WriteCacheEnableOverride == b.WriteCacheEnableOverride
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(STORAGE_HOTPLUG_INFO a, STORAGE_HOTPLUG_INFO b)
	{
		return
		!(a.Size == b.Size) &&

		!(a.MediaRemovable == b.MediaRemovable) &&

		!(a.MediaHotplug == b.MediaHotplug) &&

		!(a.DeviceHotplug == b.DeviceHotplug) &&

		!(a.WriteCacheEnableOverride == b.WriteCacheEnableOverride)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	STORAGE_HOTPLUG_INFO
	{
		Size: {{Size}},

		MediaRemovable: {{MediaRemovable}},

		MediaHotplug: {{MediaHotplug}},

		DeviceHotplug: {{DeviceHotplug}},

		WriteCacheEnableOverride: {{WriteCacheEnableOverride}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 4. Abstraction over Win32 DeviceIoControlCode
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 4)]
public unsafe readonly partial struct DeviceIoControlCode :
	IEqualityOperators<DeviceIoControlCode, DeviceIoControlCode, bool>, IEquatable<DeviceIoControlCode>
{

	#region Fields

	[FieldOffset(0)] public readonly uint Raw;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is DeviceIoControlCode other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(DeviceIoControlCode other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(DeviceIoControlCode a, DeviceIoControlCode b)
	{
		return
		a.Raw == b.Raw
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(DeviceIoControlCode a, DeviceIoControlCode b)
	{
		return
		!(a.Raw == b.Raw)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	DeviceIoControlCode
	{
		Raw: {{Raw}}
	}
	""";

	#endregion
#endif
}

#nullable disable


