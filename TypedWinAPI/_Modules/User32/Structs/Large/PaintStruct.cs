namespace TypedWinAPI.User32;

partial struct PAINTSTRUCT
{
    public PAINTSTRUCT(Handle hdc, BOOL fErase, RECT rcPaint, BOOL fRestore, BOOL fIncUpdate)
    {
        this.hdc = hdc;
        this.fErase = fErase;
        this.rcPaint = rcPaint;
        this.fRestore = fRestore;
        this.fIncUpdate = fIncUpdate;
    }
}