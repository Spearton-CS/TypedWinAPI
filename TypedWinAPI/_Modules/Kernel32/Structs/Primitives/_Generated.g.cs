#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;

namespace TypedWinAPI.Kernel32;

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 FsReparseDataBufferHeader
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct FsReparseDataBufferHeader :
	IEqualityOperators<FsReparseDataBufferHeader, FsReparseDataBufferHeader, bool>, IEquatable<FsReparseDataBufferHeader>
{
	#region Construct

	public FsReparseDataBufferHeader(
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
	public readonly override bool Equals(object? obj) => obj is FsReparseDataBufferHeader other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(FsReparseDataBufferHeader other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(FsReparseDataBufferHeader a, FsReparseDataBufferHeader b)
	{
		return
		a.ReparseTag == b.ReparseTag &&

		a.ReparseDataLength == b.ReparseDataLength
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(FsReparseDataBufferHeader a, FsReparseDataBufferHeader b)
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
	FsReparseDataBufferHeader
	{
		ReparseTag: {{ReparseTag}},

		ReparseDataLength: {{ReparseDataLength}}
	}
	""";

	#endregion
#endif
}

/// <summary>
/// Blittable (unmanaged) primitive (read-only) struct with size 8. Abstraction over Win32 StorageHotplugInfo
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public unsafe readonly partial struct StorageHotplugInfo :
	IEqualityOperators<StorageHotplugInfo, StorageHotplugInfo, bool>, IEquatable<StorageHotplugInfo>
{

	#region Fields

	[FieldOffset(0)] public readonly uint Size;

	[FieldOffset(4)] public readonly Bool1 MediaRemovable;

	[FieldOffset(5)] public readonly Bool1 MediaHotplug;

	[FieldOffset(6)] public readonly Bool1 DeviceHotplug;

	[FieldOffset(7)] public readonly Bool1 WriteCacheEnableOverride;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is StorageHotplugInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(StorageHotplugInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(StorageHotplugInfo a, StorageHotplugInfo b)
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
	public static bool operator !=(StorageHotplugInfo a, StorageHotplugInfo b)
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
	StorageHotplugInfo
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

