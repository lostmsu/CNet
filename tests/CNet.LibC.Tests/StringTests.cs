using System;
using System.Runtime.InteropServices;
using Xunit;

namespace CNet.LibC.Tests;

public unsafe class StringTests
{
    [Fact]
    public void Memset_WritesBytes()
    {
        byte[] buffer = new byte[16];
        fixed (byte* p = buffer)
        {
            CNet.LibC.String.Lib.memset(p, 0xAB, (nuint)buffer.Length);
        }
        Assert.All(buffer, b => Assert.Equal((byte)0xAB, b));
    }

    [Fact]
    public void Memcpy_CopiesBytes()
    {
        byte[] src = new byte[16];
        byte[] dst = new byte[16];
        for (int i = 0; i < src.Length; i++) src[i] = (byte)i;

        fixed (byte* ps = src)
        fixed (byte* pd = dst)
        {
            CNet.LibC.String.Lib.memcpy(pd, ps, (nuint)src.Length);
        }

        Assert.Equal(src, dst);
    }

    [Fact]
    public void Memmove_HandlesOverlapForward()
    {
        byte[] buf = new byte[8];
        for (int i = 0; i < buf.Length; i++) buf[i] = (byte)i;

        fixed (byte* p = buf)
        {
            CNet.LibC.String.Lib.memmove(p + 2, p, 6);
        }

        Assert.Equal(new byte[] { 0, 1, 0, 1, 2, 3, 4, 5 }, buf);
    }

    [Fact]
    public void Memcmp_Compares()
    {
        byte[] a = { 1, 2, 3 };
        byte[] b = { 1, 2, 4 };
        fixed (byte* pa = a)
        fixed (byte* pb = b)
        {
            Assert.Equal(0, CNet.LibC.String.Lib.memcmp(pa, pa, 3));
            Assert.Equal(-1, System.Math.Sign(CNet.LibC.String.Lib.memcmp(pa, pb, 3)));
            Assert.Equal(1, System.Math.Sign(CNet.LibC.String.Lib.memcmp(pb, pa, 3)));
        }
    }

    [Fact]
    public void Memmove_HandlesOverlapBackward()
    {
        byte[] buf = new byte[8];
        for (int i = 0; i < buf.Length; i++) buf[i] = (byte)i;

        fixed (byte* p = buf)
        {
            CNet.LibC.String.Lib.memmove(p, p + 2, 6);
        }

        Assert.Equal(new byte[] { 2, 3, 4, 5, 6, 7, 6, 7 }, buf);
    }

    [Fact]
    public void Strlen_Strcmp_Strncmp()
    {
        fixed (byte* a = System.Text.Encoding.ASCII.GetBytes("abc\0"))
        fixed (byte* b = System.Text.Encoding.ASCII.GetBytes("abd\0"))
        fixed (byte* c = System.Text.Encoding.ASCII.GetBytes("ab\0"))
        {
            Assert.Equal((nuint)3, CNet.LibC.String.Lib.strlen(a));
            Assert.Equal(-1, CNet.LibC.String.Lib.strcmp(a, b));
            Assert.Equal(0, CNet.LibC.String.Lib.strcmp(a, a));
            Assert.Equal(0, CNet.LibC.String.Lib.strncmp(a, b, 2));
            Assert.Equal(1, CNet.LibC.String.Lib.strcmp(a, c));
        }
        // strncmp branches: mismatch before zero, zero encountered within n, and n == 0
        fixed (byte* x = System.Text.Encoding.ASCII.GetBytes("abc\0"))
        fixed (byte* y = System.Text.Encoding.ASCII.GetBytes("abd\0"))
        fixed (byte* s1 = System.Text.Encoding.ASCII.GetBytes("ab\0"))
        fixed (byte* s2 = System.Text.Encoding.ASCII.GetBytes("ab\0"))
        {
            Assert.Equal(-1, CNet.LibC.String.Lib.strncmp(x, y, 3));
            Assert.Equal(0, CNet.LibC.String.Lib.strncmp(s1, s2, 5));
            Assert.Equal(0, CNet.LibC.String.Lib.strncmp(x, y, 0));
            Assert.Equal(1, CNet.LibC.String.Lib.strncmp(y, x, 3));
        }
    }

    [Fact]
    public void Strcpy_Strncpy()
    {
        byte[] dest = new byte[8];
        fixed (byte* pd = dest)
        fixed (byte* src = System.Text.Encoding.ASCII.GetBytes("hi\0"))
        {
            CNet.LibC.String.Lib.strcpy(pd, src);
            Assert.Equal(new byte[] { (byte)'h', (byte)'i', 0, 0, 0, 0, 0, 0 }, dest);
            CNet.LibC.String.Lib.strncpy(pd, src, 1);
            Assert.Equal((byte)'h', dest[0]);
            Assert.Equal((byte)'i', dest[1]);
            // Padding branch: n greater than strlen(src)
            for (int i = 0; i < dest.Length; i++) dest[i] = 0xCC;
            CNet.LibC.String.Lib.strncpy(pd, src, 4);
            Assert.Equal((byte)'h', dest[0]);
            Assert.Equal((byte)'i', dest[1]);
            Assert.Equal(0, dest[2]);
            Assert.Equal(0, dest[3]);
        }
        // Cover strchr termination branch immediately with empty string
        fixed (byte* empty = System.Text.Encoding.ASCII.GetBytes("\0"))
        {
            Assert.Equal((nuint)0, (nuint)(CNet.LibC.String.Lib.strchr(empty, 0) - empty));
            Assert.Equal((nint)0, (nint)CNet.LibC.String.Lib.strchr(empty, 'x'));
        }
    }

