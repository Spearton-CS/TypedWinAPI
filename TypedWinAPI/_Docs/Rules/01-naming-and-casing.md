# Naming and Casing rules

---

## Casing:
- ## C#-casing
	- ### PascalCase for Types, Functions, Properties, Fields
	- ### camelCase for parameters
	- ### UPPERCASE for abbreviations and some cases, where short-names similar to abbreviations. (HWND, ATOM) Because we're not in Java, no one types Hwnd

---

## Imports:
- ### 1-to-1 from Win32 (keep suffixes and prefixes)
	+ ### Prefixes, as Module name (e.g., Gdip in GDIPlus P/Invoke) should be removed
	+ ### Suffixes, as index/valuetype/... of overload (e.g., 1, 2, I in GDIPlus P/Invoke for CreatePen and other) should be removed
- ### C#-casing
- ### One Entry Point - One named method (and any count of overloads)

---

## Helpers:
- ### 1-to-1 from Native if "ported" from C/C++
- ### 1-to-1 from Import if "inlined-overload" (DeviceIoControl with "raw uint" -> DeviceIoControl with typed enums)
- ### C#-casing

---

## Types:
- ### C#-casing
- ### Keep suffixes (such as W) from Win32
	+ ### Prefixes, as Module name (e.g., Gdip in GDIPlus P/Invoke) should be removed
	+ ### Suffixes, as index/valuetype/... of overload (e.g., 1, 2, I in GDIPlus P/Invoke for CreatePen and other) should be removed
- ### New enums (from unnamed constants for special methods) should be named using the name of the Function | Struct