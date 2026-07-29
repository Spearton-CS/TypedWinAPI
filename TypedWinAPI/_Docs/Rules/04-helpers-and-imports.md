# Imports and Helpers rules

---

## Import signature:
- ### Only `LibraryImport` attribute, `DllImport` is not an option
- ### `SetLastError = true` only if Win32 explicitly states `GetLastError` | `SetLastError` support
- ### Only non-marshaled types (blittable), BUT special-cases as optional overloads:
	- ### `string` instead of `char*` | `byte*` in some cases, when `#if ManagedStrings`
	- ### `SafeHandle`s instead of `Handle`s, when `#if ManagedObjects`
- ### Only public imports, no "magic private import without typing"

---

## Helpers:
- ### `MethodImpl(MethodImplOptions.AggressiveInlining)` MUST be applied to every helper. If a helper cannot be inlined, it is not a helper—it is heavy logic that should be moved to an optional `assembly`
- ### If possible - helper must be "zero-cost" at runtime (e.g., take args, pass them to the Import, but cast some `enum`s into other types)

---

## Overloading:
- ### If possible - overload must be inline-helper (e.g., cast `enum` to raw type)
- ### If not - LibraryImport (e.g., different arg count, `T*` vs `ref/in/out T`)

---

## Import points:
- ### Only TypedWinAPI.*Module*.*Module* `public static unsafe partial class`.