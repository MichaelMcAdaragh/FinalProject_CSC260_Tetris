using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_CSC260_Tetris
{
    internal class I_Piece : TetrominoPiece
    {
        private CellCoords[,] i_PieceKickOffsets = new CellCoords[8, 5]    // 8 Rotation states =
        // I piece is exception and will overwrite this data          // 4 Clockwise rotation states + 4 Counterclockwise rotation states.
        
            {   // Test 1             // Test 2                // Test 3               // Test 4               // Test 5
/* 0 -> R */   {new CellCoords(0,0),  new CellCoords(-2, 0),   new CellCoords( 1, 0),  new CellCoords(-2, 1),   new CellCoords(1, -2)},  // 0  // note, y coords must be inverted
/* 0 -> L */   {new CellCoords(0,0),  new CellCoords(-1, 0),   new CellCoords( 2, 0),  new CellCoords(-1,-2),   new CellCoords( 2, 1)},  // 1   //This is the least fun thing to code.

/* R -> 0 */   {new CellCoords(0,0),  new CellCoords( 2, 0),   new CellCoords(-1, 0),  new CellCoords( 2,-1),   new CellCoords(-1, 2)},  // 2
/* R -> 2 */   {new CellCoords(0,0),  new CellCoords(-1, 0),   new CellCoords( 2, 0),  new CellCoords(-1,-2),   new CellCoords( 2, 1)},  // 3

/* 2 -> R */   {new CellCoords(0,0),  new CellCoords( 1, 0),   new CellCoords(-2, 0),  new CellCoords( 1, 2),   new CellCoords(-2,-1)},  // 4
/* 2 -> L */   {new CellCoords(0,0),  new CellCoords( 2, 0),   new CellCoords(-1, 0),  new CellCoords( 2,-1),   new CellCoords(-1, 2)},  // 5                

/* L -> 2 */   {new CellCoords(0,0),  new CellCoords(-2, 0),   new CellCoords( 1, 0),  new CellCoords(-2, 1),   new CellCoords( 1,-2)},  // 6
/* L -> 0 */   {new CellCoords(0,0),  new CellCoords( 1, 0),   new CellCoords(-2, 0),  new CellCoords( 1, 2),   new CellCoords(-2,-1)},  // 7                            
            };
        protected override CellCoords[,] DefaultKickOffsets { get { return i_PieceKickOffsets; } }

        // I_Piece Constructor
        public I_Piece(CellColor[,] matrix)
        {
            // set inital coordinates:
            PiecePos[0].X = 3; PiecePos[0].Y = 1;
            PiecePos[1].X = 4; PiecePos[1].Y = 1;
            PiecePos[2].X = 5; PiecePos[2].Y = 1;
            PiecePos[3].X = 6; PiecePos[3].Y = 1;

            // set pivot coordinates:
            PiecePivot.X = 4.5; PiecePivot.Y = 1.5;

            // set piece color
            PieceColor = CellColor.Cyan;            
        }
    }
}
    

