using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Formats.Asn1;
using System.Net;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;

namespace FlowSolver;

public readonly struct Endpoints
{
  public int Color { get; } 
  public int A { get; }
  public int B { get; }
  public char Letter { get; }
  public Endpoints(int color, int a, int b, char letter)
  {
    Color = color;
    A = a; 
    B = b;
    Letter = letter;
  }

  public void PrintEndPoint()
  {
    Console.WriteLine($"Endpoint Color: {Color} - A: {A} - B: {B}");
  }
}



public class Board
{
  public const int Empty = 0;
  public int Width { get; }
  public int Height { get; }
  public Dictionary<int, List<int>> Neighbors { get; }
  public List<Endpoints> EndpointsList { get; }
  public int[] EndpointLocations { get; }
  public int[] EndpointOther { get; }
  public char[] ColorLetters { get; }
  public int[] EndpointDistances {get; }

  public Board(string[] puzzle) 
  {
    Width = puzzle[0].Length;
    Height = puzzle.Length;
    Neighbors = new Dictionary<int, List<int>>();
    EndpointsList = new List<Endpoints>();
    EndpointLocations = new int[Width * Height];
    Array.Fill(EndpointLocations, Empty);
    EndpointOther = new int[Width * Height]; 
    Array.Fill(EndpointOther, Empty);


    // Create Neighbors List
    for(int space = 0; space < (Width * Height); space++)
    {
      List<int> neighbors = new List<int>();
  
      int row = space / Width;
      int col = space % Width;

      if (col > 0) neighbors.Add(space - 1);
      if (col < Width - 1) neighbors.Add(space + 1);
      if (row > 0) neighbors.Add(space - Width);
      if (row < Height - 1) neighbors.Add(space + Width);

      Neighbors.Add(space, neighbors);
    }

    // Create EndpointList

    int index = 0;
    int currentInt = 1;

    Dictionary<char, int> firstSeen = new Dictionary<char, int>();
    Dictionary<char, int> letterToInt = new Dictionary<char, int>();

    foreach(string row in puzzle)
    {
      foreach(char letter in row)
      {
        if (!((letter == '0') || (letter == '-')))
        {
          if (letterToInt.TryAdd(letter, currentInt))
          {
            currentInt++;
          }
          if (!firstSeen.TryAdd(letter, index)) {
            var newEndPoint = new Endpoints(letterToInt[letter], firstSeen[letter], index, letter);
            EndpointsList.Add(newEndPoint);
          }
        }
        index++;
      }
    }

    // Create Endpoint loction, Endpoint Other, and Color to Letter
    EndpointDistances = new int[EndpointsList.Count + 1];
    ColorLetters = new char[EndpointsList.Count + 1];
    foreach (var p in EndpointsList)
    {
      EndpointLocations[p.A] = p.Color;
      EndpointLocations[p.B] = p.Color;
      EndpointOther[p.A] = p.B;
      EndpointOther[p.B] = p.A;
      ColorLetters[p.Color] = p.Letter; 
    }

    foreach (var point in EndpointsList)
    {
      int Ax = point.A % Width;
      int Ay = point.A / Width;
      int Bx = point.B % Width;
      int By = point.B / Width;
      EndpointDistances[point.Color] = Math.Abs(Ax - Bx) + Math.Abs(Ay - By);
    }

    

  }

  public void PrintNeighbors()
  {
    foreach(var x in Neighbors)
    {
      string neighbors = string.Join(" ", x.Value);
      Console.WriteLine($"key: {x.Key} --- Neighbors: {neighbors}");
    }
  } 

  public void PrintEndPoints()
  {
    foreach(var x in EndpointsList) {
      x.PrintEndPoint();
    }
  }

  
}


public class State
{

  public Board Board { get; }
  public int[] Cells { get; }
  public Dictionary<int, bool> CompletedColors{ get; }
  public const int Empty = 0;
  public int[] Heads { get; }

  public State(Board board)
  { 

    // Need to change, descide if board should be in state or not
    Board = board;
    Cells = new int[board.Width * board.Height];
    CompletedColors = new Dictionary<int, bool>();
    Array.Fill(Cells, Empty);
    Heads = new int[2 * (board.EndpointsList.Count + 1)];


    foreach(var Endpoints in board.EndpointsList)
    {
      Cells[Endpoints.A] = Endpoints.Color;
      Cells[Endpoints.B] = Endpoints.Color;
      if (Board.Neighbors[Endpoints.A].Contains(Endpoints.B))
      {
        CompletedColors[Endpoints.Color] = true;
      } else
      {
        CompletedColors[Endpoints.Color] = false;
      }
      Heads[Endpoints.Color * 2] = Endpoints.A;
      Heads[Endpoints.Color * 2 + 1] = Endpoints.B;
    }

    Heads[0] = -1;
    Heads[1] = -1;



  }

