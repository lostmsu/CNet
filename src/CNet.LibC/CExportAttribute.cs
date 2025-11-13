using System;

namespace CNet.LibC;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
public sealed class CExportAttribute : Attribute
{
    public string Name { get; }
    public string? Header { get; }

    public CExportAttribute(string name, string? header = null)
    {
        Name = name;
        Header = header;
    }
}

