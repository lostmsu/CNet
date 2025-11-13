using System;

namespace CNet.LibC.Errno;

public static class Lib
{
    [ThreadStatic]
    [CNet.LibC.CExport("errno", header: "errno.h")]
    public static int errno;
}

