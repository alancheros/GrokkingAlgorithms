using Searching.Trees;

namespace Searching.Tests.Helpers;

public class TreeHelper
{
    public static GenericTreeNode<TestsNodeValue> CreateSampleTree(int depth = 10)
    {
        var root = new GenericTreeNode<TestsNodeValue>(new TestsNodeValue(0));
        var currentLevel = new List<GenericTreeNode<TestsNodeValue>> { root };

        for (int i = 1; i <= depth; i++)
        {
            var nextLevel = new List<GenericTreeNode<TestsNodeValue>>();
            int side = 1;
            foreach (var node in currentLevel)
            {
                for (int j = 1; j <= 2; j++)
                {
                    var child = new GenericTreeNode<TestsNodeValue>(new TestsNodeValue(i * 100 + (side * 10) + j));
                    node.Children.Add(child);
                    nextLevel.Add(child);
                }

                side = 2;
            }

            currentLevel = nextLevel;
        }

        return root;
    }
}