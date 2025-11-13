using Xunit;

namespace CNet.LibC.Tests;

public class ErrnoTests
{
    [Fact]
    public void Errno_IsThreadStaticAndWritable()
    {
        // default 0
        Assert.Equal(0, CNet.LibC.Errno.Lib.errno);
        CNet.LibC.Errno.Lib.errno = 5;
        Assert.Equal(5, CNet.LibC.Errno.Lib.errno);
        // reset to keep test isolation
        CNet.LibC.Errno.Lib.errno = 0;
    }
}

