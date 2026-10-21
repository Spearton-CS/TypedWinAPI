namespace TypedWinAPI.GDIPlus;

/// <summary> Specifies how to trim characters from a string that does not completely fit into a layout shape. </summary>
public enum StringTrimming : int
{
    None = 0,
    Character = 1,
    Word = 2,
    EllipsisCharacter = 3,
    EllipsisWord = 4,
    EllipsisPath = 5
}
