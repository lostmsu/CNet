using System;
using System.Collections.Generic;
using System.Linq;

namespace CNet.Frontend.MultiVersioning;

public sealed class FunctionSignature : IEquatable<FunctionSignature>
{
    public string Name { get; }
    public Type ReturnType { get; }
    public IReadOnlyList<Type> ParameterTypes { get; }
    public bool IsVarArg { get; }

    public FunctionSignature(string name, Type returnType, IEnumerable<Type> parameterTypes, bool isVarArg = false)
    {
        Name = name;
        ReturnType = returnType;
        ParameterTypes = parameterTypes.ToArray();
        IsVarArg = isVarArg;
    }

    public bool Equals(FunctionSignature? other)
    {
        if (other is null) return false;
        if (!string.Equals(Name, other.Name, StringComparison.Ordinal)) return false;
        if (ReturnType != other.ReturnType) return false;
        if (IsVarArg != other.IsVarArg) return false;
        if (ParameterTypes.Count != other.ParameterTypes.Count) return false;
        for (int i = 0; i < ParameterTypes.Count; i++)
        {
            if (ParameterTypes[i] != other.ParameterTypes[i]) return false;
        }
        return true;
    }

    public override bool Equals(object? obj) => Equals(obj as FunctionSignature);
    public override int GetHashCode()
    {
        unchecked
        {
            int h = 17;
            h = h * 31 + (Name != null ? StringComparer.Ordinal.GetHashCode(Name) : 0);
            h = h * 31 + (ReturnType != null ? ReturnType.GetHashCode() : 0);
            h = h * 31 + (IsVarArg ? 1 : 0);
            for (int i = 0; i < ParameterTypes.Count; i++)
                h = h * 31 + (ParameterTypes[i] != null ? ParameterTypes[i].GetHashCode() : 0);
            return h;
        }
    }
}
