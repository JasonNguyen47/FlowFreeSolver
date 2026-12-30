using FlowSolver;

string[] puzzle1 = {
 "000001",
 "000000",
 "023000",
 "000402",
 "040135",
 "000500",
};

string[] puzzle11 = {
 "-----1",
 "------",
 "-23---",
 "---4-2",
 "-4-135",
 "---5--",
};

string[] puzzle2 = {
 "1----1",
};

string[] puzzle21 = {
 "A----A",
};

string[] puzzle3 =
{
  "1-2-3",
  "--4-5",
  "-----",
  "-2-3-",
  "-145-",
};


string[] puzzle4 =
{
  "---1----",
  "-23456--",
  "-----7--",
  "1--34---",
  "5---8---",
  "--867---",
  "--2-----",
  "--------",
};


string[] puzzle5 =
{
  "----------",
  "----------",
  "-------1--",
  "-21-----2-",
  "-3---45-6-",
  "-----7----",
  "--857-----",
  "---------9",
  "-4-3-----6",
  "-9-------8",
};

string[] puzzle6 =
{
  "--O---------",
  "----------R-",
  "--PY--Y-P---",
  "----C-------",
  "------------",
  "------------",
  "--------RG-B",
  "---W---D----",
  "-G-------K-K",
  "------C-----",
  "BL-D--------",
  "---------O--",
  "--W---------",
  "-L----------",
  "------------",
};


// var Board = new Board(puzzle1);
// var State = new State(Board);

// Console.WriteLine($"Board is {Board.Width} x {Board.Height}");

// State.PrintBoard();

// Board.PrintNeighbors();
// Board.PrintEndPoints();

// Solver.Search(State, State.Board.EndpointsList[0].A, 0, ref cycles);

bool solved = MultipleColorSolver.TrySolve(puzzle5, out State? solution);

if (solved)
{
  Console.WriteLine("Puzzle Solved");
} else
{
  Console.WriteLine("Could not find answer");
}


