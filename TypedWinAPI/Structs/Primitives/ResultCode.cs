using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace TypedWinAPI;

[
#if ManagedStrings
    DebuggerDisplay("{ToString(),nq}"),
#endif
    SkipLocalsInit
]
public partial struct ResultCode :
    IEqualityOperators<ResultCode, int, bool>, IEquatable<int>,
    IEqualityOperators<ResultCode, uint, bool>, IEquatable<uint>
{
    #region Constructor

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ResultCode() => SignedValue = 0;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ResultCode(int sig) => SignedValue = sig;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ResultCode(uint unsig) => UnsignedValue = unsig;

    #endregion

    #region Consts

    public static ResultCode S_OK
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => default;
    }
    public static ResultCode E_InvalidArg
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(unchecked((int)0x80070057));
    }
    public static ResultCode E_AccessDenied
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(unchecked((int)0x80070005));
    }

    #endregion

    #region Bits

    public readonly bool IsSuccess
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => SignedValue >= 0;
    }
    public readonly bool IsError
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => SignedValue < 0;
    }

    public readonly bool IsCustomerFacility
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (SignedValue & 0x20000000) != 0;
    }
    public readonly bool IsReservedSet
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (SignedValue & 0x10000000) != 0;
    }

    public readonly ushort Facility
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (ushort)((SignedValue >> 16) & 0x1FFF);
    }
    public readonly ushort Code
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (ushort)(SignedValue & 0xFFFF);
    }

    #endregion

#if ManagedObjects
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void ThrowIfFailed()
    {
        if (IsError)
            Marshal.ThrowExceptionForHR(SignedValue);
    }
#endif

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(ResultCode hresult) => hresult.IsSuccess;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(ResultCode hresult) => hresult.IsError;

    #region Equality

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(ResultCode raw) => this == raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ResultCode left, ResultCode right) => left.SignedValue == right.SignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ResultCode left, ResultCode right) => left.SignedValue != right.SignedValue;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(int raw) => this == raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ResultCode left, int right) => left.SignedValue == right;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ResultCode left, int right) => left.SignedValue != right;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(uint raw) => this == raw;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ResultCode left, uint right) => left.UnsignedValue == right;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ResultCode left, uint right) => left.UnsignedValue != right;

    #endregion

    #region Cast

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator int(ResultCode hresult) => hresult.SignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ResultCode(int raw) => new(raw);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(ResultCode hresult) => hresult.UnsignedValue;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ResultCode(uint raw) => new(raw);

    #endregion

#if ManagedStrings
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override string ToString() => IsSuccess ? $"Success (0x{SignedValue:X8})" : $"Error (0x{SignedValue:X8})";
#endif
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override int GetHashCode() => SignedValue;
}