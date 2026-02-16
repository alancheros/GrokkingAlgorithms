using FluentAssertions;
using Searching.Mazes;

namespace Searching.Tests;

public class MazeLoaderShould
{
    [Fact]
    public void LoadMazeFromStringReader()
    {
        // A
        var filePath = Path.Combine("Files", "Maze01.txt");
        var fileContent = File.ReadAllText(filePath);
        var reader = new StringReader(fileContent);
        var mazeLoader = new MazeLoader();
        
        // A
        var maze = mazeLoader.LoadFromStringReader(reader);
        
        // A
        maze.Width.Should().Be(36);
        maze.Height.Should().Be(12);
        maze.StartPoint.X.Should().Be(1);
        maze.StartPoint.Y.Should().Be(10);
    }

}