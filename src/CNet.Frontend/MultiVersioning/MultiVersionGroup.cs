using System;
using System.Collections.Generic;

namespace CNet.Frontend.MultiVersioning;

public sealed class MultiVersionGroup
{
    private readonly List<(Func<bool> Condition, Delegate Impl)> _versions = new();
    public FunctionSignature Signature { get; }

    public MultiVersionGroup(FunctionSignature signature)
    {
        Signature = signature;
    }

    public void AddVersion(FunctionSignature signature, Func<bool> condition, Delegate impl)
    {
        if (!Signature.Equals(signature))
            throw new ArgumentException($"Signature mismatch for {signature.Name}");
        _versions.Add((condition, impl));
    }

    public Func<object?[], object?> BuildDispatcher()
    {
        if (_versions.Count == 0)
            throw new InvalidOperationException("No versions to dispatch");

        return args =>
        {
            foreach (var (cond, impl) in _versions)
            {
                if (cond())
                {
                    return impl.DynamicInvoke(args);
                }
            }
            // If no condition matched, fall back to the last version.
            var last = _versions[_versions.Count - 1].Impl;
            return last.DynamicInvoke(args);
        };
    }
}
