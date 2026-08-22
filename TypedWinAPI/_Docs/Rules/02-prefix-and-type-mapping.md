# Prefix and Type mapping rules.

---

## Prefix map

### Prefix must be replaced with Name suffix if no other type indicator in name to type.
- ### E.g., cchFilename -> FileNameChars, cchNameLength -> NameLength

---

| Prefix | TypedWinAPI Type | Name suffix | Comment |
| :---: | :---: | :---: | :---: |
| b / f | Bool1 | Flag | --- |
| by | byte | --- | --- |
| c | uint | Count | --- |
| cb | uint | Bytes | --- |
| ch | char | Char | --- |
| cw | uint | Words | --- |
| cch | uint | Chars | --- |
| clr / cr | uint / Gdi32.ColorRef | Color | --- |
| dw | uint | --- | --- |
| h | Handle / H... | Handle | --- |
| hr | HResult | Result / Status | --- |
| i | int | Index | --- |
| id | uint | Id | --- |
| n | int / uint | Number | --- |
| p / lp | pointer / ref / in / out | Pointer / Ref / In / Out / String | --- |
| pfn / lpfn / fn | delegate* unmanaged | Callback / Proc | --- |
| psz / lpsz | char* / byte* | --- | null-terminated string |
| pt | TypedWinAPI.Point | Point / Pos | --- |
| qw | ulong | --- | --- |
| rc | TypedWinAPI.Rect | Rect / Bounds | --- |
| sz | byte* | --- | null-terminated ANSI-string |
| w | ushort | --- | --- |
| wsz / lpwsz | char* | --- | null-terminated UTF16-string |

---

## Type map

### This map only contains "primitives", so it will not be expanded to include "GDI32 handles" and other 1-to-1 named types.
### Every nint|nuint if possible should be a long|ulong, because TypedWinAPI exclusively targets 64-bit.

---

| Win32 | TypedWinAPI | Comment |
| :---: | :---: | :---: |
| BYTE | byte | --- |
| WORD | ushort | --- |
| DWORD | uint | --- |
| QWORD | ulong | --- |
| SHORT | short | --- |
| USHORT | ushort | --- |
| LONG / INT | int | --- |
| ULONG / UINT | uint | --- |
| LONGLONG | long | --- |
| ULONGLONG | ulong | --- |
| FLOAT | float | --- |
| DOUBLE | double | --- |
| ULONG_PTR / DWORD_PTR | ulong | --- |
| LONG_PTR / INT_PTR | long | --- |
| SIZE_T | ulong | Bytes / Size |
| SSIZE_T | long | Bytes / Size |
| BOOL | Bool4 | --- |
| BOOLEAN | Bool1 | --- |
| Handle / H... | Handle / H... | --- |
| LPSTR / LPCSTR | byte* (null-terminated) | --- |
| LPWSTR / LPCWSTR | char* (null-terminated) | --- |
| VOID* / LPVOID / PVOID | void* / long | --- |

---