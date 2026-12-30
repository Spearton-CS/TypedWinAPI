using System.Runtime.CompilerServices;

namespace TypedWinAPI.GDIPlus;

partial struct GpGraphicsContainer
{
    public static GpGraphicsContainer Invalid
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(0);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(GpGraphicsContainer state) => state.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator GpGraphicsContainer(uint raw) => new(raw);
}