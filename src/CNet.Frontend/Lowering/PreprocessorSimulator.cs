using System;
using System.Collections.Generic;
using CNet.Frontend.MultiVersioning;

namespace CNet.Frontend.Lowering;

public sealed class FunctionDef
{
    public FunctionSignature Signature { get; }
    public Delegate Implementation { get; }
    public FunctionDef(FunctionSignature signature, Delegate implementation)
    {
        Signature = signature;
        Implementation = implementation;
    }
}

public sealed class ConditionalBlock
{
    public ConditionalKind Kind { get; }
    public string Name { get; }
    public IReadOnlyList<(Func<bool> Condition, FunctionDef Def)> Versions { get; }

    private ConditionalBlock(ConditionalKind kind, string name, IReadOnlyList<(Func<bool>, FunctionDef)> versions)
    {
        Kind = kind;
        Name = name;
        Versions = versions;
    }

    public static ConditionalBlock Functions(string name, params (Func<bool> Condition, FunctionDef Def)[] versions)
        => new ConditionalBlock(ConditionalKind.Function, name, versions);

    public static ConditionalBlock Global(string name)
        => new ConditionalBlock(ConditionalKind.Global, name, Array.Empty<(Func<bool>, FunctionDef)>());

    public static ConditionalBlock Type(string name)
        => new ConditionalBlock(ConditionalKind.Type, name, Array.Empty<(Func<bool>, FunctionDef)>());
}

public sealed class PreprocessorSimulator
{
    public sealed class Registry
    {
        private readonly Dictionary<string, Func<object?[], object?>> _fns = new();
        public void Register(string name, Func<object?[], object?> dispatcher) => _fns[name] = dispatcher;
        public Func<object?[], object?> Get(string name) => _fns[name];
    }

    public static Registry Process(IEnumerable<ConditionalBlock> blocks)
    {
        var reg = new Registry();

        foreach (var b in blocks)
        {
            switch (b.Kind)
            {
                case ConditionalKind.Function:
                    {
                        if (b.Versions.Count == 0)
                            throw new ArgumentException($"No versions provided for function '{b.Name}'");

                        var sig = b.Versions[0].Def.Signature;
                        var mv = new MultiVersionGroup(sig);
                        foreach (var (Condition, Def) in b.Versions)
                        {
                            mv.AddVersion(Def.Signature, Condition, Def.Implementation);
                        }
                        reg.Register(b.Name, mv.BuildDispatcher());
                        break;
                    }
                case ConditionalKind.Global:
                    throw new InvalidOperationException($"dynamic conditional not supported for global '{b.Name}'");
                case ConditionalKind.Type:
                    throw new InvalidOperationException($"dynamic conditional not supported for type '{b.Name}'");
            }
        }

        return reg;
    }
}

