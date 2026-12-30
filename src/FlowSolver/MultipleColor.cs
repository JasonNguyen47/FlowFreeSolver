using FlowSolver;

public class MultipleColorSolver()
{
   public static bool TrySolve(string[] puzzle, out State? solution)
  {
    // Solver Assumptions - Board must be completed filled - Every endpoint has path to the other end point - Board does not allow self touching

    Board board = new Board(puzzle);
    State current = new State(board);
    long cycle = 0;

    /*
    int firstEndpoint = current.CloestEndpoint();
    solution = SearchOneColor(current, -1, firstEndpoint, firstEndpoint, ref cycle);
    */

    solution = SearchMultipleColors(current, ref cycle);
    if (solution != null)
    {
      return true;
    } else
    {
      return false;
    }
  }

  public static State? SearchMultipleColors(State current, ref long cycles)
  {
    cycles++;
    //Console.WriteLine($"Cycles: {cycles}");
    //current.PrintBoard();
    if (cycles % 1_000_000 == 0)
    {
      Console.WriteLine($"Cycles: {cycles}");

      if (cycles % 50_000_000 == 0) {current.PrintBoard(); }
    }


    int nextHead = current.FewestValidNeighborsHeads();
    if (nextHead == -1)
    {
      Console.WriteLine($"Cycles: {cycles}");
      current.PrintBoard();
      return Viability.ConfirmSolution(current) ? current : null;
    }
    if (nextHead == -2) {return null;}


    bool targetFound = false;

    foreach (int neigh in current.Board.Neighbors[current.Heads[nextHead]])
    {
      if (neigh == current.Heads[nextHead ^ 1]) 
      {
        targetFound = true; 
        break; 
      }
    }

    if (targetFound)
    {
      current.CompletedColors[nextHead >> 1] = true;

      State? results = SearchMultipleColors(current, ref cycles);
      if (results != null)
      {
        return results;
      }

      current.CompletedColors[nextHead >> 1] = false;
      return null;
    }

    int currentCell = current.Heads[nextHead];
    foreach (int neigh in current.Board.Neighbors[current.Heads[nextHead]])
    {
      if (current.Cells[neigh] != State.Empty) {continue;}

      current.Cells[neigh] = nextHead >> 1;
      current.Heads[nextHead] = neigh;
      State? result = SearchMultipleColors(current, ref cycles);
      if (result != null) {return result;}
      current.Cells[neigh] = State.Empty;
      current.Heads[nextHead] = currentCell;

    }

    return (null); 
  } 






}