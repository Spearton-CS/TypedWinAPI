# TypedWinAPI — Windows 11 Built-in User-Mode DLL Roadmap

```
This md is AI-generated, so before implementing or referencing on it will be validated on my real Windows 11 26H2
```

Target: **Windows 11 (x64 / ARM64)**, out-of-the-box system DLLs only.  
*Current counts reflect the `dev1.0.4` snapshot. Remaining TODO counts are practical user-mode coverage estimates (excluding obsolete 16-bit/Win9x/ANSI duplicates).*

---

## Common
Core Win32 APIs required by almost any desktop, console, or system application.

- [ ] **`kernel32.dll`** *(Partial — Current: 79 funcs, 9 handles, 28 structs/primitives)*
  - **Scope:** Core OS services: processes, threads, virtual memory, file I/O, pipes, synchronization, console, DLL loading, timers, and locale.
  - **TODO:** ~180–250 functions (Console API, Pipes, Job Objects, Thread Pool, Overlapped I/O, Synchronization primitives, Memory/Heap, NLS/Locale) | ~60–90 structs/primitives/handles.
- [ ] **`user32.dll`** *(Partial — Current: 68 funcs, 6 handles, 10 structs/primitives)*
  - **Scope:** Windowing, message loop, keyboard/mouse/raw input, clipboard, monitors, cursors, icons, menus, hooks, and dialogs.
  - **TODO:** ~150–200 functions (Raw Input, Clipboard, Hooks, Menus, Carets, Timers, Multi-monitor/Display config, Touch/Pointer, Window Stations/Desktops) | ~50–70 structs/primitives/handles.
- [ ] **`gdi32.dll`** *(Partial — Current: 42 funcs, 10 handles, 3 structs/primitives)*
  - **Scope:** Classic 2D graphics device interface: device contexts (`DeviceContextHandle`), bitmaps, brushes, pens, fonts, regions, and blitting.
  - **TODO:** ~60–90 functions (Paths, Regions, Clipping, World Transforms, DIB sections, Font metrics/enumeration, Printing/Metafile basics) | ~25–40 structs/primitives/handles.
- [ ] **`advapi32.dll`** *(Partial — Current: 0 funcs, 2 handles, 0 structs/primitives)*
  - **Scope:** Registry, Windows services (SCM), access tokens, ACLs/security descriptors, event logging, and privileges management.
  - **TODO:** ~90–130 functions (Registry `Reg*`, Services `OpenSCManager`/`CreateService`, Tokens/Privileges, Security Descriptors/ACLs) | ~30–45 structs/primitives/handles.
- [ ] **`shell32.dll`** *(Partial — Current: 9 funcs, 1 handle, 4 structs/primitives)*
  - **Scope:** Windows Shell: `ShellExecute`, known folders, file operations, tray icons (`Shell_NotifyIcon`), drag-and-drop, and taskbar integration.
  - **TODO:** ~40–60 functions (Tray icons, AppBar, File info `SHGetFileInfoW`, Known Folders, Drag & Drop, Recycle Bin, Shell Links) | ~20–30 structs/primitives/handles (+ ~10 COM interfaces for `IFileDialog`/`ITaskbarList3`).
- [ ] **`shcore.dll`** *(Partial — Current: 3 funcs, 0 handles, 0 structs/primitives)*
  - **Scope:** Per-monitor DPI awareness, monitor scaling factors, and Shell stream/scaling helpers.
  - **TODO:** ~10–15 functions (`GetScaleFactorForMonitor`, `SHCreateStreamOnFileEx`, `SHCreateMemStream`, `RegisterScaleChangeEvent`) | ~3–5 structs/primitives/handles.
- [ ] **`dwmapi.dll`** *(Planned — Not Started)*
  - **Scope:** Desktop Window Manager: Mica/Acrylic backdrop attributes, dark mode title bar, window cloaking, frame margins, thumbnails, and composition timing.
  - **TODO:** ~25–30 functions | ~10–15 structs/primitives/handles.
- [ ] **`uxtheme.dll`** *(Planned — Not Started)*
  - **Scope:** Visual styles, theme-aware control rendering, buffered paint, and dark mode scrollbars/menus.
  - **TODO:** ~35–45 functions | ~10–15 structs/primitives/handles.
- [ ] **`comctl32.dll`** *(Not Started)*
  - **Scope:** Common Controls v6: `TaskDialogIndirect`, window subclassing (`SetWindowSubclass`), image lists, and standard controls.
  - **TODO:** ~35–50 functions | ~20–30 structs/primitives/handles.
