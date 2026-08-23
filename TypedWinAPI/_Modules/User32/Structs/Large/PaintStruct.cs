namespace TypedWinAPI.User32;

partial struct PaintStruct
{
    public PaintStruct(Handle hdc, Bool32 fErase, Rectangle32 rcPaint, Bool32 fRestore, Bool32 fIncUpdate)
    {
        this.hdc = hdc;
        this.fErase = fErase;
        this.rcPaint = rcPaint;
        this.fRestore = fRestore;
        this.fIncUpdate = fIncUpdate;
    }
}