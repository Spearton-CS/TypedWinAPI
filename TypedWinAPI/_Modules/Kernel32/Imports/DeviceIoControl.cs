using System.Runtime.CompilerServices;

namespace TypedWinAPI.Kernel32.Imports;

unsafe partial class Kernel32
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL DeviceIoControl(
        DeviceHandle hDevice, DiskControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped)
            => DeviceIoControl(hDevice, (DeviceIoControlCode)(uint)dwIoControlCode,
                lpInBuffer, nInBufferSize,
                lpOutBuffer, nOutBufferSize,
                out lpBytesReturned, lpOverlapped);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL DeviceIoControl(
        DeviceHandle hDevice, FsControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped)
            => DeviceIoControl(hDevice, (DeviceIoControlCode)(uint)dwIoControlCode,
                lpInBuffer, nInBufferSize,
                lpOutBuffer, nOutBufferSize,
                out lpBytesReturned, lpOverlapped);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL DeviceIoControl(
        DeviceHandle hDevice, MountMgrControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped)
            => DeviceIoControl(hDevice, (DeviceIoControlCode)(uint)dwIoControlCode,
                lpInBuffer, nInBufferSize,
                lpOutBuffer, nOutBufferSize,
                out lpBytesReturned, lpOverlapped);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL DeviceIoControl(
        DeviceHandle hDevice, StorageControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped)
            => DeviceIoControl(hDevice, (DeviceIoControlCode)(uint)dwIoControlCode,
                lpInBuffer, nInBufferSize,
                lpOutBuffer, nOutBufferSize,
                out lpBytesReturned, lpOverlapped);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static BOOL DeviceIoControl(
        DeviceHandle hDevice, VideoControlCode dwIoControlCode,
        void* lpInBuffer, uint nInBufferSize,
        void* lpOutBuffer, uint nOutBufferSize,
        out uint lpBytesReturned, OVERLAPPED* lpOverlapped)
            => DeviceIoControl(hDevice, (DeviceIoControlCode)(uint)dwIoControlCode,
                lpInBuffer, nInBufferSize,
                lpOutBuffer, nOutBufferSize,
                out lpBytesReturned, lpOverlapped);
}