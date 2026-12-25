

#nullable enable
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Numerics;


namespace TypedWinAPI.Imports;

public static unsafe partial class Test
{
	public const string LibName = "test.dll";

	#region AA

	[LibraryImport(LibName, SetLastError = true)]
	public static partial void AA1(
		ref int a,
		out int b
	);
	[LibraryImport(LibName, StringMarshalling = StringMarshalling.Utf16)]
	public static partial int AA2(
		in int a,
		out int b
	);

	#endregion
	#region Other

	[LibraryImport(LibName)]
	public static partial void Other1(
	);

	#endregion
}

#nullable disable
