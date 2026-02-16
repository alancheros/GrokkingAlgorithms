using Searching.Trees;

namespace Searching.Mazes;

public class Maze
{
    private MazePoint _startPoint;
    private MazePoint _endPoint;
    public MazeNode[,] Grid { get; }
    
    public int Width => Grid.GetLength(0);
    public int Height => Grid.GetLength(1);
    
    public MazePoint StartPoint 
        => _startPoint ?? throw new InvalidOperationException("Start point is not defined in the maze.");

    public MazePoint EndPoint 
        => _endPoint ?? throw new InvalidOperationException("End point is not defined in the maze.");

    public GenericTreeNode<MazeNode> GetNavigationTree()
    {
        var root = new GenericTreeNode<MazeNode>(Grid[StartPoint.X, StartPoint.Y]);
        var visited = new bool[Width, Height];
        BuildNavigationTree(root, StartPoint.X, StartPoint.Y, visited);
        return root;
        
    }

    private void BuildNavigationTree(GenericTreeNode<MazeNode> root, int startPointX, int startPointY, bool[,] visited)
    {
        
    }

    public void SetNode(int x, int y, NodeType type)
    {
        Grid[x, y] = new MazeNode(type);
        switch (type)
        {
            case NodeType.Start:
                _startPoint = new MazePoint(x, y);
                break;
            case NodeType.End:
                _endPoint = new MazePoint(x, y);
                break;
        }
    }
    
    
    public Maze(int width, int height)
    {
        Grid = new MazeNode[width, height];
    }
}

public class MazeNode
{
    public NodeType NodeType { get; private set; }

    public MazeNode(NodeType type)
    {
        NodeType = type;
    }
}

public class MazePoint
{
    public int X { get; }
    public int Y { get; }

    public MazePoint(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public enum NodeType
{
    Open,
    Wall,
    Start,
    End
    
}