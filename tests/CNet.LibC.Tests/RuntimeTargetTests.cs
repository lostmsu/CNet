using System;
using Xunit;

namespace CNet.LibC.Tests;

public class RuntimeTargetTests
{
    [Fact]
    public void PointerBits_IsNative()
    {
        Assert.Equal(IntPtr.Size * 8, CNet.Runtime.Target.PointerBits);
    }

    [Fact]
    public void SizeMax_IsNative()
    {
        var sm = CNet.Runtime.Target.SizeMax;
        if (IntPtr.Size == 8)
            Assert.Equal(new UIntPtr(ulong.MaxValue), sm);
        else
            Assert.Equal(new UIntPtr(uint.MaxValue), sm);
    }

    [Fact]
    public void TruncateToPointer_Works()
    {
        if (IntPtr.Size == 8)
        {
            Assert.Equal((nint)123, CNet.Runtime.Target.TruncateToPointer((nint)123));
            Assert.Equal((nuint)123, CNet.Runtime.Target.TruncateToPointer((nuint)123));
        }
        else
        {
            var bigL = unchecked((long)0xFFFF_FF80_FFFF_FF80);
            var bigUL = unchecked((ulong)0xFFFF_FF80_FFFF_FF80);
            Assert.Equal((nint)unchecked((int)0xFFFF_FF80), CNet.Runtime.Target.TruncateToPointer((nint)bigL));
            Assert.Equal((nuint)unchecked((uint)0xFFFF_FF80), CNet.Runtime.Target.TruncateToPointer((nuint)bigUL));
        }
    }
}
