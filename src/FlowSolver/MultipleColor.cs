using System.Collections.Concurrent;
using System.Data.Common;
using System.Transactions;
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

    solution = SearchMultipleColors(current, -1, ref cycle);
    if (solution != null)
    {
      return true;
    } else
    {
      return false;
    }
  }

  public static State? SearchMultipleColors(State current, int lastestHead,  ref long cycles)
  {
    cycles++;
    //Console.WriteLine($"Cycles: {cycles}");
    //current.PrintBoard();
    if (cycles % 1_000_000 == 0)
    {
      Console.WriteLine($"Cycles: {cycles}");

      if (cycles % 50_000_000 == 0) {current.PrintBoard(); }
    }


    // Validation
    if (lastestHead != -1 && (MTouchesOwnPath(current, lastestHead) || HasDeadEnd(current, lastestHead))) {return null;}


    int currentHead = current.FewestValidNeighborsHeads();
    if (currentHead == -1)
    {
      Console.WriteLine($"Cycles: {cycles}");
      current.PrintBoard();
      return Viability.ConfirmSolution(current) ? current : null;
    }
    if (currentHead == -2) {return null;}


    bool targetFound = false;

    foreach (int neigh in current.Board.Neighbors[current.Heads[currentHead]])
    {
      if (neigh == current.Heads[currentHead ^ 1]) 
      {
        targetFound = true; 
        break; 
      }
    }

    if (targetFound)
    {
      current.CompletedColors[currentHead >> 1] = true;

      State? results = SearchMultipleColors(current, currentHead, ref cycles);
      if (results != null)
      {
        return results;
      }

      current.CompletedColors[currentHead >> 1] = false;
      return null;
    }

    int currentCell = current.Heads[currentHead];
    foreach (int neigh in current.Board.Neighbors[current.Heads[currentHead]])
    {
      if (current.Cells[neigh] != State.Empty) {continue;}

      current.Cells[neigh] = currentHead >> 1;
      current.Heads[currentHead] = neigh;
      State? result = SearchMultipleColors(current, currentHead, ref cycles);
      if (result != null) {return result;}
      current.Cells[neigh] = State.Empty;
      current.Heads[currentHead] = currentCell;
    }

    return null; 
  } 

  public static bool HasDeadEnd(State current, int lastestHead)
  {
    
    foreach (int n in current.Board.Neighbors[current.Heads[lastestHead]])
    {

      if (current.Cells[n] != State.Empty) {continue; }
      
      int routes = MCountOpenRoutes(current, n, lastestHead);

      if (routes < 2) {return true;}
    }

    return false;
  }


  public static int MCountOpenRoutes(State current, int cell, int lastestHead)
  {
    int count = 0;
    bool backTrack = false;
    bool touchesLastestHead = false;
    bool colorComplete = current.CompletedColors[lastestHead >> 1];

    foreach( int n in current.Board.Neighbors[cell] )
    {
      
      // if touches head then notes it
      if (n == current.Heads[lastestHead])
      {
        touchesLastestHead = true;
        continue;
      }

      // Add route if space is empty 
      if (current.Cells[n] == State.Empty)
      {
        count++;
        continue;
      }

      // Add route if next to a uncompleted head
      if (current.IsHead(n) && !current.CompletedColors[current.Cells[n]])
      {
        count++;
        continue;
      }

      // Back tracks if touchs the same color that is not head or other head
      if (n != current.Heads[lastestHead ^ 1] && (current.Cells[n] == lastestHead >> 1))
      {
        backTrack = true;
      }


    }

    // if touches head and no backtrack then add a route from head
    if (touchesLastestHead && !backTrack && !colorComplete) {count++;}

    return count;

  }

  public static bool MTouchesOwnPath(State current, int lastestHead)
  {
    int touches = 0;
    int color = lastestHead >> 1;
    int otherHead = current.Heads[lastestHead ^ 1];


    foreach (int n in current.Board.Neighbors[current.Heads[lastestHead]])
    {
      if (n == otherHead) {continue; }
      if (current.Cells[n] == color) {touches++;}
    }

    return touches != 1;
  }








}