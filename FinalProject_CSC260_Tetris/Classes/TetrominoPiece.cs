namespace FinalProject_CSC260_Tetris
{
    abstract class TetrominoPiece
    {
        // TetrominoPiece Fields & Properties:        
        public CellCoords[] PiecePos { get; protected set; } = new CellCoords[4]; // Array of xy int coord structs that represents each of the piece's cell positions.
        internal PivotCoords PiecePivot;  // xy double coord struct that represents the exact radial pivot of the piece's rotation.
        public CellColor PieceColor { get; protected set; }    // stores the enumerated cell color of the piece.
        protected int PieceRotationState = (int)RotationState.Deg000; // store rotation state. initialized at zero degrees.
        public int MaxBottomRotationsAllowed = 15; // limits infinity spins to 15       
        // Kick Offset Table:
        private CellCoords[,] _defaultKickOffsets = new CellCoords[8, 5]    // 8 Rotation states =
        // I piece is exception and will overwrite this data          // 4 Clockwise rotation states + 4 Counterclockwise rotation states.
        
        {   // Test 1             // Test 2                // Test 3               // Test 4               // Test 5
/* 0 -> R */   {new CellCoords(0,0),  new CellCoords(-1, 0),   new CellCoords(-1,-1),  new CellCoords(0, 2),   new CellCoords(-1, 2)},  // 0  // note, y coords must be inverted                                                                                                                   // 
/* 0 -> L */   {new CellCoords(0,0),  new CellCoords( 1, 0),   new CellCoords( 1,-1),  new CellCoords(0, 2),   new CellCoords( 1, 2)},  // 1

/* R -> 0 */   {new CellCoords(0,0),  new CellCoords( 1, 0),   new CellCoords( 1, 1),  new CellCoords(0,-2),   new CellCoords( 1,-2)},  // 2    // recall this declares a prefilled array of cellCoord structs
/* R -> 2 */   {new CellCoords(0,0),  new CellCoords( 1, 0),   new CellCoords( 1, 1),  new CellCoords(0,-2),   new CellCoords( 1,-2)},  // 3
                                                                                                                      // 
/* 2 -> R */   {new CellCoords(0,0),  new CellCoords(-1, 0),   new CellCoords(-1,-1),  new CellCoords(0, 2),   new CellCoords(-1, 2)},  // 4
/* 2 -> L */   {new CellCoords(0,0),  new CellCoords( 1, 0),   new CellCoords( 1,-1),  new CellCoords(0, 2),   new CellCoords( 1, 2)},  // 5                
  
/* L -> 2 */   {new CellCoords(0,0),  new CellCoords(-1, 0),   new CellCoords(-1, 1),  new CellCoords(0,-2),   new CellCoords(-1,-2)},  // 6
/* L -> 0 */   {new CellCoords(0,0),  new CellCoords(-1, 0),   new CellCoords(-1, 1),  new CellCoords(0,-2),   new CellCoords(-1,-2)},  // 7
        };
        protected virtual CellCoords[,] DefaultKickOffsets { get { return _defaultKickOffsets; } }      // Allow I piece to override this kick offset table with its own

        // protected virtual CellCoords[,] KickOffSets => _defaultKickOffsets; // shorthand syntax for the same thing

        // Legend from tetris.wiki/Super_Rotation_System page:
        // 0 = spawn state
        // R = state resulting from a clockwise rotation("right") from spawn
        // L = state resulting from a counter - clockwise("left") rotation from spawn
        // 2 = state resulting from 2 successive rotations in either direction from spawn.

        // TetrominoPiece METHODS:
        // PIECE MOVEMENT AND MANIPULATION //

        // CLASS METHODS:

        // void FillCells()
        internal static void FillPieceCells(CellColor[,] matrix , TetrominoPiece piece) // for general use.
        {
            for (int i = 0; i < 4; i++)
            {
                matrix[piece.PiecePos[i].X, piece.PiecePos[i].Y] = piece.PieceColor; // set current cells to given cell's default color
            }
        }
        //void FillCells() method overload
        internal static void FillPieceCells(CellColor[,] matrix, TetrominoPiece piece, CellColor color) // method overloaded with CellColor color for use in ClearPieceCells()
        {
            for (int i = 0; i < 4; i++)
            {
                matrix[piece.PiecePos[i].X, piece.PiecePos[i].Y] = color; // set current cells to given cell color
            }
        }
        //void ClearCells()
        internal static void ClearPieceCells(CellColor[,] matrix, TetrominoPiece piece)
        {
            FillPieceCells(matrix, piece, CellColor.Empty);   // turn off current cells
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
        // INSTANCE METHODS

        // bool _pieceIsSuccessfullyShifted()
        // shifts piece to a set of x-y parameters and returns status of its success or failure as a bool.
        private bool _pieceSuccessfullyShifted(CellColor[,] matrix, int change_x, int change_y)  // change in x: -- = left, ++ = right. change in y: ++ = down, -- = N/A.
        {
            if (PieceCanMove(matrix, change_x, change_y))  // Disallows illegal position shifts
            {
                ClearPieceCells(matrix, this);              // empty Current Cells 

                for (int i = 0; i < 4; i++)      // for each tetramino cell
                {
                    PiecePos[i].X += change_x;    // apply change in x
                    PiecePos[i].Y += change_y;    // apply change in y
                }

                PiecePivot.X += change_x;        // update the x-y pos of pivot to reflect the new positions of the piece's cells
                PiecePivot.Y += change_y;

                FillPieceCells(matrix, this);  // fill cells In at New Position.

                return true;
            }
            else
                return false;
        }

        // bool Move()
        // moves tetromino left, right, or down based on a directional parameter and returns status of its success or failure as a bool.
        public bool Move(CellColor[,] matrix, Direction direction)      // MOVE FUNCTION
        {
            bool Success;

            switch (direction)
            {
                case Direction.Left:                        // LEFT                  
                    Success = _pieceSuccessfullyShifted(matrix, -1, 0); // (x--, y + 0)
                    break;

                case Direction.Right:                       // RIGHT
                    Success = _pieceSuccessfullyShifted(matrix, 1, 0); // (x++, y + 0);
                    break;

                case Direction.Down:                        // DOWN
                    Success = _pieceSuccessfullyShifted(matrix, 0, 1); // (x + 0, y++)
                    break;

                default: Success = false; break;                    
            }
            return Success;
        }

        // bool _rotatedSuccessfully()
        // attempts to apply a rotation and returns if it was successful or not as a bool.
        private bool _rotatedSuccessfully(CellColor[,] matrix, RotationalDirection direction)
        {
            CellCoords? validKick = _validKick(matrix, direction);      
            if (validKick == null)
                return false;                   // exits here and returns false if _validKick() returns null.
                                                // implied else:
            ClearPieceCells(matrix, this);  // erase piece so its new position doesn't intersect with itself

            for (int i = 0; i < 4; i++)         // for each cell in the piece
            {
                double x_pivotOffset = PiecePos[i].X - PiecePivot.X;    // find individual cell's X offset from Pivot.
                double y_pivotOffset = PiecePos[i].Y - PiecePivot.Y;    // find individual cell's Y offset from Pivot.

                if (direction == RotationalDirection.Clockwise && validKick != null)
                {
                    PiecePos[i].X = (int)(PiecePivot.X - y_pivotOffset) + validKick.Value.X;    // Update Location of cells's X 90 degrees clockwise.
                    PiecePos[i].Y = (int)(PiecePivot.Y + x_pivotOffset) + validKick.Value.Y;    // Update Location of cells's Y 90 degrees clockwise.
                }
                else if (direction == RotationalDirection.CounterClockwise && validKick != null)
                {
                    PiecePos[i].X = (int)(PiecePivot.X + y_pivotOffset) + validKick.Value.X;     // Update Location of cell's X 90 degrees counter clockwise.
                    PiecePos[i].Y = (int)(PiecePivot.Y - x_pivotOffset) + validKick.Value.Y;     // Update Location of cell's Y 90 degrees counter clockwise.
                }                  
            }
            PiecePivot.X += (double)validKick.Value.X;                      // Update Piece Pivot Coordinates
            PiecePivot.Y += (double)validKick.Value.Y;

            if (direction == RotationalDirection.Clockwise)
                PieceRotationState = (PieceRotationState + (int)RotationState.Deg090) % 4;      // use modular arithmatic. 4 states: deg000, deg090, deg180, deg270.
                                                                                                // degrees are modular: deg270 + deg090 = deg000
            else if (direction == RotationalDirection.CounterClockwise)                         // final position is the remainder of the sum of rotations.
                PieceRotationState = (PieceRotationState + 4 - (int)RotationState.Deg090) % 4;  // +4 term insures result is positive number--as it should be

            FillPieceCells(matrix, this);
            return true;
        }   //RotationDegree.090 == 1. Each Piece has 4 rotation states Deg000 == 0, Deg090 == 1, Deg180 == 2, Deg270 == 3

        // Move Method Overload. Takes type RotationalDirection instead of type Direction.
        // bool Move()
        // moves tetromino left, right, or down based on a rotational direction parameter and returns status of its success or failure as a bool.
        public bool Move(CellColor[,] matrix, RotationalDirection direction)
        {
            if (direction == RotationalDirection.Clockwise)                                       // NEED TO DRAW OUT BY HAND!!!
                return _rotatedSuccessfully(matrix, RotationalDirection.Clockwise);
            else
                return _rotatedSuccessfully(matrix, RotationalDirection.CounterClockwise);
        }

        // BOUNDS CHECKING & COLLISION //
        // Checks if a piece can move to a given x y coordinate offset.
        public bool PieceCanMove(CellColor[,] matrix, int change_x, int change_y)    // Used by game loop to determine between droptime and locktime.
        {
            ClearPieceCells(matrix, this);

            bool isAllowed = true;

            for (int i = 0; i < 4; i++)      // for each tetramino cell
            {
                int testX = PiecePos[i].X + change_x;    // test change in x
                int testY = PiecePos[i].Y + change_y;    // test change in y

                if (!GameUtilities.CellCanMoveTo(matrix, testX, testY))
                    isAllowed = false;       // Check if the move was allowed
            }

            FillPieceCells(matrix, this);

            return isAllowed;
        }        
        // KICK OFFSET / ROTATION HELPER METHODS

        // private bool _kick(CellColor[,] matrix, RotationState rotationState) !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        // implement kick table offsets. (Possible a challenging goal.) !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        private CellCoords? _fromKickOffsetMatrix(RotationalDirection direction, int attempt)
        {
            CellCoords? kickOffset = new CellCoords();      // Had to use question mark to make nullable

            if (attempt < 5)
            {
                switch (PieceRotationState)
                {
                    case (int)RotationState.Deg000:
                        if (direction == (int)RotationalDirection.Clockwise)
                            kickOffset = DefaultKickOffsets[(int)RotationAttempt.InitialtoRight, attempt];  // had to update to the Kick offset property instead of the private variable so I piece can override with it own kick offset table.

                        else if (direction == RotationalDirection.CounterClockwise)
                            kickOffset = DefaultKickOffsets[(int)RotationAttempt.InitialtoLeft, attempt]; break;

                    case (int)RotationState.Deg090:
                        if (direction == RotationalDirection.Clockwise)
                            kickOffset = DefaultKickOffsets[(int)RotationAttempt.RighttoOpposite, attempt];

                        else if (direction == RotationalDirection.CounterClockwise)
                            kickOffset = DefaultKickOffsets[(int)RotationAttempt.RighttoInitial, attempt]; break;

                    case (int)RotationState.Deg180:
                        if (direction == RotationalDirection.Clockwise)
                            kickOffset = DefaultKickOffsets[(int)RotationAttempt.OppositetoLeft, attempt];

                        else if (direction == RotationalDirection.CounterClockwise)
                            kickOffset = DefaultKickOffsets[(int)RotationAttempt.OppositetoRight, attempt]; break;

                    case (int)RotationState.Deg270:
                        if (direction == RotationalDirection.Clockwise)
                            kickOffset = DefaultKickOffsets[(int)RotationAttempt.LefttoInitial, attempt];

                        else if (direction == RotationalDirection.CounterClockwise)
                            kickOffset = DefaultKickOffsets[(int)RotationAttempt.LefttoOpposite, attempt]; break;
                }
                return kickOffset;
            }
            else
                kickOffset = null;
            return kickOffset;
        }
        // _validKick()
        // returns a valid rotation &/ KickOffset, null if no valid rotation/offsets
        private CellCoords? _validKick(CellColor[,] matrix, RotationalDirection direction)
        {  
            CellCoords testPiecePos;                 // xy struct to store test coordinates
            CellCoords? validKick = null;            // if still null after method, then no valid kick. this is returned.

            ClearPieceCells(matrix, this);           // Clear Piece From Game Board Matrix.            

            int attempts = 0;
            bool? kickSucceeded = false;
            while (attempts < 5 && kickSucceeded == false) // while kick offsets remain in the given row of the table and the successful one has not been found,
            {
                int timesSucceeded = 4;                                             // starts at 4, if any are deducted, test fails.

                CellCoords? kickOffset = _fromKickOffsetMatrix(direction , attempts);

                for (int i = 0; i < 4; i++) // for each cell
                {                                                           
                    double X_offsetFromPivot = PiecePos[i].X - PiecePivot.X;         // find cells's X offset from Pivot.
                    double Y_offsetFromPivot = PiecePos[i].Y - PiecePivot.Y;         // find cells's Y offset from Pivot.

                    if (direction == RotationalDirection.Clockwise)
                    {
                        testPiecePos.X = (int)(PiecePivot.X - Y_offsetFromPivot);    // Record test location of each cells's .X 90 degrees clockwise rotation.
                        testPiecePos.Y = (int)(PiecePivot.Y + X_offsetFromPivot);    // Record test location of each cells's Y 90 degrees clockwise rotation.
                                                
                        if (kickOffset != null) //if a kickOffset was returned and stored
                        {
                            testPiecePos.X += kickOffset.Value.X;    // .Value has to come directly after nullable wrapper (CellCords? kickOffset)
                            testPiecePos.Y += kickOffset.Value.Y;    // Apply KickOffset to Test Positions
                        }
                        if (!GameUtilities.CellCanMoveTo(matrix, testPiecePos.X, testPiecePos.Y))  // Check if the move was not allowed
                            timesSucceeded--;
                    }
                    else if (direction == RotationalDirection.CounterClockwise)     // Flipping the signs on these two lines results in CounterClockWise rotation.
                    {
                        testPiecePos.X = (int)(PiecePivot.X + Y_offsetFromPivot);    // Record test location of each cells's .X 90 degrees counterclockwise.
                        testPiecePos.Y = (int)(PiecePivot.Y - X_offsetFromPivot);    // Record test location of each cells's Y 90 degrees counterclockwise.

                        if (kickOffset != null) //if a kickOffset was returned and stored
                        {
                            testPiecePos.X += kickOffset.Value.X;    // Apply KickOffset To Test Positions
                            testPiecePos.Y += kickOffset.Value.Y;
                        }
                        if (!GameUtilities.CellCanMoveTo(matrix, testPiecePos.X, testPiecePos.Y)) // Check if move was not allowed
                            timesSucceeded--;
                    }
                }
                if (timesSucceeded == 4)     // if all 4 cells succeeded,
                {
                    kickSucceeded = true;
                    validKick = kickOffset;
                }
                else
                    kickSucceeded = false;                

                attempts++;
            }
            FillPieceCells(matrix, this);                // "Draw" Piece's New Location On Game Board Matrix.
            return validKick;
        }
    }
}

