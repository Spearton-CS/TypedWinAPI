using System.Runtime.CompilerServices;

namespace TypedWinAPI.GDIPlus;

partial struct GraphicsContainer
{
    public static GraphicsContainer Invalid
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(0);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(GraphicsContainer state) => state.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator GraphicsContainer(uint raw) => new(raw);
}