using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Tetris
{
    internal class T_Piece : TetrominoPiece
    {
        // T_Piece Constructor
        public T_Piece()
        {
            // set inital coordinates:
            PiecePos[0].X = 1; PiecePos[0].Y = 0;
            PiecePos[1].X = 0; PiecePos[1].Y = 1;
            PiecePos[2].X = 1; PiecePos[2].Y = 1;
            PiecePos[3].X = 2; PiecePos[3].Y = 1;

            // set pivot coordinates:
            PiecePivot.X = 1; PiecePivot.Y = 1;

            // set piece color
            PieceColor = CellColor.Purple;
        }
    }
}
