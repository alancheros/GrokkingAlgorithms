using FluentAssertions;
using Searching.Tests.Helpers;
using Searching.Trees;

namespace Searching.Tests;

public class SearchBreadthFirstShould
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(10)]
    public void CountNodes(int depth)
    {
        // A
        // A
        var root = TreeHelper.CreateSampleTree(depth);
        // A
        var sum = 0;
        for (var i = 1; i <= depth; i++)
        {
            sum += Convert.ToInt32(Math.Pow(2, i));
        }

        root.GetTotalChildrenNodes().Should().Be(sum);
    }

    [Fact]
    public void FindNodeInBreadthFirstSearch()
    {
        // A
        var root = TreeHelper.CreateSampleTree();
        var targetValue = new TestsNodeValue(1011);
        var searcher = new TreeSearcher<TestsNodeValue, int>();

        // A
        var result = searcher.BreadthFirstSearch(root, targetValue);

        // A
        result.Should().NotBeNull();
        result.Value.Value.Should().Be(1011);
        searcher.TraversedCount.Should().Be(1024);
    }

    [Fact]
    public void FindNodeInDepthFirstSearch()
    {
        // A
        var root = TreeHelper.CreateSampleTree();
        var targetValue = new TestsNodeValue(1011);
        var searcher = new TreeSearcher<TestsNodeValue, int>();

        // A
        var result = searcher.DepthFirstSearch(root, targetValue);

        // A
        result.Should().NotBeNull();
        result.Value.Value.Should().Be(1011);
        searcher.TraversedCount.Should().Be(2047);
    }
}