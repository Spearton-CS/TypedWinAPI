using System.Runtime.InteropServices;

namespace TypedWinAPI.GDIPlus;

unsafe partial class GDIPlus
{
    #region Clip

    [LibraryImport(DLL, EntryPoint = "GdipSetClipRectI")]
    public static partial int SetClippingRect(GraphicsHandle graphics, int x, int y, int w, int h, CombineMode combineMode);
    [LibraryImport(DLL, EntryPoint = "GdipSetClipRect")]
    public static partial int SetClippingRect(GraphicsHandle graphics, float x, float y, float w, float h, CombineMode combineMode);
    [LibraryImport(DLL, EntryPoint = "GdipResetClip")]
    public static partial int ResetClipping(GraphicsHandle graphics);

    #endregion

    #region Container

    [LibraryImport(DLL, EntryPoint = "GdipBeginContainer2")]
    public static partial Status BeginContainer(GraphicsHandle graphics, out GraphicsContainerState state);
    [LibraryImport(DLL, EntryPoint = "GdipBeginContainerI")]
    public static partial Status BeginContainer(GraphicsHandle graphics, in Rectangle32 dstRect, in Rectangle32 srcRect, Unit unit, out GraphicsContainerState state);
    [LibraryImport(DLL, EntryPoint = "GdipBeginContainer")]
    public static partial Status BeginContainer(GraphicsHandle graphics, in Rectangle32F dstRect, in Rectangle32F srcRect, Unit unit, out GraphicsContainerState state);

    [LibraryImport(DLL, EntryPoint = "GdipEndContainer")]
    public static partial Status EndContainer(GraphicsHandle graphics, GraphicsContainerState state);

    #endregion
}