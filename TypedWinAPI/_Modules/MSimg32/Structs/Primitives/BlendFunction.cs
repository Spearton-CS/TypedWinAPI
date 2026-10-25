using System.Runtime.CompilerServices;

namespace TypedWinAPI.MSimg32;

[SkipLocalsInit]
partial struct BLENDFUNCTION
{
    public BLENDFUNCTION() => UnsignedRaw = 0;
    public BLENDFUNCTION(uint unsig) => UnsignedRaw = unsig;
    public BLENDFUNCTION(int sig) => SignedRaw = sig;
    public BLENDFUNCTION(byte constantAlpha, bool usePerPixelAlpha)
    {
        BlendOp = BlendOp.SourceOver;
        BlendFlags = 0;
        SourceConstantAlpha = constantAlpha;
        AlphaFormat = usePerPixelAlpha ? AlphaFormat.SourceAlpha: AlphaFormat.None;
    }
    public BLENDFUNCTION(BlendOp blendOp, byte blendFlags, byte sourceConstantAlpha, AlphaFormat alphaFormat)
    {
        BlendOp = blendOp;
        BlendFlags = blendFlags;
        SourceConstantAlpha = sourceConstantAlpha;
        AlphaFormat = alphaFormat;
    }
}