using System;

namespace CNet.Runtime;

public static class Target
{
    public static int PointerBits => IntPtr.Size * 8;

    public static UIntPtr SizeMax
    {
        get
        {
            unchecked
            {
                if (IntPtr.Size == 8)
                {
                    return new UIntPtr(ulong.MaxValue);
                }
                else
                {
                    return new UIntPtr(uint.MaxValue);
                }
            }
        }
    }

    public static nint TruncateToPointer(nint value)
    {
        if (IntPtr.Size == 8) return value;
        unchecked { return (nint)(int)value; }
    }

    public static nuint TruncateToPointer(nuint value)
    {
        if (IntPtr.Size == 8) return value;
        unchecked { return (nuint)(uint)value; }
    }
}

