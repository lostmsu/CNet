using System;

namespace CNet.Backend.Emit;

public static class VarArgs
{
    // Example vararg consumer using ECMA-335 varargs (__arglist/ArgIterator).
    // Sums all additional integer arguments with a fixed prefix sum.
    public static int SumInt32Prefix(int prefix, __arglist)
    {
        // Placeholder: demonstrates ECMA vararg method declaration.
        // Consumption will be implemented in backend IL emit later.
        return prefix;
    }
}
