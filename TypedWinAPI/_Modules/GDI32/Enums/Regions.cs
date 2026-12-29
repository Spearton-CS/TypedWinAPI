namespace TypedWinAPI.GDI32;

/// <summary>
/// Groups magic consts (WinAPI: RGN_*).
/// </summary>
public enum RegionCombineMode : int
{
    /// <summary> WinAPI: RGN_AND </summary>
    And = 1,
    /// <summary> WinAPI: RGN_OR </summary>
    Or = 2,
    /// <summary> WinAPI: RGN_XOR </summary>
    Xor = 3,
    /// <summary> WinAPI: RGN_DIFF </summary>
    Difference = 4,
    /// <summary> WinAPI: RGN_COPY </summary>
    Copy = 5
}

/// <summary>
/// Groups magic consts (WinAPI: region complexity return values).
/// </summary>
public enum RegionType : int
{
    /// <summary> Operation failed. WinAPI: ERROR </summary>
    Error = 0,
    /// <summary> Region is empty. WinAPI: NULLREGION </summary>
    Null = 1,
    /// <summary> Region is a single rectangle. WinAPI: SIMPLEREGION </summary>
    Simple = 2,
    /// <summary> Region is more than one rectangle. WinAPI: COMPLEXREGION </summary>
    Complex = 3
}