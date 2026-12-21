
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices.Java;
using System.Transactions;
using FlowSolver;

public class Solver
{
  public static bool TrySolve(string[] puzzle, out State? solution)
  {
    // Solver Assumptions - Board must be completed filled - Every endpoint has path to the other end point - Board does not allow self touching

    Board board = new Board(puzzle);
    State current = new State(board);

    int firstEndpoint = current.CloestEndpoint();
    long cycle = 0;
    solution = Search(current, -1, firstEndpoint, firstEndpoint, ref cycle);
    if (solution != null)
    {
      return true;
    } else
    {
      return false;
    }
  }

  public static State? Search(State current, int previousCell, int currentCell, int startEndPoint,  ref long cycles)
  {
    cycles++;
    if (cycles % 1_000_000 == 0)
    {
      Console.WriteLine($"Cycles: {cycles}");

      if (cycles % 50_000_000 == 0) {current.PrintBoard(); }
    }
  
    // Console.WriteLine($"Search: cell={currentCell}, colorIndex={completedPoints}");
    // current.PrintBoard();

    if ((previousCell != -1 && Viability.TouchesOwnPath(current, currentCell, startEndPoint)) || Viability.HasDeadEnd(current, previousCell, currentCell, startEndPoint))
    {
      return null;
    }


    // var validNeighbors = current.Board.Neighbors[currentCell].FindAll(n => (current.Cells[n] == State.Empty) || (n == current.Board.EndpointOther[startEndPoint]));

    int color = current.Cells[startEndPoint];
    int target = current.Board.EndpointOther[startEndPoint];

    bool targetFound = false;
    foreach (int neigh in current.Board.Neighbors[currentCell])
    {
      if (neigh == target) 
      {
        targetFound = true; 
        break;
      }
    }

    if (targetFound)
    {
      current.CompletedColors[current.Cells[startEndPoint]] = true;

      if (!Viability.HasDeadEnd(current, currentCell, current.Board.EndpointOther[startEndPoint], startEndPoint) && Viability.AllEndpointsReachable(current))
      {
        int nextEndpoint = current.CloestEndpoint();

        if (nextEndpoint == -1 && Viability.ConfirmSolution(current))
        {
          Console.WriteLine($"Cycles: {cycles}");
          current.PrintBoard();
          return current;
        } 

        if (nextEndpoint != -1)
        {
        var results = Search(current, -1, nextEndpoint, nextEndpoint, ref cycles);
        if (results != null) return results;
        }
      }

      current.CompletedColors[current.Cells[startEndPoint]] = false;
      return null;
    }


    // Moves to the next neighbor of solution is not found
    foreach(var neigh in current.Board.Neighbors[currentCell])
    {
      if (current.Cells[neigh] != State.Empty) continue;
      current.Cells[neigh] = color;
      var results = Search(current, currentCell, neigh, startEndPoint, ref cycles);
      if (results != null) return results;
      current.Cells[neigh] = State.Empty;
    }

    return null;
  }



}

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


  public static bool HasDeadEnd(State current, int previousCell, int currentCell, int startEndPoint)
  {
    
    if (previousCell != -1)
    {
      foreach (int n in current.Board.Neighbors[previousCell])
      {

        if (current.Cells[n] != State.Empty) continue;
        
        int routes = current.CountOpenRoutes(n, currentCell, startEndPoint);

        if (routes < 2)
        {
          return true;
        }
      }
    }
    

    foreach (int n in current.Board.Neighbors[currentCell])
    {

      if (current.Cells[n] != State.Empty) continue;
      
      int routes = current.CountOpenRoutes(n, currentCell, startEndPoint);

      if (routes < 2)
      {
        return true;
      }
    }

    return false;
  }

  public static bool TouchesOwnPath(State current, int currentCell, int startEndPoint)
  {
    
    int touchingColor = 0;
    int color = current.Cells[startEndPoint];
    int target = current.Board.EndpointOther[startEndPoint];

    foreach (var n in current.Board.Neighbors[currentCell])
    {
      if (n == target) continue;
      if (current.Cells[n] == color)
      {
        touchingColor++;
      }
    }

    return touchingColor != 1;

  }

  public static bool AllEndpointsReachable(State current)
  {

    bool[] colorRouteFound = new bool[current.CompletedColors.Count + 1];
    colorRouteFound[0] = true;
    for(int i = 1; i <= current.CompletedColors.Count; i++)
    {
      colorRouteFound[i] = current.CompletedColors[i];
    }


    bool[] visitedCells = new bool[current.Cells.Length];

    for (int i = 0; i < current.Cells.Length; i++)
    {
      if (current.Cells[i] != State.Empty)
      {
        visitedCells[i] = true;
      }
    }

    for (int j = 0; j < current.Cells.Length; j++)
    {
      if (visitedCells[j] == false)
      {

        bool exploreSubarea = ValidSubArea(current, j, visitedCells, colorRouteFound);

        if (!exploreSubarea)
        {
          return false;
        }

      }
    }

    foreach (var p in colorRouteFound)
    {
      if (!p) return false;
    }

    return true;
  }


  public static bool ValidSubArea(State current, int emptyCell, bool[] visitedCells, bool[] colorRouteFound)
  {
    // Review subareas for endpoints and see if they can reach each other
    Stack<int> cellsToVisit = new Stack<int>();
    HashSet<int> EndpointsVisited = new HashSet<int>();
    

    visitedCells[emptyCell] = true;
    cellsToVisit.Push(emptyCell);


    while(cellsToVisit.Count > 0)
    {
      int currentCell = cellsToVisit.Pop();
      

      foreach (int n in current.Board.Neighbors[currentCell])
      {

        if (current.Board.EndpointLocations[n] > Board.Empty && !current.CompletedColors[current.Cells[n]])
        {
          EndpointsVisited.Add(n);
        }

        if (!visitedCells[n])
        {
          visitedCells[n] = true;
          cellsToVisit.Push(n);
        }
      } 


    }

    if (EndpointsVisited.Count == 0)
    {
      return false; 
    }
    
    /*
    List<int> colorVisited = EndpointsVisited.ToList();

    for (int k = 0; k < colorVisited.Count; k++)
    {
      colorVisited[k] = current.Cells[colorVisited[k]];
    }
    */

    var colorsWithBothEnds = EndpointsVisited.Select(cell => current.Cells[cell]).GroupBy(color => color).Where(g => g.Count() == 2).Select(g => g.Key);

    bool regionHasRoute = false;

    foreach (int color in colorsWithBothEnds)
    {
      colorRouteFound[color] = true;
      regionHasRoute = true;
    }



    return regionHasRoute;
    
  }

  /* 

    List to do
      - Add Counter to see how many cycles it takes to solve Done
      - Add endpoint locatoins to board Done 
      - Add list of completed colors to state Done
      - add function that finds uncompleted color with fewest neighbors Done
        - edit solver function so that it completes based on color and then adds that completed list and marks it done. Done


      - create function to determine if space is unreachable (using endpoint locations and completed colors)
      - create function to see if colors can reach each other


    Function to sort the endpoints in a list of least aviavable moves, so that it can do the more effeictenly 


    Fucntion to review for unreachable spaces
    Done by reviewing the amount of open neighbors an open space has (it should review only spaces around the currnet move), if zero, then invalid board
    if one, then review the neighors of it for uncompleted endpoints
    only the neighbors of the space next to the current endpoint it is looking for is except

    Function to make sure each space can reach each other 
    create a queue of the neighbors of one endpoint, explore each neighbor and add their neighbors to the queue
    when you add the endpoint return true, if the queue becomes empty return false
    repeat for all endpoints not connected
    if any return false, then invalid board

  */

  }