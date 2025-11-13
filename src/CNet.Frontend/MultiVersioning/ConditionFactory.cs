using System;

namespace CNet.Frontend.MultiVersioning;

public static class ConditionFactory
{
    public static Func<bool> PtrWidthAtLeast(int bits)
        => () => CNet.Runtime.Target.PointerBits >= bits;

    // For tests: injectable provider to exercise both branches regardless of host bitness.
    public static Func<bool> PtrWidthAtLeast(int bits, Func<int> pointerBitsProvider)
        => () => pointerBitsProvider() >= bits;
}

