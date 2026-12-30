#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Shell32;

/// <summary>
/// Blittable (unmanaged) struct with size 56. Contains information that SHFileOperationW uses to perform file operations. WinAPI: SHFILEOPSTRUCTW
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 56)]
public unsafe partial struct ShellFileOperationInfo :
	IEqualityOperators<ShellFileOperationInfo, ShellFileOperationInfo, bool>, IEquatable<ShellFileOperationInfo>
{
	#region Construct

	public ShellFileOperationInfo(
User32.WindowHandle Window,
FileOperationType Operation,
char* From,
char* To,
FileOperationFlags Flags,
Bool32 AnyOperationsAborted,
NameMappingHandle NameMappings,
char* ProgressTitle
	)
	{
		this.Window = Window;

		this.Operation = Operation;

		this.From = From;

		this.To = To;

		this.Flags = Flags;

		this.AnyOperationsAborted = AnyOperationsAborted;

		this.NameMappings = NameMappings;

		this.ProgressTitle = ProgressTitle;

	}

	#endregion

	#region Fields

	[FieldOffset(0)] public User32.WindowHandle Window;

	[FieldOffset(8)] public FileOperationType Operation;

	[FieldOffset(16)] public char* From;

	[FieldOffset(24)] public char* To;

	[FieldOffset(32)] public FileOperationFlags Flags;

	[FieldOffset(36)] public Bool32 AnyOperationsAborted;

	[FieldOffset(40)] public NameMappingHandle NameMappings;

	[FieldOffset(48)] public char* ProgressTitle;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is ShellFileOperationInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(ShellFileOperationInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(ShellFileOperationInfo a, ShellFileOperationInfo b)
	{
		return
		a.Window == b.Window &&

		a.Operation == b.Operation &&

		a.From == b.From &&

		a.To == b.To &&

		a.Flags == b.Flags &&

		a.AnyOperationsAborted == b.AnyOperationsAborted &&

		a.NameMappings == b.NameMappings &&

		a.ProgressTitle == b.ProgressTitle
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(ShellFileOperationInfo a, ShellFileOperationInfo b)
	{
		return
		!(a.Window == b.Window) ||

		!(a.Operation == b.Operation) ||

		!(a.From == b.From) ||

		!(a.To == b.To) ||

		!(a.Flags == b.Flags) ||

		!(a.AnyOperationsAborted == b.AnyOperationsAborted) ||

		!(a.NameMappings == b.NameMappings) ||

		!(a.ProgressTitle == b.ProgressTitle)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	ShellFileOperationInfo
	{
		Window: {{Window}},

		Operation: {{Operation}},

		From: {{(ulong)From:X16}},

		To: {{(ulong)To:X16}},

		Flags: {{Flags}},

		AnyOperationsAborted: {{AnyOperationsAborted}},

		NameMappings: {{NameMappings}},

		ProgressTitle: {{(ulong)ProgressTitle:X16}}
	}
	""";

	#endregion
#endif
}
#nullable disable


