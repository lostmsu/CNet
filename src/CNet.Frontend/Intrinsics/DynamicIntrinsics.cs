using CNet.Runtime;

namespace CNet.Frontend.Intrinsics;

public static class DynamicIntrinsics
{
    // Dynamic "macro" values at runtime
    public static int CNET_PTR_WIDTH() => Target.PointerBits;
    public static UIntPtr SIZE_MAX() => Target.SizeMax;
    public static nint TruncateToPointer(nint v) => Target.TruncateToPointer(v);
    public static nuint TruncateToPointer(nuint v) => Target.TruncateToPointer(v);
}
