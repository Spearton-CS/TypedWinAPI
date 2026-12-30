using System.Runtime.CompilerServices;

namespace TypedWinAPI.MSimg32;

[SkipLocalsInit]
partial struct BlendFunction
{
    public BlendFunction() => UnsignedRaw = 0;
    public BlendFunction(uint unsig) => UnsignedRaw = unsig;
    public BlendFunction(int sig) => SignedRaw = sig;
    public BlendFunction(byte constantAlpha, bool usePerPixelAlpha)
    {
        BlendOperation = BlendOperation.SourceOver;
        BlendFlags = 0;
        SourceConstantAlpha = constantAlpha;
        AlphaFormat = usePerPixelAlpha ? AlphaFormat.SourceAlpha: AlphaFormat.None;
    }
    public BlendFunction(BlendOperation blendOp, byte blendFlags, byte sourceConstantAlpha, AlphaFormat alphaFormat)
    {
        BlendOperation = blendOp;
        BlendFlags = blendFlags;
        SourceConstantAlpha = sourceConstantAlpha;
        AlphaFormat = alphaFormat;
    }
}