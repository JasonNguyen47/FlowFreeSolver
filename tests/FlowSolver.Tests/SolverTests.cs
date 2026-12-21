using FlowSolver;

namespace FlowSolver.Tests;

public class SolverTest
{
  [Fact]
  public void Solver_1D_True()
  {
    string[] puzzle =
    {
      "10001"
    };
    Solver.TrySolve(puzzle, out State? solution);
    Assert.NotNull(solution);
    solution.PrintBoard();
  }


  [Fact]
  public void Solver_2D_NotFilled_True()
  {
    string[] puzzle =
    {
      "100",
      "020",
      "201",
    };
    Solver.TrySolve(puzzle, out State? solution);
    Assert.Null(solution);
  }

}