    [Fact]
    public void Strcat_Strncat()
    {
        byte[] dest = new byte[8];
        fixed (byte* pd = dest)
        {
            dest[0] = (byte)'a'; dest[1] = 0;
            fixed (byte* src = System.Text.Encoding.ASCII.GetBytes("bc\0"))
            {
                CNet.LibC.String.Lib.strcat(pd, src);
                Assert.Equal(new byte[] { (byte)'a', (byte)'b', (byte)'c', 0, 0, 0, 0, 0 }, dest);
                dest[1] = 0; dest[2] = dest[3] = 0;
                CNet.LibC.String.Lib.strncat(pd, src, 1);
                Assert.Equal(new byte[] { (byte)'a', (byte)'b', 0, 0, 0, 0, 0, 0 }, dest);
                // src empty, nothing appended; branch where loop breaks immediately
                fixed (byte* empty = System.Text.Encoding.ASCII.GetBytes("\0"))
                {
                    dest[0] = (byte)'x'; dest[1] = 0; for (int i = 2; i < dest.Length; i++) dest[i] = 0xEE;
                    CNet.LibC.String.Lib.strcat(pd, empty);
                    Assert.Equal(new byte[] { (byte)'x', 0, 0xEE, 0xEE, 0xEE, 0xEE, 0xEE, 0xEE }, dest);
                }
            }
        }
    }

    [Fact]
    public void Strchr_Strrchr_Strstr_Memchr()
    {
        fixed (byte* s = System.Text.Encoding.ASCII.GetBytes("ababa\0"))
        fixed (byte* needle = System.Text.Encoding.ASCII.GetBytes("bab\0"))
        {
            Assert.Equal((nuint)1, (nuint)(CNet.LibC.String.Lib.strchr(s, 'b') - s));
            Assert.Equal((nuint)3, (nuint)(CNet.LibC.String.Lib.strrchr(s, 'b') - s));
            Assert.Equal((nuint)1, (nuint)(CNet.LibC.String.Lib.strstr(s, needle) - s));
            // Empty needle returns haystack
            Assert.Equal((nuint)0, (nuint)(CNet.LibC.String.Lib.strstr(s, s + 5) - s));
            Assert.Equal((nuint)0, (nuint)((byte*)CNet.LibC.String.Lib.memchr(s, 'a', 3) - s));
            Assert.Equal((nint)0, (nint)CNet.LibC.String.Lib.memchr(s, 'z', 5));
            // strchr/strrchr with c == 0 returns terminator
            Assert.Equal((nuint)5, (nuint)(CNet.LibC.String.Lib.strchr(s, 0) - s));
            Assert.Equal((nuint)5, (nuint)(CNet.LibC.String.Lib.strrchr(s, 0) - s));
            // strchr/strrchr not found returns null
            Assert.Equal((nint)0, (nint)CNet.LibC.String.Lib.strchr(s, 'z'));
            Assert.Equal((nint)0, (nint)CNet.LibC.String.Lib.strrchr(s, 'z'));
            // strstr not found returns null
            fixed (byte* n2 = System.Text.Encoding.ASCII.GetBytes("zzz\0"))
            {
                Assert.Equal((nint)0, (nint)CNet.LibC.String.Lib.strstr(s, n2));
            }
            // partial prefix match that fails inside the block to cover inner path
            fixed (byte* n3 = System.Text.Encoding.ASCII.GetBytes("abaa\0"))
            {
                Assert.Equal((nint)0, (nint)CNet.LibC.String.Lib.strstr(s, n3));
            }
        }
    }

    [Fact]
    public void Strchr_BranchFineGrained()
    {
        // Ensure both branches of s[i]==0 and ternary are covered distinctly
        fixed (byte* s1 = System.Text.Encoding.ASCII.GetBytes("a\0"))
        {
            // false path of (s[i]==0) at i=0, then true at i=1 with c!='\0'
            Assert.Equal((nint)0, (nint)CNet.LibC.String.Lib.strchr(s1, 'b'));
        }
        fixed (byte* s2 = System.Text.Encoding.ASCII.GetBytes("a\0"))
        {
            // true path of ternary with c=='\0'
            var p = CNet.LibC.String.Lib.strchr(s2, 0);
            Assert.Equal((nuint)1, (nuint)(p - s2));
        }
    }

    [Fact]
    public void Memcmp_CountZero_ReturnsZero()
    {
        byte[] a = { 1, 2, 3 };
        byte[] b = { 9, 9, 9 };
        fixed (byte* pa = a)
        fixed (byte* pb = b)
        {
            Assert.Equal(0, CNet.LibC.String.Lib.memcmp(pa, pb, 0));
        }
    }

    [Fact]
    public void Memmove_EarlyReturn_Branches()
    {
        byte[] buf = new byte[4];
        for (int i = 0; i < buf.Length; i++) buf[i] = (byte)(i + 1);
        fixed (byte* p = buf)
        {
            // count == 0
            CNet.LibC.String.Lib.memmove(p + 1, p, 0);
            // dest == src
            CNet.LibC.String.Lib.memmove(p, p, 2);
        }
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, buf);
    }
}

