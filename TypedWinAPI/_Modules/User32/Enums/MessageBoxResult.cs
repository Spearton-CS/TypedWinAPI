namespace TypedWinAPI.User32;

public enum MessageBoxResult : int
{
    Ok = 1,
    Cancel = 2,
    Abort = 3,
    Retry = 4,
    Ignore = 5,
    Yes = 6,
    No = 7,
    Close = 8,
    Help = 9,
    TryAgain = 10,
    Continue = 11,
    Timeout = 32000 // IDTIMEOUT
}