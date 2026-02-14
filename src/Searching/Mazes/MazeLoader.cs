
namespace Searching.Mazes;

public class MazeLoader
{
    public Maze LoadFromStringReader(StringReader reader)
    {
        var  lines = new List<string>();
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            lines.Add(line);
        }
        var maze = new Maze(lines[0].Length, lines.Count);
        
        for (int y = 0; y < lines.Count; y++)
        {
            for (int x = 0; x < lines[y].Length; x++)
            {
                maze.SetNode(x, y, FromCharacter(lines[y][x]));
            }
        }
        
        return maze;
    }

    private NodeType FromCharacter(char c)
    {
        switch (c)
        {
            case '*':
                return NodeType.Wall;
            case 'S':
                return NodeType.Start;
            case 'E':
                return NodeType.End;
            default:
                return NodeType.Open;
            
        }
    }
}