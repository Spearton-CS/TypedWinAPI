using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace TypedWinAPI.Shell32;

public unsafe partial struct SHITEMID
{
    public readonly bool IsTerminator
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => cb <= 2;
    }

    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<byte> GetDataSpan() => cb <= 2 ? [] : new((byte*)Unsafe.AsPointer(in this) + 2, cb - 2);
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly byte* GetDataPtr() => cb <= 2 ? null : (byte*)Unsafe.AsPointer(in this) + 2;
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ref readonly SHITEMID GetNextRef() => ref *(SHITEMID*)((byte*)Unsafe.AsPointer(in this) + cb);
}