  public void PrintBoard()
  {
    Console.WriteLine("--- Printed Board ---");
    for (int i = 0; i < Cells.Length; i++)
    {
      if (Cells[i] == 0)
      {
        Console.Write("- ");
      } else
      {
        char letter = Board.ColorLetters[Cells[i]];
        Console.Write($"{letter} ");
      }
      if (((i + 1 ) % Board.Width ) == 0 )
      {
        Console.Write("\n");
  }
    }
  }

  
  public int FewestValidNeighborsEndpoints()
  {
    // Returns the cell location of the endpoint with the fewest valid neighbors
    int fewestNeighborCell = -1;
    int fewestNeighborsCount = int.MaxValue;
    
    foreach(var pair in Board.EndpointsList)
    {
      if (!CompletedColors[pair.Color])
      {
        // cheack the the location of each A and B for amount of open neighbors 
        int openNeighborsA = CountOpenNeighbor(pair.A);
        int openNeighborsB = CountOpenNeighbor(pair.B);

        if (openNeighborsA < fewestNeighborsCount)
        {
          fewestNeighborsCount = openNeighborsA;
          fewestNeighborCell = pair.A;
        } 

        if (openNeighborsB < fewestNeighborsCount)
        {
          fewestNeighborsCount = openNeighborsB;
          fewestNeighborCell = pair.B;
        }

      }
    }

    return fewestNeighborCell;
  }

  public int CloestEndpoint()
  {
    // Returns the cell location of the endpoint with the fewest valid neighbors
    int bestCell = -1;
    int bestDistance = int.MaxValue;
    int bestOpen = int.MaxValue;
    
    foreach(var pair in Board.EndpointsList)
    {
      if (CompletedColors[pair.Color]) { continue; }
      
      int distance = Board.EndpointDistances[pair.Color]; 
      int openNeighborsA = CountOpenNeighbor(pair.A);
      int openNeighborsB = CountOpenNeighbor(pair.B);

      int cell = openNeighborsA <= openNeighborsB ? pair.A : pair.B;
      int openNeighors = Math.Min(openNeighborsA, openNeighborsB);

      bool better = distance < bestDistance || (distance == bestDistance && openNeighors < bestOpen);

      if (better)
      {
        bestDistance = distance;
        bestOpen = openNeighors;
        bestCell = cell;
      }


    }

    return bestCell;
  }

  private int CountOpenNeighbor(int cell)
  {
    // Only Open Neighbors 
    int count = 0;

    foreach (var n in Board.Neighbors[cell])
    {
      if (Cells[n] == Empty) count++;
    }

    return count;
  }

  public int CountOpenRoutes(int cell, int currentCell, int startEndPoint)
  {
    // Open Neighbors and Endpoints
    int count = 0;
    bool backTrack = false;
    int color = Cells[currentCell];
    bool completed = CompletedColors[color];

    foreach (var n in Board.Neighbors[cell])
    {
      // Add route if neighbor is empty
      if (Cells[n] == Empty)
      {
        count++;
        continue;
      } 

      // Add route if it would lead to other head 
      if (n == Board.EndpointOther[startEndPoint] && !completed)
      {
        count++;
        continue;
      }

      // Add route if Endpoint that is not completed or current starting endpoint is found
      if (!CompletedColors[Cells[n]] && Board.EndpointLocations[n] != Board.Empty && n != startEndPoint) 
      {
        count++;
      }
 
      // Remove route if backtracks
      if ((n != currentCell) && (Cells[n] == Cells[currentCell]))
      {
        backTrack = true;
      }
    }

    if (!backTrack && !completed) count++;

    return count;
  }

  public int FewestValidNeighborsHeads()
  {
    int fewestNeighborHead = -1;
    int fewestNeighborsCount = int.MaxValue;

    for (int i = 0; i < Heads.Length; i++)
    {
      int headCell = Heads[i];
      if (headCell == -1) {continue; }
      if (CompletedColors[i >> 1] == true) {continue; }

      int count = CountOpenNeighbor(headCell);
      // if (count == 0) return ( -2 );

      if (count < fewestNeighborsCount)
      {
        fewestNeighborsCount = count;
        fewestNeighborHead = i;
      }
    }

    return fewestNeighborHead; 
  } 


  public bool IsHead(int cell)
  {
    int color = Cells[cell];
    return color != Empty && (Heads[color * 2] == cell || Heads[color * 2 + 1] == cell);
  }


}

