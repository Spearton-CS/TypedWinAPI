# Parameter and Memory rules.

---

# Ref-parameters map

- ## Can be `null` -> `T*`
- ## Can't be `null`, mutable, init by caller -> `ref T`
- ## Can't be `null`, mutable, init by callee -> `out T`
- ## Can't be `null`, immutable, init by caller -> `in T`

---

# Struct group map

- ## sizeof(`T`) `<=` 8 -> Primitive
- ## 8 `<` sizeof(`T`) `<=` 64 -> Small
- ## 64 `<` sizeof(`T`) -> Large

---

# Struct mutability map

- ## sizeof(`T`) `<=` 16 -> Read-Only
- ## `T` is init only by callee side -> Read-Only
- ## `T` is immutable by contract -> Read-Only