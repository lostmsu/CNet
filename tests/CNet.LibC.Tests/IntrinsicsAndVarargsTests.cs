using System;
using CNet.Frontend.Intrinsics;
using CNet.Frontend.MultiVersioning;
using Xunit;

namespace CNet.LibC.Tests;

public class IntrinsicsAndVarargsTests
{
    [Fact]
    public void DynamicIntrinsics_ReturnRuntimeValues()
    {
        Assert.Equal(IntPtr.Size * 8, DynamicIntrinsics.CNET_PTR_WIDTH());
        var sm = DynamicIntrinsics.SIZE_MAX();
        if (IntPtr.Size == 8) Assert.Equal(new UIntPtr(ulong.MaxValue), sm);
        else Assert.Equal(new UIntPtr(uint.MaxValue), sm);

        // Truncation helpers
        if (IntPtr.Size == 4)
        {
            var bigL = unchecked((long)0xDEAD_BEEF_DEAD_BEEF);
            var bigUL = unchecked((ulong)0xDEAD_BEEF_DEAD_BEEF);
            Assert.Equal((nint)unchecked((int)0xDEAD_BEEF), DynamicIntrinsics.TruncateToPointer((nint)bigL));
            Assert.Equal((nuint)unchecked((uint)0xDEAD_BEEF), DynamicIntrinsics.TruncateToPointer((nuint)bigUL));
        }
        else
        {
            Assert.Equal((nint)0x1234, DynamicIntrinsics.TruncateToPointer((nint)0x1234));
            Assert.Equal((nuint)0x1234u, DynamicIntrinsics.TruncateToPointer((nuint)0x1234u));
        }
    }

    [Fact]
    public void ConditionFactory_PtrWidthAtLeast_WithInjectedProvider()
    {
        var c1 = ConditionFactory.PtrWidthAtLeast(64, () => 64);
        var c2 = ConditionFactory.PtrWidthAtLeast(64, () => 32);
        Assert.True(c1());
        Assert.False(c2());

        // Default provider coverage
        Assert.True(ConditionFactory.PtrWidthAtLeast(8)());
        Assert.False(ConditionFactory.PtrWidthAtLeast(128)());
    }

    [Fact]
    public void VarArgs_SumInt32Prefix_Works()
    {
        int s1 = CNet.Backend.Emit.VarArgs.SumInt32Prefix(10, __arglist());
        int s2 = CNet.Backend.Emit.VarArgs.SumInt32Prefix(10, __arglist(1, 2, 3));
        Assert.Equal(10, s1);
        Assert.Equal(10, s2);
    }
}
