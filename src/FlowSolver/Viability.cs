namespace FlowSolver;
public static class Viability 
{
  public static bool ConfirmSolution(State solution)
  {
    foreach(int cell in solution.Cells)
    {
      if (cell == 0) return false;
    }
    
    foreach(Endpoints p in solution.Board.EndpointsList)
    {
      if (!EndpointConnection(solution, p, p.A, -1)) return false;
    }
    
    return true;
  }

  public static bool EndpointConnection(State solution, Endpoints p, int currentCell, int previousCell)
  {
    if (currentCell == p.B) return true;

    var validNeighbors = solution.Board.Neighbors[currentCell].FindAll(n => (solution.Cells[n] == p.Color) && (n != previousCell));
    if (validNeighbors.Count != 1) return false;

    return EndpointConnection(solution, p, validNeighbors[0], currentCell);;
  }


  

  /* 

    List to do
      - Change AllEndpointsReachable to use int arrays, that update using a cycle number 

      - Add heads for each endpoints

      - Change these to all uses heads of colors instead of given color 
        - HasDeadEndSpace
        - TouchesOwnPath
        - AllEndpointsReachable

      Change 

  */

  }