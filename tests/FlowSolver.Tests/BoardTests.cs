using FlowSolver;

namespace FlowSolver.Tests;

public class BoardTests
{
    [Fact]
    public void Constructor_StoresSize()
    {

        string[] puzzle = {
        "1.3.1",
        "2.3.2",
        "4...4",
        "5...5",
        };
        var board = new Board(puzzle);
        Assert.Equal(5, board.Width);
        Assert.Equal(4, board.Height);
    }

    /*
        Tests to add



    */


   
}
