namespace Searching.Trees;

public class GenericTreeNode<T>
{
    public T Value { get; private set; }
    public bool Visited { get; set; } = false;
    public List<GenericTreeNode<T>> Children { get; } = [];

    public int GetTotalChildrenNodes()
    {
        return Children.Count + Children.Sum(child => child.GetTotalChildrenNodes());
    }

    public GenericTreeNode(T value)
    {
        Value = value;
    }
}