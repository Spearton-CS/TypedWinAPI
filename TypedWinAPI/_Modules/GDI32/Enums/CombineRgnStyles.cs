namespace TypedWinAPI.GDI32;

/// <summary> Specifies how two regions are combined (RGN_*). </summary>
public enum CombineRgnStyles : int
{
    And = 1,
    Or = 2,
    Xor = 3,
    Diff = 4,
    Copy = 5
}