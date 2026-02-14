using Searching.Trees;

namespace Searching.Tests;

public class TestsNodeValue : NodeValue<int>
{
    private static TestsNodeValue _instance = new TestsNodeValue(int.MinValue);

    public override TestsNodeValue NullNode
    {
        get => _instance;
    }


    public override bool IsValueEquals(int other)
    {
        return Value == other;
    }

    public override bool IsDefault() => Value == _instance.Value;


    public TestsNodeValue(int value) : base(value)
    {
    }
}