namespace Searching.Trees;

public abstract class NodeValue<T>
{
    public virtual NodeValue<T> NullNode { get; }
    
    public T Value { get; set; }

    public abstract bool IsValueEquals(T other) ;

    public abstract bool IsDefault();

    public NodeValue(T value)
    {
        Value = value;
    }
}