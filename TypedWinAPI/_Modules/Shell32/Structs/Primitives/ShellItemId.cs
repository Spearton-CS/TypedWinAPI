using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace TypedWinAPI.Shell32;

public unsafe partial struct ShellItemId
{
    public readonly bool IsTerminator
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Size <= 2;
    }

    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<byte> GetDataSpan() => Size <= 2 ? [] : new((byte*)Unsafe.AsPointer(in this) + 2, Size - 2);
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly byte* GetDataPtr() => Size <= 2 ? null : (byte*)Unsafe.AsPointer(in this) + 2;
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ref readonly ShellItemId GetNextRef() => ref *(ShellItemId*)((byte*)Unsafe.AsPointer(in this) + Size);
}