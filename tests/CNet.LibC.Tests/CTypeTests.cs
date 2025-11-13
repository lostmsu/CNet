using Xunit;

namespace CNet.LibC.Tests;

public class CTypeTests
{
    [Fact]
    public void AlphaDigitAlnum()
    {
        Assert.Equal(1, CNet.LibC.CType.Lib.isalpha('a'));
        Assert.Equal(1, CNet.LibC.CType.Lib.isalpha('Z'));
        Assert.Equal(0, CNet.LibC.CType.Lib.isalpha('1'));

        Assert.Equal(1, CNet.LibC.CType.Lib.isdigit('0'));
        Assert.Equal(0, CNet.LibC.CType.Lib.isdigit('a'));

        Assert.Equal(1, CNet.LibC.CType.Lib.isalnum('a'));
        Assert.Equal(1, CNet.LibC.CType.Lib.isalnum('5'));
        Assert.Equal(0, CNet.LibC.CType.Lib.isalnum('#'));
    }

    [Fact]
    public void SpaceUpperLower()
    {
        Assert.Equal(1, CNet.LibC.CType.Lib.isspace(' '));
        Assert.Equal(1, CNet.LibC.CType.Lib.isspace('\n'));
        Assert.Equal(0, CNet.LibC.CType.Lib.isspace('a'));

        Assert.Equal(1, CNet.LibC.CType.Lib.isupper('A'));
        Assert.Equal(0, CNet.LibC.CType.Lib.isupper('a'));
        Assert.Equal(1, CNet.LibC.CType.Lib.islower('z'));
        Assert.Equal(0, CNet.LibC.CType.Lib.islower('Z'));
    }

    [Fact]
    public void CntrlPunctPrintGraphXdigit()
    {
        Assert.Equal(1, CNet.LibC.CType.Lib.iscntrl(0x00));
        Assert.Equal(1, CNet.LibC.CType.Lib.iscntrl(0x1F));
        Assert.Equal(1, CNet.LibC.CType.Lib.iscntrl(0x7F));
        Assert.Equal(0, CNet.LibC.CType.Lib.iscntrl('A'));

        Assert.Equal(1, CNet.LibC.CType.Lib.isprint(' '));
        Assert.Equal(0, CNet.LibC.CType.Lib.isprint('\n'));
        Assert.Equal(1, CNet.LibC.CType.Lib.isgraph('!'));
        Assert.Equal(0, CNet.LibC.CType.Lib.isgraph(' '));

        Assert.Equal(1, CNet.LibC.CType.Lib.ispunct('!'));
        Assert.Equal(0, CNet.LibC.CType.Lib.ispunct('A'));
        Assert.Equal(0, CNet.LibC.CType.Lib.ispunct(' '));

        Assert.Equal(1, CNet.LibC.CType.Lib.isxdigit('a'));
        Assert.Equal(1, CNet.LibC.CType.Lib.isxdigit('F'));
        Assert.Equal(0, CNet.LibC.CType.Lib.isxdigit('g'));
    }

    [Fact]
    public void ToLowerUpper()
    {
        Assert.Equal('a', CNet.LibC.CType.Lib.tolower('A'));
        Assert.Equal('#', CNet.LibC.CType.Lib.tolower('#'));
        Assert.Equal('Z', CNet.LibC.CType.Lib.toupper('z'));
        Assert.Equal('#', CNet.LibC.CType.Lib.toupper('#'));
    }
}
