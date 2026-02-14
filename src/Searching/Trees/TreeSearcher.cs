namespace Searching.Trees;

public class TreeSearcher<TNode,TValue> where TNode : Searching.Trees.NodeValue<TValue>
{
    public int TraversedCount { get; private set; } = 0;

    public GenericTreeNode<TNode> BreadthFirstSearch(GenericTreeNode<TNode> root, TNode targetValue)
    {
        var queue = new Queue<GenericTreeNode<TNode>>();
        queue.Enqueue(root);
        TraversedCount = 0;

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current.Visited) continue;

            TraversedCount++;

            if (current.Value.IsValueEquals(targetValue.Value))
            {
                return current;
            }

            current.Visited = true;

            foreach (var child in current.Children.Where(child => !child.Visited))
            {
                queue.Enqueue(child);
            }
        }

        throw new InvalidOperationException("Target not found in tree");
    }
    
    public GenericTreeNode<TNode> DepthFirstSearch(GenericTreeNode<TNode> root, TNode targetValue)
    {
        var stack = new Stack<GenericTreeNode<TNode>>();
        stack.Push(root);
        TraversedCount = 0;

        while (stack.Count > 0)
        {
            var current = stack.Pop();
            if (current.Visited) continue;

            TraversedCount++;

            if (current.Value.IsValueEquals(targetValue.Value))
            {
                return current;
            }

            current.Visited = true;

            foreach (var child in current.Children.Where(child => !child.Visited))
            {
                stack.Push(child);
            }
        }

        throw new InvalidOperationException("Target not found in tree");
    }
    
}