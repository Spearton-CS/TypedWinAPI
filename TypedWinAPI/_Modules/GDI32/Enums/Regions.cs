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

public enum RegionType : int
{
    ERROR = 0,         // Operation failed
    NULLREGION = 1,    // Region is empty
    SIMPLEREGION = 2,  // Region is a single rectangle
    COMPLEXREGION = 3  // Region is more than one rectangle
}