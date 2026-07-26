using System.Runtime.CompilerServices;

namespace TypedWinAPI.GDIPlus;

partial struct GraphicsContainerState
{
    public static GraphicsContainerState Invalid
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(0);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(GraphicsContainerState state) => state.Raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator GraphicsContainerState(uint raw) => new(raw);
}