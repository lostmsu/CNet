using System;
using System.Linq;
using CNet.Frontend.Lowering;
using CNet.Frontend.MultiVersioning;
using Xunit;

namespace CNet.LibC.Tests;

public class DynamicConditionalLoweringTests
{
    [Fact]
    public void LowerFunctions_Dispatches_MatchingSignatures()
    {
        var sig = new FunctionSignature("f", typeof(int), new[] { typeof(int) });
        var a = new ConditionalFunction(sig, () => false, new Func<int, int>(x => x + 1));
        var b = new ConditionalFunction(sig, () => true, new Func<int, int>(x => x + 2));
        var disp = DynamicConditionalLowerer.LowerFunctions(new[] { a, b });
        var res = (int)disp(new object?[] { 5 })!;
        Assert.Equal(7, res);
    }

    [Fact]
    public void LowerFunctions_SignatureMismatch_Throws()
    {
        var s1 = new FunctionSignature("f", typeof(int), new[] { typeof(int) });
        var cf1 = new ConditionalFunction(s1, () => true, new Func<int, int>(x => x));
        var s2 = new FunctionSignature("f", typeof(int), new[] { typeof(int), typeof(int) });
        var cf2 = new ConditionalFunction(s2, () => true, new Func<int, int, int>((x, y) => x + y));
        Assert.Throws<ArgumentException>(() => DynamicConditionalLowerer.LowerFunctions(new[] { cf1, cf2 }));
    }

    [Fact]
    public void LowerFunctions_Empty_Throws()
    {
        Assert.Throws<ArgumentException>(() => DynamicConditionalLowerer.LowerFunctions(Array.Empty<ConditionalFunction>()));
    }

    [Fact]
    public void LowerFunctions_FallbackToLast_WhenNoConditionsMatch()
    {
        var sig = new FunctionSignature("f", typeof(int), new[] { typeof(int) });
        var a = new ConditionalFunction(sig, () => false, new Func<int, int>(x => x + 1));
        var b = new ConditionalFunction(sig, () => false, new Func<int, int>(x => x + 2));
        var disp = DynamicConditionalLowerer.LowerFunctions(new[] { a, b });
        var res = (int)disp(new object?[] { 5 })!;
        Assert.Equal(7, res);
    }

    [Fact]
    public void RejectDynamicForGlobals_And_Types()
    {
        Assert.Throws<InvalidOperationException>(() => DynamicConditionalLowerer.RejectDynamicForGlobals(new[] { new ConditionalGlobal("g") }));
        Assert.Throws<InvalidOperationException>(() => DynamicConditionalLowerer.RejectDynamicForTypes(new[] { new ConditionalType("T") }));
        // Empty lists are allowed and should not throw
        DynamicConditionalLowerer.RejectDynamicForGlobals(Array.Empty<ConditionalGlobal>());
        DynamicConditionalLowerer.RejectDynamicForTypes(Array.Empty<ConditionalType>());
    }
}
