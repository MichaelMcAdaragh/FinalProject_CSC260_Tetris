using System.Data;

namespace FinalProject_CSC260_Tetris
{
    public static class GameUtilities
    {
        // BOUNDS CHECKING & COLLISION //
        // bool CellsAreInBounds()
        // test if cells at a givern set of xy coordinates are in bounds
        public static bool CellInBounds(int testX, int testY)    // Takes the width and height of an array.
        {
            bool inBounds = true;

            if (testX < 0 || testX >= GameSettings.Width)       // If a piece's index is not in the matrix,
                inBounds = false;

            if (testY < 0 || testY >= GameSettings.Height)
                inBounds = false;

            return inBounds;
        }
        // bool CellsAreEmpty()
        // test if cells at a given set of xy coordinates are empty
        public static bool CellIsEmpty(CellColor[,] matrix, int testX, int testY) 
        {
            if (matrix[testX, testY] > 0)           // All Cellcolor Enums other than empty have values greater than zero.
                return false;                       // Thus if value stored at specific Tetrisboard cell is > 0 then it is !empty

            else
                return true;
        }

       // private bool MoveIsAllowed(CellColor[,] matrix, int width, int height)
        // return true or false if area piece is attempting to move to is both in inbound and empty.
        public static bool CellCanMoveTo(CellColor[,] matrix, int testX, int testY)
        {
            bool isAllowed = true;

            if (!CellInBounds(testX, testY))
                isAllowed = false;       // if cells are out of bounds return false.

            else if (!CellIsEmpty(matrix, testX, testY))  // _cellsAreEmpty() requires a bounds check so that it doesn't attempt to read an out of bounds location from the game matrix.
                isAllowed = false;   // if cells were in bounds, check if their position is already occupied.

            return isAllowed;
        }

        // public static bool CellIsActive
        // returns a bool regarding if test cell is part of the active Tetromino
        public static bool CellIsActive(CellCoords[] piecePos, int testX, int testY)
        {
            bool isActive = false;

            for (int i = 0; i < 4; i++)     // go thru each cell in the active mino
            {
                if (piecePos[i].X == testX && piecePos[i].Y == testY)   // if any match
                {
                    isActive = true;                                    // cell is active.
                }
            }
            return isActive;
        }

        // OTHER UTILITIES //
        // private Color _toRayLibColor(Cellcolor color)
        // convert from CellColor to RayLib Color.
        public static Raylib_cs.Color ToRayLibColor(CellColor color)   // This Conversion Allows abstraction between Raylib and my Underlying Logic.
        {
            return color switch                         // Cool switch syntax!!! outputs corresponding Color (Raylib) from CellColor inputs.
            {
                CellColor.Empty => Raylib_cs.Color.Black,
                CellColor.Cyan => new Raylib_cs.Color(0, 255, 255, 255),    // Custom Cyan Color
                CellColor.Yellow => Raylib_cs.Color.Yellow,
                CellColor.Purple => Raylib_cs.Color.Purple,
                CellColor.Green => Raylib_cs.Color.Green,
                CellColor.Red => Raylib_cs.Color.Red,
                CellColor.Blue => Raylib_cs.Color.Blue,
                CellColor.Orange => Raylib_cs.Color.Orange,
                _ => Raylib_cs.Color.Black
            };
        }
        //void ApplySpawnOffset()
        internal static void ApplySpawnOffset(CellColor[,] matrix, TetrominoPiece piece, int newX, int newY)
        {
            for (int i = 0; i < 4; i++)      // for each tetramino cell
            {
                piece.PiecePos[i].X += newX;    // apply change in x
                piece.PiecePos[i].Y += newY;    // apply change in y
            }

            piece.PiecePivot.X += newX;        // since move was allowed, update the x-y pos of pivot to reflect the new positions of the piece's cells
            piece.PiecePivot.Y += newY;        // since move was allowed, update the x-y pos of pivot to reflect the new positions of the piece's cells
        }
        // void _clearRowCells()
        // clear a given rows cells.
        public static void ClearRowCells(CellColor[,] matrix, int givenRow)
        {
            for (int col = 0; col < GameSettings.Width; col++)          // work left to right
            {
                matrix[col, givenRow] = CellColor.Empty;
            }
        }
        // private void _lowerCells(int row)
        // lower the cells above the given row
        public static void LowerCells(CellColor[,] matrix, int givenRow)
        {
            for (int row = givenRow - 1; row > 0; row--)                //lower every cell above the cleared row.
            {                                                           //will want to start 1 row above cleared row hence row = givenRow - 1, then work backward towards top hence row--
                for (int col = 0; col < GameSettings.Width; col++)      // work left to right
                {
                    CellColor cellColor = matrix[col, row];      // store the cells color
                    matrix[col, row] = CellColor.Empty;         // turn off the cell
                    if (row < GameSettings.Height)
                        matrix[col, row + 1] = cellColor;       // fill in the cell below it.
                }
            }
        }
        // int _clearRowsAndReportQuantity()
        // Check if row is completed, clear completed rows, return count of completed rows.
        public static int ClearRowsAndReportQuantity(CellColor[,] matrix)
        {
            int rowsCompleted = 0;

            for (int row = 0; row < GameSettings.Height; row++)         // Go thru every row
            {
                int cellsOccupied = 0;

                for (int col = 0; col < GameSettings.Width; col++)      // Go thru every column
                {
                    if (!CellIsEmpty(matrix, col, row))   // if the cells at the given point are Not Empty:
                    {
                        cellsOccupied++;    // increment cells occupied.
                    }
                }
                if (cellsOccupied == 10)    // if every cell in the row is occupied
                {
                    ClearRowCells(matrix, row);
                    LowerCells(matrix, row);
                    rowsCompleted++;
                }
            }
            return rowsCompleted;
        }
        
        // void ClearBoard()
        // sets every value in a given matrix to CellColor.Empty
        public static void ClearBoard(CellColor[,] matrix,int width, int height)
        {
            for (int rows = 0; rows < height; rows++)
            {
                for (int cols = 0; cols < width; cols++)
                {
                    matrix[cols, rows] = CellColor.Empty;
                }
            }
        }
        // RANDOM
        // TetrominoType _randomBagofSeven()
        // 7bag random algorithm: fills a "bag" with all 7 tetrominos. Draw one at random, remove it from the bag and returns it. when bag is empty process repeats.
        // prevents piecetype droughts/streaks to make game more fun than pure random. 
        private static List<TetrominoType> _bagOfSevenPieces = new List<TetrominoType>(); // need to initialize this so its not null.
        public static TetrominoType RandomBagofSeven(Random rng)
        {
            // 7Bag algorithm makes game way fairer and good example of Lists.
            if (_bagOfSevenPieces.Count() == 0)                                 // if random piece bag is empty
            {
                foreach (TetrominoType type in Enum.GetValues<TetrominoType>()) // get the value of every enum in the enum TetrominoType
                {
                    _bagOfSevenPieces.Add(type);                                // Add each on to the list.
                }
            }
            TetrominoType pieceType = _bagOfSevenPieces[rng.Next(0, _bagOfSevenPieces.Count())];
            _bagOfSevenPieces.Remove(pieceType);
            return pieceType;                                                         // remove the piece from the bag.
        }
        
    }
}
