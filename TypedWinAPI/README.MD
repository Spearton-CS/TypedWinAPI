# `TypedWinAPI` is strong-typed, near 1-to-1, maximum zero-cost and "modern" WinAPI representation on C# .NET.

## Features
| Feature | Why |
| :---: | :---: |
| **Strict type safety** | Using `WndProcMsgType`, `TrackMouseEvent`, `HWND` and others instead of "magic numbers" and "auto-structs" saves ~~a lot of mental health~~ DX, time and runtime-bug catch cases |
| **Typed-handles instead of one abstraction or raw integers** | Just like strict type safety, it's good for DX, and preventing bugs from ~1990 as in `C` and `C++`, where you try to pass `HModule` as `HWND` |
| **Total inlining** | Zero-cost abstraction is always good, that's not the level of `NativeAOT` optimization or `C++`, but also works better than "everything auto-resolve by compiler" |
| **Single-assembly instead of isolated assemblies per domain** | Single monolith library works infinitely better with `NativeAOT` `Trimming` than a mesh of multi-project dependencies |
| **Modern-only** | Using `.NET 10`, `Windows 11`, `NativeAOT` provides best DX, runtime guarantees and normal support from Microsoft (security updates for `.NET`, performance updates for `NativeAOT`, updates for `Windows`) |

---
# *Here will be examples of using and projects that use `TypedWinAPI`*

	//Conceptual example
	
	//Without TypedWinAPI:
	{
		[LibraryImport("user32.dll", SetLastError = true)]
		public static partial nint LoadCursorW(nint hInstance, string lpCursorName);

		nint hInstance = ___;
		string curName = ___;

		nint cur = LoadCursorW(hInstance, curName);
	}

	//With CsWin32 or analog:
	{
		//.txt file
		nint hInstance = ___;
		string curName = ___;
		nint cur = ___.LoadCursorW(hInstance, curName);
	}

	//With TypedWinAPI:
	{
		using TypedWinAPI;
		using TypedWinAPI.User32;
		using TypedWinAPI.Kernel32;

		HInstance hInstance = Kernel32.GetModuleHandleW((char*)null);
		string curName = ___;
		HCursor cur = User32.LoadCursorW(hInstance, curName);
	}

---
# *Runtime stricts*

- ## `.NET 10` or higher (`NativeAOT` compatible, `trimming` ready and recommended)
- ## `Windows 11` only (but *in theory* possible to run on `Windows 10`), tested on latest versions only.
- ## `X64` only (but *in theory* possible to run on `ARM64`, but NOT TESTED)

---
# Is it for *you*?

1. ## You are able and willing to use some unsafe-code (such as `fixed` statements or `delegate*` pointers in places where you call imports)
2. ## You know WinAPI signatures, or can find them via XML-docs in code or google it
3. ## Also better to use `NativeAOT` (99.9% of used code will be inlined or|and optimized if possible, *in theory*) or|and `trimming` (99.9% of code will be eliminated, if you don't use it)

---
# Project status

## For now `TypedWinAPI` isn't released, but beta can be available on [nuget](https://nuget.org) and [github](https://github.com)

## Roadmap

| Goal | Why | It is done |
| :---: | :---: | :---: |
| Remove old `TemplateSourceGenerator` and replace its `.g.cs` to `.tt` templates and partial `.cs` files | `TemplateSourceGenerator` is unsupportable, DSL-like, `C#` console app that "replaces `T4`", but `T4` + partial `.cs` better to use and more readable | 90% (3 files left) |
| Define all fundamental rules | Make sure, that project will be stable, supportable and without accidental breaking-changes "because there's exception of mind-rules" | 40% or less |
| Follow all fundamental rules | Also as previous | 15% or less |
| Define more imports and types for core domains (such as `Kernel32`, `DWMAPI`, `Shell32`) | Make library implemented at least to replace "daily" `P/Invoke` | 0% (compared to 1.0.1 ver) |
| Replace `copilot`-generated xml-docs with real xml-docs from `Win32` + own xml-docs | Make library more useful for newcomers in `WinAPI` | 5% |
| Complete `/_Docs` | Make library more useful and understandable for source-code readers | - |
| Release version as 1.0.2 | - | - |

---
# Documentation

# More information in `$(ProjectDir)/_Docs` (such as directory hierarchy)