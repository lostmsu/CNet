using System;

namespace CNet.LibC.Math;

public static unsafe class Lib
{
    [CNet.LibC.CExport("fabs", header: "math.h")] public static double fabs(double x) => System.Math.Abs(x);
    [CNet.LibC.CExport("floor", header: "math.h")] public static double floor(double x) => System.Math.Floor(x);
    [CNet.LibC.CExport("ceil", header: "math.h")] public static double ceil(double x) => System.Math.Ceiling(x);
    [CNet.LibC.CExport("trunc", header: "math.h")] public static double trunc(double x) => System.Math.Truncate(x);
    [CNet.LibC.CExport("round", header: "math.h")] public static double round(double x) => System.Math.Round(x);
    [CNet.LibC.CExport("sqrt", header: "math.h")] public static double sqrt(double x) => System.Math.Sqrt(x);

    [CNet.LibC.CExport("cbrt", header: "math.h")]
    public static double cbrt(double x)
        => x >= 0 ? System.Math.Pow(x, 1.0 / 3.0) : -System.Math.Pow(-x, 1.0 / 3.0);

    [CNet.LibC.CExport("pow", header: "math.h")] public static double pow(double x, double y) => System.Math.Pow(x, y);
    [CNet.LibC.CExport("exp", header: "math.h")] public static double exp(double x) => System.Math.Exp(x);
    [CNet.LibC.CExport("log", header: "math.h")] public static double log(double x) => System.Math.Log(x);
    [CNet.LibC.CExport("log10", header: "math.h")] public static double log10(double x) => System.Math.Log10(x);

    [CNet.LibC.CExport("sin", header: "math.h")] public static double sin(double x) => System.Math.Sin(x);
    [CNet.LibC.CExport("cos", header: "math.h")] public static double cos(double x) => System.Math.Cos(x);
    [CNet.LibC.CExport("tan", header: "math.h")] public static double tan(double x) => System.Math.Tan(x);
    [CNet.LibC.CExport("asin", header: "math.h")] public static double asin(double x) => System.Math.Asin(x);
    [CNet.LibC.CExport("acos", header: "math.h")] public static double acos(double x) => System.Math.Acos(x);
    [CNet.LibC.CExport("atan", header: "math.h")] public static double atan(double x) => System.Math.Atan(x);
    [CNet.LibC.CExport("atan2", header: "math.h")] public static double atan2(double y, double x) => System.Math.Atan2(y, x);

    [CNet.LibC.CExport("sinh", header: "math.h")] public static double sinh(double x) => System.Math.Sinh(x);
    [CNet.LibC.CExport("cosh", header: "math.h")] public static double cosh(double x) => System.Math.Cosh(x);
    [CNet.LibC.CExport("tanh", header: "math.h")] public static double tanh(double x) => System.Math.Tanh(x);

    [CNet.LibC.CExport("fmod", header: "math.h")]
    public static double fmod(double x, double y)
    {
        // C fmod: x - trunc(x/y)*y
        double q = System.Math.Truncate(x / y);
        return x - q * y;
    }

    [CNet.LibC.CExport("modf", header: "math.h")]
    public static double modf(double x, double* iptr)
    {
        double i = System.Math.Truncate(x);
        if (iptr != null) *iptr = i;
        return x - i;
    }

    [CNet.LibC.CExport("copysign", header: "math.h")]
    public static double copysign(double x, double y)
    {
        long xi = BitConverter.DoubleToInt64Bits(x);
        long yi = BitConverter.DoubleToInt64Bits(y);
        // Clear sign bit of x, set sign bit from y
        xi &= 0x7FFF_FFFF_FFFF_FFFFL;
        xi |= (yi & unchecked((long)0x8000_0000_0000_0000UL));
        return BitConverter.Int64BitsToDouble(xi);
    }

    [CNet.LibC.CExport("remainder", header: "math.h")]
    public static double remainder(double x, double y)
        => System.Math.IEEERemainder(x, y);

    [CNet.LibC.CExport("hypot", header: "math.h")]
    public static double hypot(double x, double y)
    {
        // Stable hypot computation
        double ax = System.Math.Abs(x);
        double ay = System.Math.Abs(y);
        if (double.IsInfinity(ax) || double.IsInfinity(ay)) return double.PositiveInfinity;
        if (double.IsNaN(ax) || double.IsNaN(ay)) return double.NaN;
        if (ax < ay) { var t = ax; ax = ay; ay = t; }
        if (ax == 0.0) return 0.0;
        double r = ay / ax;
        return ax * System.Math.Sqrt(1.0 + r * r);
    }

    [CNet.LibC.CExport("exp2", header: "math.h")] public static double exp2(double x) => System.Math.Pow(2.0, x);
    [CNet.LibC.CExport("log2", header: "math.h")] public static double log2(double x) => System.Math.Log(x, 2.0);

    [CNet.LibC.CExport("ldexp", header: "math.h")]
    public static double ldexp(double x, int exp)
        => x * System.Math.Pow(2.0, exp);

    [CNet.LibC.CExport("frexp", header: "math.h")]
    public static double frexp(double x, int* exp)
    {
        if (x == 0.0 || double.IsNaN(x) || double.IsInfinity(x))
        {
            if (exp != null) *exp = 0;
            return x; // For 0, returns 0 with exp 0; for NaN/Inf returns same x per common practice
        }
        long bits = BitConverter.DoubleToInt64Bits(x);
        bool neg = (bits & unchecked((long)0x8000_0000_0000_0000UL)) != 0;
        int e = (int)((bits >> 52) & 0x7FF);
        long frac = bits & 0x000F_FFFF_FFFF_FFFFL;
        // Normalize: x = (-1)^s * (1.fraction) * 2^(e-1023)
        int expVal = e - 1022; // we want mantissa in [0.5,1), so use 2^(e-1022) and divide mantissa by 2
        // Build mantissa m = (1.fraction)/2 -> [0.5,1)
        long mantBits = (frac | (1L << 52));
        double m = mantBits / (double)(1L << 53);
        if (neg) m = -m;
        if (exp != null) *exp = expVal;
        return m;
    }

    [CNet.LibC.CExport("fma", header: "math.h")]
    public static double fma(double x, double y, double z)
        => x * y + z; // Non-fused fallback

    [CNet.LibC.CExport("isnan", header: "math.h")] public static int isnan(double x) => double.IsNaN(x) ? 1 : 0;
    [CNet.LibC.CExport("isinf", header: "math.h")] public static int isinf(double x) => double.IsInfinity(x) ? 1 : 0;
    [CNet.LibC.CExport("isfinite", header: "math.h")] public static int isfinite(double x) => (!double.IsNaN(x) && !double.IsInfinity(x)) ? 1 : 0;
}
