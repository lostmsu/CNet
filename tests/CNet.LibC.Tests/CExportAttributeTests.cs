using System;
using System.Linq;
using System.Reflection;
using Xunit;

namespace CNet.LibC.Tests;

public class CExportAttributeTests
{
    [Fact]
    public void Attribute_Ctor_SetsProperties()
    {
        var attr = new CNet.LibC.CExportAttribute("memcpy", "string.h");
        Assert.Equal("memcpy", attr.Name);
        Assert.Equal("string.h", attr.Header);
    }

    [Fact]
    public void Attribute_IsApplied_ToFunctions()
    {
        var method = typeof(CNet.LibC.String.Lib).GetMethod("memcpy", BindingFlags.Public | BindingFlags.Static);
        Assert.NotNull(method);
        var attr = method!.GetCustomAttributes(typeof(CNet.LibC.CExportAttribute), false).Cast<CNet.LibC.CExportAttribute>().FirstOrDefault();
        Assert.NotNull(attr);
        Assert.Equal("memcpy", attr!.Name);
        Assert.Equal("string.h", attr.Header);
    }
}

