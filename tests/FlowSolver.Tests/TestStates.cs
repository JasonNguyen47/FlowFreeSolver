using System.Data;
using System.Reflection.Metadata;
using System.Runtime.ConstrainedExecution;
using FlowSolver;

namespace FlowSolver.Tests;

public static class TestStates
{
  private const int Empty = 0;

  public static State FormGrid(string[] puzzle, string[] filled )
  {
    int width = puzzle[0].Length;
    int height = puzzle.Length;

    var board = new Board(puzzle);
    var state = new State(board);

    var colorOf = new Dictionary<char, int>();

    for (int r = 0; r < height; r++)
    {
      for (int c = 0; c < width; c++)
      {
        char ch = puzzle[r][c];
        if (ch != Empty)
        {
          colorOf[ch] = state.Cells[r * width + c];
        }
      }
    }


    for (int r = 0; r < height; r++)
    {
      for (int c = 0; c < width; c++)
      {
        char ch = filled[r][c];

        if (ch == '0')
        {
          state.Cells[r * width + c] = Empty;
        } else if (colorOf.TryGetValue(ch, out int color))
        {
          state.Cells[r * width + c] = color;
        }
      }
    }

    return state;



  }

}