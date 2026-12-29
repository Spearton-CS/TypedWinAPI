# File location rules for TypedWinAPI

## All paths are relative to `$(ProjectDir)`

---

# No namespace:

| Path | Description |
| :--- | :---: |
| `/_Docs` | Documentation files, excluding `README.MD` |
| `/_Docs/Rules` | Code-rules for whole project |
| `/_Docs/Rules/*` | Code-rules for something special in project |
| `/_Modules` | All Imports and Types associated with `WinAPI` modules |

---

# Global namespace (TypedWinAPI):

| Path | Description |
| :--- | :---: |
| `/Enums` | Every "Common" `enum` types of `WinAPI` |
| `/Handles` | Every "Common" `struct` types of `WinAPI` + `T4 (.tt)` templates, that used as Handles |
| `/Structs` | Every "Common" `struct` types of `WinAPI` + `T4 (.tt)` templates |
| `/Structs/Large` | Only `struct` types, those sizeof(`T`) `>` 64 |
| `/Structs/Primitives` | Only `struct` types, those sizeof(`T`) `<=` 8 |
| `/Structs/Small` | Only `struct` types, those sizeof(`T`) `<=` 64, but `>` 8 |

---

# Local namespace (TypedWinAPI.*):

| Path | Description |
| :--- | :---: |
| `/_Modules/T` | Imports and Types, those associated with "module" `T` of `WinAPI` |
| `/_Modules/T/Imports` | Imports, as single `public static unsafe partial class`, but can be multiple `.cs`/`.tt` files |
| `/_Modules/T/Enums` | Every "Common" `enum` types of "module" `T` of `WinAPI` |
| `/_Modules/T/Handles` | Every "Common" `struct` types of "module" `T` of `WinAPI` + `T4 (.tt)` templates-generators, that used as Handles |
| `/_Modules/T/Structs` | Every "Common" `struct` types of "module" `T` of `WinAPI` + `T4 (.tt)` templates-generators |
| `/_Modules/T/Structs/Large` | Only `struct` types, those sizeof(`T`) `>` 64 |
| `/_Modules/T/Structs/Primitives` | Only `struct` types, those sizeof(`T`) `<=` 8 |
| `/_Modules/T/Structs/Small` | Only `struct` types, those sizeof(`T`) `<=` 64, but `>` 8 |