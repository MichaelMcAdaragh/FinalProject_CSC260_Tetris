using System.Data;

namespace FinalProject_CSC260_Tetris
{
    public static class GameUtilities
    {
        // BOUNDS CHECKING & COLLISION //
        // private bool CellsAreInBounds(int width, int height)
        // test if cells are in bounds
        public static bool CellInBounds(int testX, int testY)    // Takes the width and height of an array.
        {
            bool inBounds = true;

            if (testX < 0 || testX >= GameSettings.Width)
                inBounds = false;

            if (testY < 0 || testY >= GameSettings.Height)
                inBounds = false;

            return inBounds;
        }

        // private bool CellsAreEmpty(CellColor[,] matrix)
        // test if cells are empty
        public static bool CellIsEmpty(CellColor[,] matrix, int testX, int testY)    // used by class Game method int _rowsCompleted(). 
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

        // private void _clearRow()
        // Clear a given row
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
    }
}