- [ ] **`winmm.dll`** *(Not Started)*
  - **Scope:** High-resolution multimedia timers (`timeBeginPeriod`/`timeEndPeriod`, `timeGetTime`), legacy wave audio, MIDI, and basic joystick API.
  - **TODO:** ~30–45 functions | ~15–20 structs/primitives/handles.

---

## UsuallyNeeded
Frequently used APIs for modern apps, audio, networking, security, and input.

- [ ] **`gdiplus.dll`** *(Partial — Current: 89 funcs, 14 handles, 7 structs/primitives)*
  - **Scope:** Flat C API for GDI+: anti-aliased 2D drawing, image loading/saving, paths, gradients, matrices, and text rendering.
  - **TODO:** ~80–120 functions (Image encoders/decoders, `BitmapData`/LockBits, ColorMatrix/ImageAttributes, Matrix transforms, Regions, Path gradients, Effects) | ~20–30 structs/primitives/handles.
- [x] **`msimg32.dll`** *(Near Complete — Current: 6 funcs, 0 handles, 4 structs/primitives)*
  - **Scope:** GDI extensions: `AlphaBlend`, `TransparentBlt`, and `GradientFill`.
  - **TODO:** ~0–2 functions | ~0 structs/primitives/handles *(core user-mode surface is complete; migrate `Imports.cs` to `Imports.tt`)*.
- [ ] **`ntdll.dll`** *(Not Started)*
  - **Scope:** Native API layer under `kernel32`: real OS version (`RtlGetVersion`), `NtQuerySystemInformation`, fast memory/process queries, and high-precision wait timers.
  - **TODO:** ~40–70 functions | ~30–50 structs/primitives/handles.
- [ ] **`ole32.dll`** *(Not Started)*
  - **Scope:** COM initialization (`CoInitializeEx`), `CoCreateInstance`, task memory allocator, structured storage, and OLE Drag & Drop.
  - **TODO:** ~30–40 functions | ~15–20 structs/primitives/handles (+ core COM `IUnknown`/`IStream`/`IDataObject`).
- [ ] **`oleaut32.dll`** *(Not Started)*
  - **Scope:** COM Automation: `BSTR`, `SAFEARRAY`, `VARIANT`, and `IDispatch` helpers.
  - **TODO:** ~35–50 functions | ~10–15 structs/primitives/handles.
- [ ] **`combase.dll`** *(Not Started)*
  - **Scope:** Modern COM and WinRT core runtime: `RoInitialize`, `RoGetActivationFactory`, `WindowsCreateString` (`HSTRING`).
  - **TODO:** ~20–30 functions | ~5–10 structs/primitives/handles.
- [ ] **`imm32.dll`** *(Planned — Not Started)*
  - **Scope:** Input Method Editor (IME) context, composition strings, and candidate windows for CJK/complex text input.
  - **TODO:** ~25–35 functions | ~8–12 structs/primitives/handles.
- [ ] **`bcrypt.dll`** *(Not Started)*
  - **Scope:** Cryptography API: Next Generation (CNG): hashing, symmetric/asymmetric encryption, key derivation, and CSPRNG (`BCryptGenRandom`).
  - **TODO:** ~30–40 functions | ~15–20 structs/primitives/handles.
- [ ] **`crypt32.dll`** *(Not Started)*
  - **Scope:** X.509 certificates, certificate stores, and DPAPI (`CryptProtectData` / `CryptUnprotectData`).
  - **TODO:** ~30–45 functions | ~20–30 structs/primitives/handles.
- [ ] **`ws2_32.dll`** *(Not Started)*
  - **Scope:** Winsock2: raw TCP/UDP sockets, overlapped I/O, and DNS resolution.
  - **TODO:** ~45–60 functions | ~20–25 structs/primitives/handles.
- [ ] **`iphlpapi.dll`** *(Not Started)*
  - **Scope:** IP Helper: network adapters, IP/MAC addresses, routing tables, active TCP/UDP connection tables, and ICMP ping.
  - **TODO:** ~30–45 functions | ~25–35 structs/primitives/handles.
- [ ] **`winhttp.dll`** *(Not Started)*
  - **Scope:** Native HTTP/HTTPS client with system proxy support and WebSocket support.
  - **TODO:** ~30–40 functions | ~12–18 structs/primitives/handles.
- [ ] **`xinput1_4.dll`** *(Not Started)*
  - **Scope:** Built-in Xbox controller input, rumble, capabilities, and battery status.
  - **TODO:** ~7 functions | ~8–10 structs/primitives/handles.
