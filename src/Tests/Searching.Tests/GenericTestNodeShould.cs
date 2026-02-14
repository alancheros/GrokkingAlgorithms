using FluentAssertions;
using Searching.Trees;
namespace Searching.Tests;

public class GenericTestNodeShould
{
    [Fact]
    public void AllowAddNodes()
    {
        // A
        var root = new GenericTreeNode<string>("root");
        var child1 = new GenericTreeNode<string>("child1");
        var child2 = new GenericTreeNode<string>("child2");

        // A
        root.Children.Add(child1);
        root.Children.Add(child2);
        
        // A
        root.Children.Should().HaveCount(2);
        root.Children.Should().Contain(child1);
        root.Children.Should().Contain(child2);
    }
}