using System;
using CNet.Frontend.MultiVersioning;
using Xunit;

namespace CNet.LibC.Tests;

public class FrontendMultiVersioningTests
{
    [Fact]
    public void MultiVersion_Dispatches_ByCondition()
    {
        var sig = new FunctionSignature("add", typeof(int), new[] { typeof(int), typeof(int) });
        var g = new MultiVersionGroup(sig);
        bool useAlt = false;

        g.AddVersion(sig, () => useAlt, new Func<int, int, int>((a, b) => a - b));
        g.AddVersion(sig, () => true, new Func<int, int, int>((a, b) => a + b));

        var disp = g.BuildDispatcher();
        Assert.Equal(7, (int)disp(new object?[] { 3, 4 })!);
        useAlt = true;
        Assert.Equal(-1, (int)disp(new object?[] { 3, 4 })!);
    }

    [Fact]
    public void MultiVersion_SignatureMismatch_Rejected()
    {
        var sig = new FunctionSignature("f", typeof(int), new[] { typeof(int) });
        var g = new MultiVersionGroup(sig);

        var bad = new FunctionSignature("f", typeof(int), new[] { typeof(int), typeof(int) });
        Assert.Throws<ArgumentException>(() => g.AddVersion(bad, () => true, new Func<int, int, int>((a, b) => a + b)));
    }

    [Fact]
    public void MultiVersion_NoVersions_Throws()
    {
        var sig = new FunctionSignature("f", typeof(void), Array.Empty<Type>());
        var g = new MultiVersionGroup(sig);
        Assert.Throws<InvalidOperationException>(() => g.BuildDispatcher());
    }

    [Fact]
    public void MultiVersion_Fallback_LastVersion()
    {
        var sig = new FunctionSignature("sel", typeof(int), new[] { typeof(int) });
        var g = new MultiVersionGroup(sig);
        // Neither condition true; last version should be used
        g.AddVersion(sig, () => false, new Func<int, int>(a => a + 1));
        g.AddVersion(sig, () => false, new Func<int, int>(a => a + 2));
        var disp = g.BuildDispatcher();
        Assert.Equal(7, (int)disp(new object?[] { 5 })!);
    }

    [Fact]
    public void FunctionSignature_Equality_Various()
    {
        var a = new FunctionSignature("f", typeof(int), new[] { typeof(int), typeof(int) });
        var b = new FunctionSignature("f", typeof(int), new[] { typeof(int), typeof(int) });
        Assert.True(a.Equals(b));
        // Self-equality exercises the parameter loop false-branch explicitly
        Assert.True(a.Equals(a));
        Assert.True(a.Equals((object)b));
        Assert.False(a.Equals((object)"not a signature"));

        var c = new FunctionSignature("g", typeof(int), new[] { typeof(int), typeof(int) });
        Assert.False(a.Equals(c));

        var d = new FunctionSignature("f", typeof(long), new[] { typeof(int), typeof(int) });
        Assert.False(a.Equals(d));

        var e = new FunctionSignature("f", typeof(int), new[] { typeof(int) }, isVarArg: false);
        Assert.False(a.Equals(e));

        var f = new FunctionSignature("f", typeof(int), new[] { typeof(int), typeof(int) }, isVarArg: true);
        Assert.False(a.Equals(f));

        // HashCode should be stable across equal instances
        Assert.Equal(a.GetHashCode(), b.GetHashCode());

        // Exercise null paths in GetHashCode
        var withNullName = new FunctionSignature(null!, typeof(int), new[] { typeof(int) });
        _ = withNullName.GetHashCode();
        var withNullParam = new FunctionSignature("h", typeof(int), new Type?[] { null! }!);
        _ = withNullParam.GetHashCode();

        // Same count, differing parameter type triggers loop early-exit branch
        var diffParam = new FunctionSignature("f", typeof(int), new[] { typeof(int), typeof(long) });
        Assert.False(a.Equals(diffParam));

        // Additional GetHashCode branches
        var nullReturn = new FunctionSignature("x", null!, new[] { typeof(int) });
        _ = nullReturn.GetHashCode();

        var emptyParams = new FunctionSignature("x", typeof(int), Array.Empty<Type>());
        _ = emptyParams.GetHashCode();

        var varArgSig = new FunctionSignature("x", typeof(int), new[] { typeof(int) }, isVarArg: true);
        _ = varArgSig.GetHashCode();
    }
}