- [ ] **`powrprof.dll`** *(Not Started)*
  - **Scope:** Power management: power schemes, battery status, sleep/hibernate control, and power notifications.
  - **TODO:** ~20–30 functions | ~10–15 structs/primitives/handles.
- [ ] **`wtsapi32.dll`** *(Not Started)*
  - **Scope:** Terminal Services / user sessions: lock/unlock notifications, session enumeration, and RDP state.
  - **TODO:** ~15–25 functions | ~8–12 structs/primitives/handles.
- [ ] **`psapi.dll`** *(Not Started)*
  - **Scope:** Process status helpers: module enumeration, working set/memory counters, and device driver lists.
  - **TODO:** ~15–20 functions | ~6–10 structs/primitives/handles.
- [ ] **`version.dll`** *(Not Started)*
  - **Scope:** Reading version info resources (`VS_FIXEDFILEINFO`, strings) from PE binaries.
  - **TODO:** ~5–8 functions | ~2–4 structs/primitives/handles.
- [ ] **`shlwapi.dll`** *(Not Started)*
  - **Scope:** Shell Lightweight Utility API: path helpers, `IStream` utilities, and registry wrappers.
  - **TODO:** ~25–40 functions | ~3–5 structs/primitives/handles.

---

## Graphics & DirectX (Mostly COM)
Hardware-accelerated 2D/3D rendering, text layout, imaging, and window composition. *(Requires `Com.tt` vtable generator.)*

- [ ] **`dxgi.dll`** *(Not Started)*
  - **Scope:** DirectX Graphics Infrastructure: swap chains, GPU adapters, outputs/monitors, HDR metadata, and Desktop Duplication API.
  - **TODO:** ~5–8 functions | ~35–45 structs/primitives/handles + ~20 COM interfaces.
- [ ] **`d3d11.dll`** *(Not Started)*
  - **Scope:** Direct3D 11 3D graphics and compute API (with built-in WARP software fallback).
  - **TODO:** ~3–5 functions | ~60–80 structs/primitives/handles + ~30–40 COM interfaces.
- [ ] **`d3d12.dll`** *(Not Started)*
  - **Scope:** Direct3D 12 low-level 3D graphics and compute API.
  - **TODO:** ~8–12 functions | ~120–160 structs/primitives/handles + ~40–60 COM interfaces.
- [ ] **`d2d1.dll`** *(Not Started)*
  - **Scope:** Direct2D hardware-accelerated 2D vector graphics, geometry, and effects.
  - **TODO:** ~10–15 functions | ~40–55 structs/primitives/handles + ~25–35 COM interfaces.
- [ ] **`dwrite.dll`** *(Not Started)*
  - **Scope:** DirectWrite high-quality text layout, font enumeration, and ClearType glyph rendering.
  - **TODO:** ~1–2 functions | ~30–40 structs/primitives/handles + ~20–25 COM interfaces.
- [ ] **`dcomp.dll`** *(Not Started)*
  - **Scope:** DirectComposition: low-latency visual trees, per-pixel alpha swap chains, and animations.
  - **TODO:** ~4–6 functions | ~10–15 structs/primitives/handles + ~15–20 COM interfaces.
- [ ] **`windowscodecs.dll`** *(Not Started)*
  - **Scope:** Windows Imaging Component (WIC): decoding/encoding PNG, JPEG, BMP, GIF, TIFF, ICO, and pixel format conversion.
  - **TODO:** ~10–15 functions | ~15–20 structs/primitives/handles + ~20–25 COM interfaces.
- [ ] **`opengl32.dll`** *(Not Started)*
  - **Scope:** OpenGL 1.1 core and WGL context creation / ICD driver loader (`wglGetProcAddress`).
  - **TODO:** ~20–25 WGL functions (+ optional GL 1.1 core) | ~5–8 structs/primitives/handles.
- [ ] **`d3dcompiler_47.dll`** *(Not Started)*
  - **Scope:** Legacy HLSL shader compiler (D3D11 / Shader Model 5.0) and shader reflection.
  - **TODO:** ~10–15 functions | ~15–20 structs/primitives/handles + ~5 COM interfaces.
- [ ] **`dxva2.dll`** *(Not Started)*
  - **Scope:** DirectX Video Acceleration and DDC/CI physical monitor control (brightness, contrast, VCP codes).
  - **TODO:** ~15–25 functions | ~8–12 structs/primitives/handles.

---

## Audio & Media (Mostly COM)
Low-latency audio I/O, loopback capture, and hardware video/audio processing.

