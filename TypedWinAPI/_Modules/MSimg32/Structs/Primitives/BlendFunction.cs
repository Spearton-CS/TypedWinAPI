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
        BlendOp = 0; // AC_SRC_OVER
        BlendFlags = 0;
        SourceConstantAlpha = constantAlpha;
        AlphaFormat = usePerPixelAlpha ? (byte)1 : (byte)0;
    }
    public BLENDFUNCTION(byte blendOp, byte blendFlags, byte sourceConstantAlpha, byte alphaFormat)
    {
        BlendOp = blendOp;
        BlendFlags = blendFlags;
        SourceConstantAlpha = sourceConstantAlpha;
        AlphaFormat = alphaFormat;
    }
}