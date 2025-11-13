using System;
using System.Collections.Generic;
using System.Linq;
using CNet.Frontend.MultiVersioning;

namespace CNet.Frontend.Lowering;

public enum ConditionalKind
{
    Function,
    Global,
    Type
}

public sealed class ConditionalFunction
{
    public FunctionSignature Signature { get; }
    public Func<bool> Condition { get; }
    public Delegate Implementation { get; }

    public ConditionalFunction(FunctionSignature signature, Func<bool> condition, Delegate implementation)
    {
        Signature = signature;
        Condition = condition;
        Implementation = implementation;
    }
}

public sealed class ConditionalGlobal
{
    public string Name { get; }
    public ConditionalGlobal(string name) => Name = name;
}

public sealed class ConditionalType
{
    public string Name { get; }
    public ConditionalType(string name) => Name = name;
}

public static class DynamicConditionalLowerer
{
    public static Func<object?[], object?> LowerFunctions(IEnumerable<ConditionalFunction> versions)
    {
        var list = versions.ToList();
        if (list.Count == 0) throw new ArgumentException("No function versions provided");

        var sig = list[0].Signature;
        var group = new MultiVersionGroup(sig);
        foreach (var v in list)
        {
            group.AddVersion(v.Signature, v.Condition, v.Implementation);
        }
        return group.BuildDispatcher();
    }

    public static void RejectDynamicForGlobals(IEnumerable<ConditionalGlobal> globals)
    {
        foreach (var g in globals)
        {
            throw new InvalidOperationException($"dynamic conditional not supported for global '{g.Name}'");
        }
    }

    public static void RejectDynamicForTypes(IEnumerable<ConditionalType> types)
    {
        foreach (var t in types)
        {
            throw new InvalidOperationException($"dynamic conditional not supported for type '{t.Name}'");
        }
    }
}

