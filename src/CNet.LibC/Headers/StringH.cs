using System;
using System.Runtime.CompilerServices;

namespace CNet.LibC.String;

public static unsafe class Lib
{
    [CNet.LibC.CExport("memcpy", header: "string.h")]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void* memcpy(void* dest, void* src, nuint count)
    {
        Buffer.MemoryCopy(src, dest, count, count);
        return dest;
    }

    [CNet.LibC.CExport("memmove", header: "string.h")]
    public static void* memmove(void* dest, void* src, nuint count)
    {
        if (dest == src || count == 0)
            return dest;

        var d = (byte*)dest;
        var s = (byte*)src;
        if (d < s)
        {
            for (nuint i = 0; i < count; i++)
                d[i] = s[i];
        }
        else
        {
            for (nuint i = count; i != 0; i--)
                d[i - 1] = s[i - 1];
        }
        return dest;
    }

    [CNet.LibC.CExport("memcmp", header: "string.h")]
    public static int memcmp(void* lhs, void* rhs, nuint count)
    {
        var a = (byte*)lhs;
        var b = (byte*)rhs;
        for (nuint i = 0; i < count; i++)
        {
            int diff = a[i] - b[i];
            if (diff != 0)
                return diff < 0 ? -1 : 1;
        }
        return 0;
    }

    [CNet.LibC.CExport("memset", header: "string.h")]
    public static void* memset(void* dest, int c, nuint count)
    {
        var d = (byte*)dest;
        byte val = (byte)(c & 0xFF);
        for (nuint i = 0; i < count; i++)
            d[i] = val;
        return dest;
    }

    [CNet.LibC.CExport("strlen", header: "string.h")]
    public static nuint strlen(byte* s)
    {
        nuint i = 0;
        while (s[i] != 0) i++;
        return i;
    }

    [CNet.LibC.CExport("strcmp", header: "string.h")]
    public static int strcmp(byte* a, byte* b)
    {
        for (nuint i = 0; ; i++)
        {
            int da = a[i];
            int db = b[i];
            if (da != db) return da < db ? -1 : 1;
            if (da == 0) return 0;
        }
    }

    [CNet.LibC.CExport("strncmp", header: "string.h")]
    public static int strncmp(byte* a, byte* b, nuint n)
    {
        for (nuint i = 0; i < n; i++)
        {
            int da = a[i];
            int db = b[i];
            if (da != db) return da < db ? -1 : 1;
            if (da == 0) return 0;
        }
        return 0;
    }

    [CNet.LibC.CExport("strcpy", header: "string.h")]
    public static byte* strcpy(byte* dest, byte* src)
    {
        var d = dest;
        for (nuint i = 0; ; i++)
        {
            d[i] = src[i];
            if (src[i] == 0) break;
        }
        return dest;
    }

    [CNet.LibC.CExport("strncpy", header: "string.h")]
    public static byte* strncpy(byte* dest, byte* src, nuint n)
    {
        nuint i = 0;
        for (; i < n && src[i] != 0; i++) dest[i] = src[i];
        for (; i < n; i++) dest[i] = 0;
        return dest;
    }

    [CNet.LibC.CExport("strcat", header: "string.h")]
    public static byte* strcat(byte* dest, byte* src)
    {
        nuint i = strlen(dest);
        nuint j = 0;
        for (; ; j++)
        {
            dest[i + j] = src[j];
            if (src[j] == 0) break;
        }
        return dest;
    }

    [CNet.LibC.CExport("strncat", header: "string.h")]
    public static byte* strncat(byte* dest, byte* src, nuint n)
    {
        nuint i = strlen(dest);
        nuint j = 0;
        for (; j < n && src[j] != 0; j++) dest[i + j] = src[j];
        dest[i + j] = 0;
        return dest;
    }

    [CNet.LibC.CExport("strchr", header: "string.h")]
    public static byte* strchr(byte* s, int c)
    {
        byte ch = (byte)(c & 0xFF);
        if (ch == 0)
        {
            for (nuint i = 0; ; i++)
            {
                if (s[i] == 0) return s + i;
            }
        }
        else
        {
            for (nuint i = 0; ; i++)
            {
                if (s[i] == ch) return s + i;
                if (s[i] == 0) return (byte*)0;
            }
        }
    }

    [CNet.LibC.CExport("strrchr", header: "string.h")]
    public static byte* strrchr(byte* s, int c)
    {
        byte ch = (byte)(c & 0xFF);
        byte* last = (byte*)0;
        for (nuint i = 0; ; i++)
        {
            if (s[i] == ch) last = s + i;
            if (s[i] == 0) return ch == 0 ? s + i : last;
        }
    }

    [CNet.LibC.CExport("strstr", header: "string.h")]
    public static byte* strstr(byte* haystack, byte* needle)
    {
        if (needle[0] == 0) return haystack;
        for (nuint i = 0; haystack[i] != 0; i++)
        {
            if (haystack[i] == needle[0])
            {
                nuint j = 1;
                while (needle[j] != 0 && haystack[i + j] == needle[j]) j++;
                if (needle[j] == 0) return haystack + i;
            }
        }
        return (byte*)0;
    }

    [CNet.LibC.CExport("memchr", header: "string.h")]
    public static void* memchr(void* s, int c, nuint n)
    {
        var p = (byte*)s;
        byte ch = (byte)(c & 0xFF);
        for (nuint i = 0; i < n; i++)
            if (p[i] == ch) return p + i;
        return null;
    }
}
