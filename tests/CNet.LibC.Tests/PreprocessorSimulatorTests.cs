using System;
using CNet.Frontend.Lowering;
using CNet.Frontend.MultiVersioning;
using Xunit;

namespace CNet.LibC.Tests;

public class PreprocessorSimulatorTests
{
    [Fact]
    public void Process_FunctionBlock_CreatesDispatcher()
    {
        var sig = new FunctionSignature("f", typeof(int), new[] { typeof(int) });
        var f1 = new FunctionDef(sig, new Func<int, int>(x => x + 1));
        var f2 = new FunctionDef(sig, new Func<int, int>(x => x + 2));

        bool cond = false;
        var blocks = new[]
        {
            ConditionalBlock.Functions("f", ( () => cond, f1), ( () => true, f2))
        };

        var reg = PreprocessorSimulator.Process(blocks);
        var disp = reg.Get("f");
        Assert.Equal(7, (int)disp(new object?[] { 5 })!);
        cond = true;
        Assert.Equal(6, (int)disp(new object?[] { 5 })!);
    }

    [Fact]
    public void Process_Rejects_Global_Type_Blocks()
    {
        Assert.Throws<InvalidOperationException>(() => PreprocessorSimulator.Process(new[] { ConditionalBlock.Global("g") }));
        Assert.Throws<InvalidOperationException>(() => PreprocessorSimulator.Process(new[] { ConditionalBlock.Type("T") }));
    }

    [Fact]
    public void Process_EmptyFunctionVersions_Throws()
    {
        var emptyFuncBlock = new ConditionalBlock[]
        {
            ConditionalBlock.Functions("f")
        };
        Assert.Throws<ArgumentException>(() => PreprocessorSimulator.Process(emptyFuncBlock));
    }
}
