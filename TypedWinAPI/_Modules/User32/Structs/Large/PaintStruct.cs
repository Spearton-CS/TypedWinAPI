using TypedWinAPI.GDI32;

namespace TypedWinAPI.User32;

partial struct PaintStruct
{
    public PaintStruct(
        DeviceContextHandle deviceContext,
        Bool32 erase,
        Rectangle32 paintRectangle,
        Bool32 restore,
        Bool32 incrementalUpdate)
    {
        DeviceContext = deviceContext;
        Erase = erase;
        PaintRectangle = paintRectangle;
        Restore = restore;
        IncrementalUpdate = incrementalUpdate;
    }
}