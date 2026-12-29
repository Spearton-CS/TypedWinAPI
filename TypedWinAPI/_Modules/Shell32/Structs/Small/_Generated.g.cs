#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Shell32;

/// <summary>
/// Contains information that the SHFileOperation function uses to perform file operations.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 56)]
public unsafe partial struct SHFILEOPSTRUCTW :
	IEqualityOperators<SHFILEOPSTRUCTW, SHFILEOPSTRUCTW, bool>, IEquatable<SHFILEOPSTRUCTW>
{
	#region Construct

	public SHFILEOPSTRUCTW(
User32.WindowHandle hwnd,
FileOperationType wFunc,
char* pFrom,
char* pTo,
FileOperationFlags fFlags,
Bool32 fAnyOperationsAborted,
NameMappingHandle hNameMappings,
char* lpszProgressTitle
	)
	{
		this.hwnd = hwnd;

		this.wFunc = wFunc;

		this.pFrom = pFrom;

		this.pTo = pTo;

		this.fFlags = fFlags;

		this.fAnyOperationsAborted = fAnyOperationsAborted;

		this.hNameMappings = hNameMappings;

		this.lpszProgressTitle = lpszProgressTitle;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public User32.WindowHandle hwnd;

	[FieldOffset(8)] public FileOperationType wFunc;

	[FieldOffset(16)] public char* pFrom;

	[FieldOffset(24)] public char* pTo;

	[FieldOffset(32)] public FileOperationFlags fFlags;

	[FieldOffset(36)] public Bool32 fAnyOperationsAborted;

	[FieldOffset(40)] public NameMappingHandle hNameMappings;

	[FieldOffset(48)] public char* lpszProgressTitle;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is SHFILEOPSTRUCTW other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(SHFILEOPSTRUCTW other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(SHFILEOPSTRUCTW a, SHFILEOPSTRUCTW b)
	{
		return
		a.hwnd == b.hwnd &&

		a.wFunc == b.wFunc &&

		a.pFrom == b.pFrom &&

		a.pTo == b.pTo &&

		a.fFlags == b.fFlags &&

		a.fAnyOperationsAborted == b.fAnyOperationsAborted &&

		a.hNameMappings == b.hNameMappings &&

		a.lpszProgressTitle == b.lpszProgressTitle
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(SHFILEOPSTRUCTW a, SHFILEOPSTRUCTW b)
	{
		return
		!(a.hwnd == b.hwnd) ||

		!(a.wFunc == b.wFunc) ||

		!(a.pFrom == b.pFrom) ||

		!(a.pTo == b.pTo) ||

		!(a.fFlags == b.fFlags) ||

		!(a.fAnyOperationsAborted == b.fAnyOperationsAborted) ||

		!(a.hNameMappings == b.hNameMappings) ||

		!(a.lpszProgressTitle == b.lpszProgressTitle)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	SHFILEOPSTRUCTW
	{
		hwnd: {{hwnd}},

		wFunc: {{wFunc}},

		pFrom: {{(ulong)pFrom:X16}},

		pTo: {{(ulong)pTo:X16}},

		fFlags: {{fFlags}},

		fAnyOperationsAborted: {{fAnyOperationsAborted}},

		hNameMappings: {{hNameMappings}},

		lpszProgressTitle: {{(ulong)lpszProgressTitle:X16}}
	}
	""";

	#endregion
#endif
}
#nullable disable


