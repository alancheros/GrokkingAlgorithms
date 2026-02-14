namespace Searching.Mazes;

public class Maze
{
    public MazeNode[,] Grid { get; }
    
    public int Width => Grid.GetLength(0);
    public int Height => Grid.GetLength(1);
    
    public void SetNode(int x, int y, NodeType type)
    {
        Grid[x, y] = new MazeNode(type);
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

public enum NodeType
{
    Open,
    Wall,
    Start,
    End
    
}