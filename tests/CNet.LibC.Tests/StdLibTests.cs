using System;
using Xunit;

namespace CNet.LibC.Tests;

public unsafe class StdLibTests
{
    private static byte* CStr(string s) => (byte*)System.Runtime.InteropServices.Marshal.StringToHGlobalAnsi(s);

    [Fact]
    public void Abs_Variants()
    {
        Assert.Equal(5, CNet.LibC.StdLib.Lib.abs(5));
        Assert.Equal(5, CNet.LibC.StdLib.Lib.abs(-5));
        Assert.Equal(5, CNet.LibC.StdLib.Lib.labs(-5));
        Assert.Equal(7, CNet.LibC.StdLib.Lib.labs(7));
        Assert.Equal(5, CNet.LibC.StdLib.Lib.llabs(-5));
        Assert.Equal(9, CNet.LibC.StdLib.Lib.llabs(9));
    }

    [Fact]
    public void Rand_Srand_Deterministic()
    {
        CNet.LibC.StdLib.Lib.srand(123);
        int r1 = CNet.LibC.StdLib.Lib.rand();
        int r2 = CNet.LibC.StdLib.Lib.rand();
        CNet.LibC.StdLib.Lib.srand(123);
        Assert.Equal(r1, CNet.LibC.StdLib.Lib.rand());
        Assert.Equal(r2, CNet.LibC.StdLib.Lib.rand());
        Assert.InRange(r1, 0, CNet.LibC.StdLib.Lib.RAND_MAX);
        // seed==0 path resets to 1
        CNet.LibC.StdLib.Lib.srand(0);
        int a = CNet.LibC.StdLib.Lib.rand();
        CNet.LibC.StdLib.Lib.srand(1);
        int b = CNet.LibC.StdLib.Lib.rand();
        Assert.Equal(a, b);
    }

    [Fact]
    public void AtoX_Basic()
    {
        var p = CStr("  -42foo");
        try
        {
            Assert.Equal(-42, CNet.LibC.StdLib.Lib.atoi(p));
            Assert.Equal(-42, CNet.LibC.StdLib.Lib.atol(p));
            Assert.Equal(-42, CNet.LibC.StdLib.Lib.atoll(p));
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p); }
    }

    [Fact]
    public void Strtol_BaseDetection_Endptr()
    {
        CNet.LibC.Errno.Lib.errno = 0;
        var p = CStr("  -0x1fZ");
        byte* end = null;
        try
        {
            long v = CNet.LibC.StdLib.Lib.strtol(p, &end, 0);
            Assert.Equal(-31, v);
            Assert.NotEqual((nint)0, (nint)end);
            Assert.Equal((byte)'Z', *(end));
            Assert.Equal(0, CNet.LibC.Errno.Lib.errno);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p); }
    }

    [Fact]
    public void Strtol_NoDigits_EndptrAtStart()
    {
        var p = CStr("  +  ");
        byte* end = null;
        try
        {
            long v = CNet.LibC.StdLib.Lib.strtol(p, &end, 10);
            Assert.Equal(0, v);
            Assert.True(end == p + 3); // after spaces and '+' with no digits
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p); }
    }

    [Fact]
    public void Strtoul_And_SignedOverflow()
    {
        // unsigned parse
        var p1 = CStr("4294967295xyz");
        byte* end1 = null;
        try
        {
            ulong u = CNet.LibC.StdLib.Lib.strtoul(p1, &end1, 10);
            Assert.Equal(4294967295UL, u);
            Assert.Equal((byte)'x', *end1);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p1); }

        // signed overflow
        CNet.LibC.Errno.Lib.errno = 0;
        var p2 = CStr("9223372036854775808"); // long.MaxValue + 1
        try
        {
            long s = CNet.LibC.StdLib.Lib.strtol(p2, null, 10);
            Assert.Equal(long.MaxValue, s);
            Assert.Equal(34, CNet.LibC.Errno.Lib.errno);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p2); }

        // negative overflow
        CNet.LibC.Errno.Lib.errno = 0;
        var p3 = CStr("-9223372036854775809"); // long.MinValue - 1
        try
        {
            long s = CNet.LibC.StdLib.Lib.strtol(p3, null, 10);
            Assert.Equal(long.MinValue, s);
            Assert.Equal(34, CNet.LibC.Errno.Lib.errno);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p3); }
    }

    [Fact]
    public void Strtoll_Base16_NoPrefix()
    {
        var p = CStr("7f");
        try
        {
            long v = CNet.LibC.StdLib.Lib.strtoll(p, null, 16);
            Assert.Equal(127, v);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p); }
    }

    [Fact]
    public void Strtoull_Overflow_ReturnsMax()
    {
        CNet.LibC.Errno.Lib.errno = 0;
        var p = CStr("18446744073709551616"); // ulong.MaxValue + 1
        try
        {
            ulong u = CNet.LibC.StdLib.Lib.strtoull(p, null, 10);
            Assert.Equal(ulong.MaxValue, u);
            Assert.Equal(34, CNet.LibC.Errno.Lib.errno);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p); }
    }

    [Fact]
    public void Strtol_Base0_Octal_And_Decimal()
    {
        var p1 = CStr("077end");
        byte* e1 = null;
        try
        {
            long v1 = CNet.LibC.StdLib.Lib.strtol(p1, &e1, 0);
            Assert.Equal(63, v1);
            Assert.Equal((byte)'e', *e1);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p1); }

        var p2 = CStr("42");
        try
        {
            long v2 = CNet.LibC.StdLib.Lib.strtol(p2, null, 0);
            Assert.Equal(42, v2);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p2); }
    }

    [Fact]
    public void Strtol_Overflow_ConsumesRemainingDigits()
    {
        CNet.LibC.Errno.Lib.errno = 0;
        var p = CStr("9223372036854775808999x");
        byte* end = null;
        try
        {
            long v = CNet.LibC.StdLib.Lib.strtol(p, &end, 10);
            Assert.Equal(long.MaxValue, v);
            Assert.Equal(34, CNet.LibC.Errno.Lib.errno);
            Assert.Equal((byte)'x', *end);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p); }
    }

    [Fact]
    public void Strtol_Base16_SkipsPrefix()
    {
        var p = CStr("0x10");
        try
        {
            long v = CNet.LibC.StdLib.Lib.strtol(p, null, 16);
            Assert.Equal(16, v);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p); }
        var p2 = CStr("0X10");
        try
        {
            long v = CNet.LibC.StdLib.Lib.strtol(p2, null, 16);
            Assert.Equal(16, v);
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p2); }
    }

    [Fact]
    public void Strtol_InvalidBase_ClampedTo10()
    {
        var p1 = CStr("11");
        try
        {
            Assert.Equal(11, CNet.LibC.StdLib.Lib.strtol(p1, null, 1));
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p1); }

        var p2 = CStr("11");
        try
        {
            Assert.Equal(11, CNet.LibC.StdLib.Lib.strtol(p2, null, 37));
        }
        finally { System.Runtime.InteropServices.Marshal.FreeHGlobal((nint)p2); }
    }
}
