using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI;

/// <summary>
/// Contains a 64-bit value representing the number of 100-nanosecond intervals since January 1, 1601 (UTC).
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 8)]
public readonly struct FileTime :
    IEqualityOperators<FileTime, FileTime, bool>, IEquatable<FileTime>,
    IEqualityOperators<FileTime, long, bool>, IEquatable<long>,
    IEqualityOperators<FileTime, ulong, bool>, IEquatable<ulong>
{
    #region Fields

    /// <summary> The raw signed 64-bit representation. </summary>
    [FieldOffset(0)] public readonly long SignedValue;

    /// <summary> The raw unsigned 64-bit representation. </summary>
    [FieldOffset(0)] public readonly ulong UnsignedValue;

    /// <summary> The low-order part of the file time. </summary>
    [FieldOffset(0)] public readonly uint LowDateTime;

    /// <summary> The high-order part of the file time. </summary>
    [FieldOffset(4)] public readonly uint HighDateTime;

    #endregion

    #region Construction

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FileTime(long signed)
    {
        this = default;
        SignedValue = signed;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FileTime(ulong unsigned)
    {
        this = default;
        UnsignedValue = unsigned;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public FileTime(uint lowDateTime, uint highDateTime)
    {
        this = default;
        LowDateTime = lowDateTime;
        HighDateTime = highDateTime;
    }

    #endregion

    #region Equality

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(FileTime other) => SignedValue == other.SignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(FileTime left, FileTime right) => left.SignedValue == right.SignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(FileTime left, FileTime right) => left.SignedValue != right.SignedValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(long other) => SignedValue == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(FileTime left, long right) => left.SignedValue == right;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(FileTime left, long right) => left.SignedValue != right;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(ulong other) => UnsignedValue == other;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(FileTime left, ulong right) => left.UnsignedValue == right;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(FileTime left, ulong right) => left.UnsignedValue != right;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => SignedValue.GetHashCode();

#if ManagedObjects
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) => obj is FileTime other && Equals(other);
#endif

    #endregion

    #region Cast & Conversions

    /// <summary> Implicitly converts a DateTime to a FILETIME (UTC based). </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator FileTime(DateTime dt) => new(dt.ToFileTimeUtc());

    /// <summary> Implicitly converts a FILETIME to a DateTime (UTC based). </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator DateTime(FileTime ft) => DateTime.FromFileTimeUtc(ft.SignedValue);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator long(FileTime ft) => ft.SignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator FileTime(long raw) => new(raw);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ulong(FileTime ft) => ft.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator FileTime(ulong raw) => new(raw);

    #endregion

    #region Overrides

#if ManagedStrings
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => ((DateTime)this).ToString("O");
#endif

    #endregion
}