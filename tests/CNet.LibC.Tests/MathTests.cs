using System;
using Xunit;

namespace CNet.LibC.Tests;

public unsafe class MathTests
{
    [Fact]
    public void BasicOps()
    {
        Assert.Equal(3.0, CNet.LibC.Math.Lib.fabs(-3.0));
        Assert.Equal(3.0, CNet.LibC.Math.Lib.floor(3.7));
        Assert.Equal(4.0, CNet.LibC.Math.Lib.ceil(3.1));
        Assert.Equal(3.0, CNet.LibC.Math.Lib.trunc(3.9));
        Assert.Equal(4.0, CNet.LibC.Math.Lib.round(3.5));
        Assert.Equal(9.0, CNet.LibC.Math.Lib.sqrt(81.0));
    }

    [Fact]
    public void Transcendentals()
    {
        Assert.Equal(8.0, CNet.LibC.Math.Lib.cbrt(512.0), 12);
        Assert.Equal(9.0, CNet.LibC.Math.Lib.pow(3.0, 2.0));
        Assert.Equal(1.0, CNet.LibC.Math.Lib.exp(0.0));
        Assert.Equal(0.0, CNet.LibC.Math.Lib.log(1.0));
        Assert.Equal(2.0, CNet.LibC.Math.Lib.log10(100.0));
        Assert.Equal(0.0, CNet.LibC.Math.Lib.sin(0.0), 12);
        Assert.Equal(1.0, CNet.LibC.Math.Lib.cos(0.0), 12);
        Assert.Equal(0.0, CNet.LibC.Math.Lib.tan(0.0), 12);
        Assert.Equal(0.0, CNet.LibC.Math.Lib.asin(0.0), 12);
        Assert.Equal(System.Math.PI / 2, CNet.LibC.Math.Lib.acos(0.0), 12);
        Assert.Equal(0.0, CNet.LibC.Math.Lib.atan(0.0), 12);
        Assert.Equal(System.Math.PI, CNet.LibC.Math.Lib.atan2(0.0, -1.0), 12);
        Assert.Equal(0.0, CNet.LibC.Math.Lib.sinh(0.0), 12);
        Assert.Equal(1.0, CNet.LibC.Math.Lib.cosh(0.0), 12);
        Assert.Equal(0.0, CNet.LibC.Math.Lib.tanh(0.0), 12);
    }

    [Fact]
    public void Fmod_Modf()
    {
        Assert.Equal(1.5, CNet.LibC.Math.Lib.fmod(7.5, 2.0), 12);
        double ip;
        double frac = CNet.LibC.Math.Lib.modf(3.75, &ip);
        Assert.Equal(3.0, ip, 12);
        Assert.Equal(0.75, frac, 12);

        // Negative cbrt branch
        Assert.Equal(-2.0, CNet.LibC.Math.Lib.cbrt(-8.0), 12);
    }

    [Fact]
    public void CopySign_Remainder_Hypot()
    {
        Assert.Equal(-3.5, CNet.LibC.Math.Lib.copysign(3.5, -1.0), 12);
        Assert.Equal(3.5, CNet.LibC.Math.Lib.copysign(3.5, 1.0), 12);
        Assert.True(double.IsNaN(CNet.LibC.Math.Lib.remainder(double.NaN, 2.0)));
        Assert.Equal(double.PositiveInfinity, CNet.LibC.Math.Lib.hypot(double.PositiveInfinity, 1.0));
        Assert.Equal(5.0, CNet.LibC.Math.Lib.hypot(3.0, 4.0), 12);
        Assert.Equal(0.0, CNet.LibC.Math.Lib.hypot(0.0, 0.0), 12);
    }

    [Fact]
    public void Exp2_Log2_Ldexp_Frexp()
    {
        Assert.Equal(16.0, CNet.LibC.Math.Lib.exp2(4.0), 12);
        Assert.Equal(4.0, CNet.LibC.Math.Lib.log2(16.0), 12);
        Assert.Equal(32.0, CNet.LibC.Math.Lib.ldexp(2.0, 4), 12);
        int e;
        double m = CNet.LibC.Math.Lib.frexp(6.0, &e);
        // 6 = 0.75 * 2^3 per our definition (mantissa in [0.5,1))
        Assert.Equal(0.75, m, 12);
        Assert.Equal(3, e);
        m = CNet.LibC.Math.Lib.frexp(-6.0, &e);
        Assert.Equal(-0.75, m, 12);
        Assert.Equal(3, e);
        // Zero and special cases
        m = CNet.LibC.Math.Lib.frexp(0.0, &e);
        Assert.Equal(0.0, m, 12);
        Assert.Equal(0, e);
        m = CNet.LibC.Math.Lib.frexp(double.PositiveInfinity, &e);
        Assert.True(double.IsPositiveInfinity(m));
        Assert.Equal(0, e);
        m = CNet.LibC.Math.Lib.frexp(double.NaN, &e);
        Assert.True(double.IsNaN(m));
        Assert.Equal(0, e);
    }

    [Fact]
    public void Fma_And_Classify()
    {
        Assert.Equal(11.0, CNet.LibC.Math.Lib.fma(2.0, 5.0, 1.0), 12);
        Assert.Equal(1, CNet.LibC.Math.Lib.isnan(double.NaN));
        Assert.Equal(0, CNet.LibC.Math.Lib.isnan(1.0));
        Assert.Equal(1, CNet.LibC.Math.Lib.isinf(double.NegativeInfinity));
        Assert.Equal(0, CNet.LibC.Math.Lib.isinf(0.0));
        Assert.Equal(1, CNet.LibC.Math.Lib.isfinite(1.23));
        Assert.Equal(0, CNet.LibC.Math.Lib.isfinite(double.PositiveInfinity));
        Assert.Equal(0, CNet.LibC.Math.Lib.isfinite(double.NaN));
        // hypot NaN branch
        Assert.True(double.IsNaN(CNet.LibC.Math.Lib.hypot(double.NaN, 1.0)));
    }
}
