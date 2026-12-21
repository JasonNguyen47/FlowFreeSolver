using FlowSolver;

namespace FlowSolver.Tests;

public class ViabilityTets
{
   [Fact]
    public void Endpoint_Connection_True()
    {
        string[] puzzle = {
        "11111",
        };
        var board = new Board(puzzle);
        var solution = new State(board);
        Assert.True(Viability.EndpointConnection(solution, board.EndpointsList[0], board.EndpointsList[0].A, -1));

    }


    [Fact]
    public void Endpoint_Connection_Blocking()
    {
        string[] puzzle = {
        "13111",
        };
        var board = new Board(puzzle);
        var solution = new State(board);
        Assert.False(Viability.EndpointConnection(solution, board.EndpointsList[0], board.EndpointsList[0].A, -1));
    }

    [Fact]
    public void Endpoint_Connection_Missing_Gap()
    {
        string[] puzzle = {
        "10111",
        };
        var board = new Board(puzzle);
        var solution = new State(board);
        Assert.False(Viability.EndpointConnection(solution, board.EndpointsList[0], board.EndpointsList[0].A, -1));

    }

    [Fact]
    public void ConfirmSolution_True() {
      string[] puzzle = {
      "20002",
      "10001",
      };

      string[] filled = {
      "22222",
      "11111",
      };

  
      var solution = TestStates.FormGrid(puzzle, filled);
      Assert.True(Viability.ConfirmSolution(solution));
    }

    [Fact]
    public void CofirmSolution_Multiple_Connection()
  {
      string[] puzzle = {
        "10001",
        "20002",
        "30003",
      };
      string[] filled = {
        "11111",
        "22222",
        "33323"
      };
      var solution = TestStates.FormGrid(puzzle, filled);
      Assert.False(Viability.ConfirmSolution(solution));
  }

    [Fact]
    public void CofirmSolution_Not_All_Connected()
  {
    string[] puzzle = {
        "3003",
        "2002",
        "4004",
        "1001",
        };
    string[] filled =
    {
      "3333",
      "2222",
      "4414",
      "1141",
    };
        var solution = TestStates.FormGrid(puzzle, filled);
        Assert.False(Viability.ConfirmSolution(solution));
  }

  [Fact]
   public void CofirmSolution_Not_All_Filled()
  {
    string[] puzzle = {
        "3003",
        "2002",
        "0000",
        };
    string[] filled =
    {
      "3333",
      "2022",
      "0000",
    };
        var solution = TestStates.FormGrid(puzzle, filled);
        Assert.False(Viability.ConfirmSolution(solution));
  }
}