- [ ] **`mmdevapi.dll`** *(Not Started)*
  - **Scope:** Multimedia Device API / WASAPI entry point: audio endpoint enumeration, playback, capture, and loopback recording.
  - **TODO:** ~2–5 functions | ~15–20 structs/primitives/handles + ~15 COM interfaces.
- [ ] **`avrt.dll`** *(Not Started)*
  - **Scope:** Multimedia Class Scheduler Service (MMCSS): real-time thread priority boosting for audio/video threads.
  - **TODO:** ~10–12 functions | ~2–3 structs/primitives/handles.
- [ ] **`mfplat.dll` / `mf.dll` / `mfreadwrite.dll`** *(Not Started)*
  - **Scope:** Media Foundation platform, hardware video/audio encoding/decoding (`IMFSourceReader`, `IMFSinkWriter`), and webcam/mic capture.
  - **TODO:** ~30–45 functions | ~25–35 structs/primitives/handles + ~25–35 COM interfaces.
- [ ] **`propsys.dll`** *(Not Started)*
  - **Scope:** Property System (`IPropertyStore`, `PROPVARIANT`, `PROPERTYKEY`) used heavily by WASAPI, Shell, and Media Foundation.
  - **TODO:** ~15–20 functions | ~8–12 structs/primitives/handles + ~4 COM interfaces.

---

## Hardware, Devices & Peripherals
Direct device enumeration, USB/HID communication, Bluetooth, and Wi-Fi.

- [ ] **`setupapi.dll`** *(Not Started)*
  - **Scope:** Device installation and enumeration (`SetupDiGetClassDevs`), hardware IDs, and driver info.
  - **TODO:** ~25–35 functions | ~15–20 structs/primitives/handles.
- [ ] **`cfgmgr32.dll`** *(Not Started)*
  - **Scope:** Configuration Manager: modern, faster device tree traversal, device properties, and PnP notifications.
  - **TODO:** ~25–35 functions | ~10–15 structs/primitives/handles.
- [ ] **`hid.dll`** *(Not Started)*
  - **Scope:** Human Interface Devices: direct HID report reading/writing for mice, keyboards, and custom USB peripherals.
  - **TODO:** ~20–25 functions | ~10–15 structs/primitives/handles.
- [ ] **`winusb.dll`** *(Not Started)*
  - **Scope:** User-mode access to generic USB devices using the WinUSB driver.
  - **TODO:** ~20–25 functions | ~8–12 structs/primitives/handles.
- [ ] **`bluetoothapis.dll`** *(Not Started)*
  - **Scope:** Classic Bluetooth radio/device discovery, pairing, and service queries.
  - **TODO:** ~20–30 functions | ~12–18 structs/primitives/handles.
- [ ] **`wlanapi.dll`** *(Not Started)*
  - **Scope:** Native Wi-Fi API: scanning networks, signal strength, profiles, and connection state.
  - **TODO:** ~20–25 functions | ~20–30 structs/primitives/handles.

---

## Diagnostics, Debugging & Performance
Crash dumps, stack walking, profiling, and system telemetry.

- [ ] **`dbghelp.dll`** *(Not Started)*
  - **Scope:** `MiniDumpWriteDump`, PDB symbol resolution, stack walking (`StackWalk64`), and PE image helpers.
  - **TODO:** ~25–35 functions | ~20–30 structs/primitives/handles.
- [ ] **`pdh.dll`** *(Not Started)*
  - **Scope:** Performance Data Helper: reading Windows Performance Counters (CPU, disk, network, GPU).
  - **TODO:** ~20–25 functions | ~10–15 structs/primitives/handles.
- [ ] **`tdh.dll`** *(Not Started)*
  - **Scope:** Trace Data Helper: decoding Event Tracing for Windows (ETW) events.
  - **TODO:** ~15–20 functions | ~15–25 structs/primitives/handles.
- [ ] **`wevtapi.dll`** *(Not Started)*
  - **Scope:** Modern Windows Event Log API (subscribing, querying, and publishing events).
  - **TODO:** ~20–25 functions | ~8–12 structs/primitives/handles.
- [ ] **`rstrtmgr.dll`** *(Not Started)*
  - **Scope:** Restart Manager: finding which processes are locking a specific file.
  - **TODO:** ~8–10 functions | ~5–8 structs/primitives/handles.
- [ ] **`wer.dll`** *(Not Started)*
  - **Scope:** Windows Error Reporting (WER) integration and custom crash report registration.
  - **TODO:** ~10–15 functions | ~5–8 structs/primitives/handles.

