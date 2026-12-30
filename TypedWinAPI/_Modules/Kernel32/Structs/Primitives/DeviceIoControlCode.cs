using System.Runtime.CompilerServices;

namespace TypedWinAPI.Kernel32;

partial struct DeviceIoControlCode
{
    public DeviceIoControlCode() => Raw = 0;
    public DeviceIoControlCode(uint raw) => Raw = raw;
    public DeviceIoControlCode(DeviceType deviceType, uint function, DeviceAccess access, IoControlMethod method)
        : this(
              ((uint)deviceType << 16) |
              (((uint)access & 0x03) << 14) |
              ((function & 0x0FFF) << 2) |
              ((uint)method & 0x03)
              ) { }

    public DeviceType DeviceType => (DeviceType)(Raw >> 16);
    public uint Function => (Raw >> 2) & 0x0FFF;
    public DeviceAccess Access => (DeviceAccess)((Raw >> 14) & 0x03);
    public IoControlMethod IoControlMethod => (IoControlMethod)(Raw & 0x03);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(DeviceIoControlCode code) => code.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator DeviceIoControlCode(uint raw) => new(raw);
}