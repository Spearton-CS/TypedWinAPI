#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Shell32;

/// <summary>
/// Blittable (unmanaged) struct with size 112. Contains information used by ShellExecuteExW. WinAPI: SHELLEXECUTEINFOW
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 112)]
public unsafe partial struct ShellExecuteInfo
{

	#region Fields

	[FieldOffset(0)] public readonly uint Size;

	[FieldOffset(4)] public ShellExecuteFlags Flags;

	[FieldOffset(8)] public User32.WindowHandle Window;

	[FieldOffset(16)] public char* Verb;

	[FieldOffset(24)] public char* File;

	[FieldOffset(32)] public char* Parameters;

	[FieldOffset(40)] public char* Directory;

	[FieldOffset(48)] public User32.ShowWindowCommand ShowCommand;

	[FieldOffset(56)] public Kernel32.InstanceHandle AppInstance;

	[FieldOffset(64)] public ShellItemId* ItemIdList;

	[FieldOffset(72)] public char* ClassName;

	[FieldOffset(80)] public ADVAPI32.KeyHandle ClassKey;

	[FieldOffset(88)] public User32.HotKey HotKey;

	[FieldOffset(96)] public User32.IconHandle Icon;

	[FieldOffset(96)] public User32.MonitorHandle Monitor;

	[FieldOffset(104)] public Kernel32.ProcessHandle Process;

	#endregion

	#region Equality

#if ManagedObjects
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override bool Equals(object? obj) => obj is ShellExecuteInfo other ? Equals(other) : false;
#endif
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool Equals(scoped in ShellExecuteInfo other) => this == other;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator ==(scoped in ShellExecuteInfo a, scoped in ShellExecuteInfo b)
	{
		return
		a.Size == b.Size &&

		a.Flags == b.Flags &&

		a.Window == b.Window &&

		a.Verb == b.Verb &&

		a.File == b.File &&

		a.Parameters == b.Parameters &&

		a.Directory == b.Directory &&

		a.ShowCommand == b.ShowCommand &&

		a.AppInstance == b.AppInstance &&

		a.ItemIdList == b.ItemIdList &&

		a.ClassName == b.ClassName &&

		a.ClassKey == b.ClassKey &&

		a.HotKey == b.HotKey &&

		a.Icon == b.Icon &&

		a.Process == b.Process
;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool operator !=(scoped in ShellExecuteInfo a, scoped in ShellExecuteInfo b)
	{
		return
		!(a.Size == b.Size) ||

		!(a.Flags == b.Flags) ||

		!(a.Window == b.Window) ||

		!(a.Verb == b.Verb) ||

		!(a.File == b.File) ||

		!(a.Parameters == b.Parameters) ||

		!(a.Directory == b.Directory) ||

		!(a.ShowCommand == b.ShowCommand) ||

		!(a.AppInstance == b.AppInstance) ||

		!(a.ItemIdList == b.ItemIdList) ||

		!(a.ClassName == b.ClassName) ||

		!(a.ClassKey == b.ClassKey) ||

		!(a.HotKey == b.HotKey) ||

		!(a.Icon == b.Icon) ||

		!(a.Process == b.Process)
;
	}

	#endregion
#if ManagedStrings
	#region Format And Parse

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly override string ToString() =>
	$$"""
	ShellExecuteInfo
	{
		Size: {{Size}},

		Flags: {{Flags}},

		Window: {{Window}},

		Verb: {{(ulong)Verb:X16}},

		File: {{(ulong)File:X16}},

		Parameters: {{(ulong)Parameters:X16}},

		Directory: {{(ulong)Directory:X16}},

		ShowCommand: {{ShowCommand}},

		AppInstance: {{AppInstance}},

		ItemIdList: {{(ulong)ItemIdList:X16}},

		ClassName: {{(ulong)ClassName:X16}},

		ClassKey: {{ClassKey}},

		HotKey: {{HotKey}},

		Icon: {{Icon}},

		Monitor: {{Monitor}},

		Process: {{Process}}
	}
	""";

	#endregion
#endif
}
#nullable disable


