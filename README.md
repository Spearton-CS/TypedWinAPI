# Strongly Typed WinAPI Imports Without Hidden Allocations

## Why TypedWinAPI? (vs CsWin32 or custom P/Invoke)

Microsoft's `CsWin32` is a powerful tool, but it tries to be everything for everyone, generating bloated, platform-agnostic code with hidden overhead. `TypedWinAPI` takes a radically different approach:

- **Zero-Cost & Blittable:** No hidden allocations, no runtime marshalling (`DisableRuntimeMarshalling`), no COM-wrapper overhead, and no boxing. Everything is built on `scoped` `in`/`ref`/`out`, `Span<T>`/`ReadOnlySpan<T>`, `fixed` blocks, explicit-layout structs, and NativeAOT-friendly P/Invoke.
- **Strict Type Safety:** No blind `IntPtr`, `void*`, or unified `Handle` dumps. Handles are strongly typed (e.g., `ProcessHandle`, `WindowHandle`, `DeviceContextHandle`) and strictly localized to the namespace where they are created.
- **x64 / ARM64 Only (.NET 10+):** Legacy 32-bit bloat is stripped out. It enforces strict 64-bit ABI layouts (using `ulong`/`long` instead of platform-dependent `nuint`/`nint` where appropriate) to ensure flawless memory alignment.
- **Native Exports, Idiomatic .NET Types:** Imported function names match the real Windows C exports 1-to-1 (e.g., `CreateWindowExW`, `DeviceIoControl`), so you always know the exact WinAPI entry point. Everything else — **handles, structs, enums, namespaces, fields, and parameters** — uses clean, unabbreviated, logical .NET-style naming (`PascalCase` for types, namespaces, enums, and fields; `camelCase` for parameters) with no Hungarian notation. Original WinAPI names are preserved in XML documentation for effortless MSDN cross-referencing.
- **Ergonomic Overloads & Compile-Time Safety:** T4-generated Cartesian overloads let you pass raw pointers when needed or safe `scoped in`/`ref`/`out` and `Span<T>`/`ReadOnlySpan<T>` arguments with zero overhead. Lifetime-escaping parameters (such as `OVERLAPPED` or `CRITICAL_SECTION`) are explicitly marked without `scoped` and documented accordingly.

## Architecture & Module Map (Active)

The library is strictly divided into modules representing native Windows DLLs. Handles and enums are logically grouped into monolithic files to avoid project pollution. WinAPI is massive, so percentages represent realistic coverage of the total available native API surface.

| Module | Est. Completion | Implemented Subsystems & Enum Groups |
| :--- | :--- | :--- |
| **MSimg32** | 60% | `BlendingAndGradients` (AlphaBlend, TransparentBlt, GradientFill) |
| **SHCore** | 40% | `Dpi` (Per-Monitor v2 Awareness, Scaling) |
| **GDIPlus** | 40% | `Rendering`, `Typography`, `Core`, `Drawing` |
| **Kernel32** | 35% | `DeviceIoControl`, `FileSystem`, `Memory`, `ProcessesAndThreads`, `Synchronization` |
| **GDI32** | 30% | `FontsAndText`, `Bitmaps`, `DrawingObjects`, `Regions` |
| **User32** | 25% | `Windowing`, `Input` (Keys, Mouse, Hotkeys), `Messages`, `SystemAndDialogs` |
| **Shell32** | 20% | `Execution`, `FileOperations`, `Folders` (Known Folders, SHFileOperation) |
| **Advapi32** | < 1% | Base types only (`KeyHandle`, `TokenHandle`) |

## Future Roadmap (Planned Modules)

Additional Windows subsystems planned for future integration.

| Module | Target Subsystems | Example Target Function |
| :--- | :--- | :--- |
| **Advapi32** | Registry, Access Tokens, Windows Services | `RegOpenKeyExW` |
| **Ole32** | COM Initialization, Task Memory, IStream | `CoTaskMemFree` |
| **Dwmapi** | Desktop Window Manager, Acrylic/Mica, Shadows | `DwmSetWindowAttribute` |
| **Comdlg32** | Common Dialogs (File Open/Save) | `GetOpenFileNameW` |
| **UxTheme** | Window Theming, Visual Styles | `DrawThemeBackground` |
| **Winmm** | Multimedia, High-Resolution Timers | `timeBeginPeriod` |
| **Setupapi** | Device Installation, Hardware IDs | `SetupDiGetClassDevsW` |
| **Ntdll** | Low-Level NT APIs, Process Internals | `NtQueryInformationProcess` |
| **Wtsapi32** | Remote Desktop Services, Session States | `WTSQuerySessionInformationW` |
| **Version** | File Version Info extraction | `GetFileVersionInfoW` |

## How to locate something in sources?
### See /_Docs/Rules/01-file-locations