---

## Networking, Security & Auth
Higher-level networking, credentials, firewall, and enterprise auth.

- [ ] **`dnsapi.dll`** *(Not Started)*
  - **Scope:** Direct DNS queries (`DnsQuery_W`), cache flushing, and DNS record inspection.
  - **TODO:** ~10–15 functions | ~20–30 structs/primitives/handles.
- [ ] **`wininet.dll`** *(Not Started)*
  - **Scope:** Legacy WinINet HTTP/FTP client (shared cache/cookies with system settings).
  - **TODO:** ~25–35 functions | ~10–15 structs/primitives/handles.
- [ ] **`secur32.dll`** *(Not Started)*
  - **Scope:** Security Support Provider Interface (SSPI): Kerberos, NTLM, Schannel (TLS), and user name formats.
  - **TODO:** ~20–30 functions | ~15–25 structs/primitives/handles.
- [ ] **`ncrypt.dll`** *(Not Started)*
  - **Scope:** CNG Key Storage Provider: TPM-backed keys and persistent private keys.
  - **TODO:** ~20–30 functions | ~10–15 structs/primitives/handles.
- [ ] **`credui.dll`** *(Not Started)*
  - **Scope:** Windows Credential UI prompts (`CredUIPromptForWindowsCredentialsW`).
  - **TODO:** ~8–10 functions | ~4–6 structs/primitives/handles.
- [ ] **`netapi32.dll`** *(Not Started)*
  - **Scope:** Local/domain users, groups, network shares, and workstation/server info.
  - **TODO:** ~25–35 functions | ~20–30 structs/primitives/handles.
- [ ] **`wintrust.dll`** *(Not Started)*
  - **Scope:** Authenticode digital signature verification (`WinVerifyTrust`).
  - **TODO:** ~5–10 functions | ~15–20 structs/primitives/handles.
- [ ] **`userenv.dll`** *(Not Started)*
  - **Scope:** User profiles, environment blocks, and AppContainer utilities.
  - **TODO:** ~12–18 functions | ~4–6 structs/primitives/handles.

---

## Shell, Printing, UI Extras & Niche
Specialized UI dialogs, printing, accessibility, and system utilities.

- [ ] **`comdlg32.dll`** *(Not Started)*
  - **Scope:** Classic common dialogs (Open/Save File, Color, Font, Print) — superseded by COM `IFileDialog`, still built-in.
  - **TODO:** ~10–12 functions | ~8–10 structs/primitives/handles.
- [ ] **`winspool.drv`** *(Not Started)*
  - **Scope:** Printing subsystem: enumerating printers, print jobs, and raw spooler output.
  - **TODO:** ~20–30 functions | ~15–20 structs/primitives/handles.
- [ ] **`uiautomationcore.dll`** *(Not Started)*
  - **Scope:** UI Automation (accessibility tree, screen reading, automated UI interaction).
  - **TODO:** ~5–10 functions | ~15–20 structs/primitives/handles + ~30+ COM interfaces.
- [ ] **`oleacc.dll`** *(Not Started)*
  - **Scope:** Legacy Microsoft Active Accessibility (MSAA) and `AccessibleObjectFromWindow`.
  - **TODO:** ~10–15 functions | ~3–5 structs/primitives/handles + ~3 COM interfaces.
- [ ] **`cabinet.dll`** *(Not Started)*
  - **Scope:** Native CAB archive compression and decompression (`FCI`/`FDI`).
  - **TODO:** ~10–12 functions | ~8–10 structs/primitives/handles.
- [ ] **`msi.dll`** *(Not Started)*
  - **Scope:** Windows Installer database queries and installed product enumeration.
  - **TODO:** ~25–35 functions | ~5–8 structs/primitives/handles.
- [ ] **`virtdisk.dll`** *(Not Started)*
  - **Scope:** Creating, mounting, and managing VHD / VHDX virtual disks.
  - **TODO:** ~15–20 functions | ~15–20 structs/primitives/handles.
- [ ] **`ktmw32.dll`** *(Not Started)*
  - **Scope:** Kernel Transaction Manager (transactional NTFS/Registry).
  - **TODO:** ~10–15 functions | ~3–5 structs/primitives/handles.
- [ ] **`ucrtbase.dll`** *(Not Started)*
  - **Scope:** Universal C Runtime (always part of Windows 11, useful for raw CRT exports if ever needed).
  - **TODO:** ~20–40 functions (on-demand) | ~5–10 structs/primitives/handles.