using System;
using System.Globalization;

namespace CNet.LibC.StdLib;

public static unsafe class Lib
{
    // errno constants (subset)
    private const int ERANGE = 34;

    [CNet.LibC.CExport("abs", header: "stdlib.h")] public static int abs(int j) => j < 0 ? -j : j;
    [CNet.LibC.CExport("labs", header: "stdlib.h")] public static long labs(long j) => j < 0 ? -j : j;
    [CNet.LibC.CExport("llabs", header: "stdlib.h")] public static long llabs(long j) => j < 0 ? -j : j;

    // rand/srand (ANSI compatible LCG)
    public const int RAND_MAX = 0x7fff;
    private static uint _randState = 1;

    [CNet.LibC.CExport("srand", header: "stdlib.h")]
    public static void srand(uint seed) => _randState = seed != 0 ? seed : 1u;

    [CNet.LibC.CExport("rand", header: "stdlib.h")]
    public static int rand()
    {
        _randState = 1103515245u * _randState + 12345u;
        return (int)((_randState >> 16) & (uint)RAND_MAX);
    }

    [CNet.LibC.CExport("atoi", header: "stdlib.h")]
    public static int atoi(byte* s) => (int)strtol(s, null, 10);

    [CNet.LibC.CExport("atol", header: "stdlib.h")]
    public static long atol(byte* s) => strtol(s, null, 10);

    [CNet.LibC.CExport("atoll", header: "stdlib.h")]
    public static long atoll(byte* s) => strtoll(s, null, 10);

    [CNet.LibC.CExport("strtol", header: "stdlib.h")]
    public static long strtol(byte* nptr, byte** endptr, int @base)
        => (long)ParseInteger(nptr, endptr, @base, signedResult: true, 64);

    [CNet.LibC.CExport("strtoul", header: "stdlib.h")]
    public static ulong strtoul(byte* nptr, byte** endptr, int @base)
        => (ulong)ParseInteger(nptr, endptr, @base, signedResult: false, 64);

    [CNet.LibC.CExport("strtoll", header: "stdlib.h")]
    public static long strtoll(byte* nptr, byte** endptr, int @base)
        => (long)ParseInteger(nptr, endptr, @base, signedResult: true, 64);

    [CNet.LibC.CExport("strtoull", header: "stdlib.h")]
    public static ulong strtoull(byte* nptr, byte** endptr, int @base)
        => (ulong)ParseInteger(nptr, endptr, @base, signedResult: false, 64);

    private static ulong ParseInteger(byte* s, byte** endptr, int @base, bool signedResult, int bits)
    {
        // Skip leading whitespace
        nuint i = 0;
        while (IsSpace(s[i])) i++;

        bool neg = false;
        if (s[i] == (byte)'+') { i++; }
        else if (s[i] == (byte)'-') { neg = true; i++; }

        // Base detection
        if (@base == 0)
        {
            if (s[i] == (byte)'0')
            {
                if (ToLower(s[i + 1]) == (byte)'x') { @base = 16; i += 2; }
                else { @base = 8; i += 1; }
            }
            else @base = 10;
        }
        else if (@base == 16)
        {
            if (s[i] == (byte)'0' && ToLower(s[i + 1]) == (byte)'x') i += 2;
        }

        if (@base < 2 || @base > 36) @base = 10;

        ulong acc = 0;
        nuint start = i;
        bool any = false;
        bool overflow = false;

        ulong max = signedResult
            ? (neg ? (ulong)long.MaxValue + 1UL : (ulong)long.MaxValue)
            : ulong.MaxValue;

        while (true)
        {
            int d = DigitVal(s[i]);
            if (d < 0 || d >= @base) break;
            any = true;

            // Check overflow before multiply/add: acc*base + d
            if (acc > (max - (uint)d) / (uint)@base)
            {
                overflow = true;
                // consume remaining valid digits for endptr
                i++;
                while (true)
                {
                    int d2 = DigitVal(s[i]);
                    if (d2 < 0 || d2 >= @base) break;
                    i++;
                }
                break;
            }

            acc = acc * (uint)@base + (uint)d;
            i++;
        }

        if (!any)
        {
            if (endptr != null) *endptr = (byte*)s + (nint)(start);
            return 0;
        }

        if (endptr != null) *endptr = (byte*)s + (nint)i;

        if (overflow)
        {
            CNet.LibC.Errno.Lib.errno = ERANGE;
            if (signedResult)
            {
                if (neg) return unchecked((ulong)long.MinValue);
                else return (ulong)long.MaxValue;
            }
            else
            {
                return ulong.MaxValue;
            }
        }

        if (signedResult)
        {
            long val = (long)acc;
            if (neg) val = -val;
            return (ulong)val;
        }
        else
        {
            return acc;
        }
    }

    private static bool IsSpace(byte c)
        => c == (byte)' ' || c == 9 || c == 10 || c == 13 || c == 11 || c == 12;

    private static byte ToLower(byte c)
        => (c >= (byte)'A' && c <= (byte)'Z') ? (byte)(c - (byte)'A' + (byte)'a') : c;

    private static int DigitVal(byte c)
    {
        if (c >= (byte)'0' && c <= (byte)'9') return c - (byte)'0';
        if (c >= (byte)'a' && c <= (byte)'z') return c - (byte)'a' + 10;
        if (c >= (byte)'A' && c <= (byte)'Z') return c - (byte)'A' + 10;
        return -1;
    }
}
