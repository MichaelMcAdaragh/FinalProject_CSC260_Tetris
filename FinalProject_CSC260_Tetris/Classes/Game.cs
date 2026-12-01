using Raylib_cs;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Transactions;

namespace FinalProject_CSC260_Tetris
{
    internal class Game
    {
        // Game Fields & Properties:
        // game pieces
        internal CellColor[,] TetrisGameBoard;      // Declare Matrix for TetrisGameBoard
        private TetrominoPiece _currentPiece;       // Declare private variable for the current piece.
        internal CellColor[,] NextPieceBoard;
        private TetrominoPiece _nextPiece;          // Variable to store next piece
        // random pieces
        private Random _rng;                        // Declare variable for private Random Number Object.
        private List<TetrominoType> _bagOfSevenPieces = new List<TetrominoType>(); // need to initialize this so its not null.
        // timers
        private double _timer;                          // loop's accumulation timer
        private double _moveTimeAllowed;                // loop's timer limits
        private double _fallMoveTimeAllowed;

        private double _levelUpCongratsTimeAllowed;     // countdown timers
        private double _congratsTimeAllowed;

        private string _congratsString;                 // a string to relay a congrats based on number of rows cleared

        private bool _gameIsOver;
        public bool RestartIsRequested { get; private set; }

        private int _score;                         // score and level
        private int _totalRowsCleared;
        public int Level
        {
            get { return _totalRowsCleared / 10; }   // Level is based on rows cleared. calculates every time value is needed.
        }
        private int _highestLevel;                 // tracks highest level yet achieved.
        
        
        // Default Game Constructor
        public Game()
        {   
            // set game status flags
            _gameIsOver = false;
            RestartIsRequested = false;

            // initialize matrices
            TetrisGameBoard = new CellColor[GameSettings.Width, GameSettings.Height];
            NextPieceBoard = new CellColor[GameSettings.NextPieceWidth, GameSettings.NextPieceHeight];
            
            // initialize random number generator
            _rng = new Random();    
            
            // initialize scoreboard valued
            _score = 0;                  
            _totalRowsCleared = 0;
            _highestLevel = 0;           

            // set timers - time in seconds
            _timer = 0;                         // accumulation timer
            
            _moveTimeAllowed = 1;               // time limits
            _fallMoveTimeAllowed = 1; 

            _levelUpCongratsTimeAllowed = 0;    // countdown timers
            _congratsTimeAllowed = 0;
            
            //spawn current piece
            _currentPiece = _spawnTetromino(_randomBagofSeven());
            GameUtilities.ApplySpawnOffset(TetrisGameBoard, _currentPiece, 3,0); //x,y
            
            //spawn next piece
            _nextPiece = _spawnTetromino(_randomBagofSeven());

            //activate piece cells on tetris and next boards
            TetrominoPiece.FillPieceCells(TetrisGameBoard, _currentPiece);
            TetrominoPiece.FillPieceCells(NextPieceBoard, _nextPiece);
        }

        // Game Methods
        // TetrominoType _randomBagofSeven()
        // 7bag random algorithm: fills a "bag" with all 7 tetrominos. Draw one at random, remove it from the bag and returns it. when bag is empty process repeats.
        // prevents piecetype droughts/streaks to make game more fun than pure random. 
        private TetrominoType _randomBagofSeven()
        {
            // 7Bag algorithm makes game way fairer and good example of Lists.
            if (_bagOfSevenPieces.Count() == 0)                                 // if random piece bag is empty
            {
                foreach (TetrominoType type in Enum.GetValues<TetrominoType>()) // get the value of every enum in the enum TetrominoType
                {
                    _bagOfSevenPieces.Add(type);                                // Add each on to the list.
                }
            }
            TetrominoType pieceType = _bagOfSevenPieces[_rng.Next(0, _bagOfSevenPieces.Count())];
            _bagOfSevenPieces.Remove(pieceType);
            return pieceType;                                                         // remove the piece from the bag.
        }
        // void _spawnTetromino()
        // Spawns a Random New Tetromino at the Center of the Game Board and stores it's class object type to _currentPiece.
        private TetrominoPiece? _spawnTetromino(TetrominoType pieceType)
        {
            _moveTimeAllowed = _fallMoveTimeAllowed;    // if piece was on the bottom row _moveTimeAllowed was changed to 1 sec by HandleUserInput()          
                                                        // this assigns it back to the value of _fallMoveTimeAllowed for the new tetromino instance.
            TetrominoPiece piece;            

            switch (pieceType)
            {                    
                case TetrominoType.I:
                    piece = new I_Piece(); break;

                case TetrominoType.O:
                    piece = new O_Piece(); break;

                case TetrominoType.T:
                    piece = new T_Piece(); break;

                case TetrominoType.S:
                    piece = new S_Piece(); break;

                case TetrominoType.Z:
                    piece = new Z_Piece(); break;

                case TetrominoType.J:
                    piece = new J_Piece(); break;

                case TetrominoType.L:
                    piece = new L_Piece(); break;

                default: piece = null; break;
            }
            return piece;
        }
        //bool _newPieceCanSpawn()
        // returns a bool base on if the current piece's coordinates are already occupied.
        private bool _newPieceCanSpawn()
        {
            bool succeeded = true;  // return true or false. if cannot spawn game is over.

            for (int i = 0; i < 4; i++)
            {
                if (!GameUtilities.CellIsEmpty(TetrisGameBoard, _currentPiece.PiecePos[i].X, _currentPiece.PiecePos[i].Y))
                {
                    succeeded = false;
                }
            }
            return succeeded;
        }

// Tetris Guidelines:   (I currently have L & Z spawning rounded to the right in defiance of the guidelines.)
//All tetrominoes spawn horizontally.
//The I and O tetrominoes spawn centrally, and the other, 3-cell wide tetrominoes spawn rounded to the left.
//The J, L and T spawn flat-side first, while I, S and Z spawn in their upper horizontal orientation.

// private Color _toRayLibColor(Cellcolor color)
// convert from CellColor to RayLib Color.
private Raylib_cs.Color _toRayLibColor(CellColor color)   // This Conversion Allows abstraction between Raylib and my Underlying Logic.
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
        
        // Ghost Piece
        // _ghostPieceCanMoveDown()
        private bool _ghostPieceCanMoveDown(CellColor[,] matrix,CellCoords[] ghostPos)
        {
            bool isAllowed = true;

            TetrominoPiece.ClearPieceCells(TetrisGameBoard, _currentPiece);

            for (int i = 0; i < 4; i++)      // for each tetramino cell
            {
                int testX = ghostPos[i].X;
                int testY = ghostPos[i].Y + 1;    // test change lower in y

                if (!GameUtilities.CellCanMoveTo(matrix, testX, testY))
                    isAllowed = false;       // Check if the move was allowed
            }
            TetrominoPiece.FillPieceCells(TetrisGameBoard, _currentPiece, _currentPiece.PieceColor);

            return isAllowed;
        }

        // private void _drawGhostPiece()
        private void _drawGhostPiece()
        {
            CellCoords[] ghostPos = new CellCoords[4];
            for (int i = 0; i < 4; i++)
            {
                ghostPos[i].X = _currentPiece.PiecePos[i].X;
                ghostPos[i].Y = _currentPiece.PiecePos[i].Y;
            }

            while (_ghostPieceCanMoveDown(TetrisGameBoard, ghostPos)) // while can move down
            {
                for (int i = 0; i < 4; i++)                           // for each ghost piece cell
                {
                    ghostPos[i].Y++;                                  // lower piece by incrementing y 1 cell
                }
            }
            for (int i = 0; i < 4; i++)                               // for each cell
            {
                if (!GameUtilities.CellIsActive(_currentPiece.PiecePos ,ghostPos[i].X, ghostPos[i].Y))  //draw ghost box if cell is NOT occupied by active tetromino.
                {
                    Raylib.DrawRectangleLines(                    // make sure ghost doesn't draw over _currentPiece
                    ghostPos[i].X * GameSettings.CellSize + (GameSettings.CellSize),
                    (ghostPos[i].Y * GameSettings.CellSize) + (GameSettings.CellSize),                                // outline ghost cell in white.
                    GameSettings.CellSize,
                    GameSettings.CellSize,
                    Raylib_cs.Color.White);
                }
            }

        }

        // void DisplayGameBoard(CellColor[,] matrix, int score, int level)
        // Display Game Board.
        public void DisplayGameBoard()   // Runs inside the window's while loop.
        {
            // MAIN GAME BOARD
            for (int row = 0; row < GameSettings.Height; row++)                           // nested for loop is drawn same as terminal output.
            {
                for (int col = 0; col < GameSettings.Width; col++)                        // but pixel math instead of ASCII characters.
                {
                    // My Adaptation of the following Claude Snippet:
                    Raylib.DrawRectangle(                                               // fills each cell with the correct cell color.
                    col * GameSettings.CellSize + (GameSettings.CellSize),              // calculates current pos X in pixels
                    row * GameSettings.CellSize + (GameSettings.CellSize),          // calculates current pos Y in pixels   //lower the print out
                    GameSettings.CellSize,                                              // rectangle width in pixels
                    GameSettings.CellSize,                                              // rectangle height in pixels
                    _toRayLibColor(TetrisGameBoard[col, row])); // !!!! Fills cell in with the correct cell color for its game board position. !!!!

                    // This Snippet from Claude:
                    Raylib.DrawRectangleLines(                                          // draws a gray rectangle around each cell.
                    col * GameSettings.CellSize + (GameSettings.CellSize),              // calculates current pos X in pixels
                    row * GameSettings.CellSize + (GameSettings.CellSize),          // calculates current pos Y in pixels
                    GameSettings.CellSize,                                              // rectangle width in pixels
                    GameSettings.CellSize,                                              // rectangle height in pixels
                    Raylib_cs.Color.DarkGray);                                                    // rectangle color DarkGray
                }                                                                       // This snippet makes the Game Board Cells into a Gridiron.
            }
            _drawGhostPiece();

            // HUD (HEADS UP DISPLAY)
            int hudOffsetX = (2 * GameSettings.CellSize) + GameSettings.WindowWidth;
            
            // next piece
            Raylib.DrawText($"Next Piece:",      // Score
                hudOffsetX,
                GameSettings.CellSize,
                24,
                Raylib_cs.Color.White);

            GameUtilities.ClearBoard(NextPieceBoard, GameSettings.NextPieceWidth, GameSettings.NextPieceHeight); //rows cols
            TetrominoPiece.FillPieceCells(NextPieceBoard, _nextPiece);

            for (int row = 0; row < GameSettings.NextPieceHeight; row++)                           // nested for loop is drawn same as terminal output.
            {
                for (int col = 0; col < GameSettings.NextPieceWidth; col++)                        // but pixel math instead of ASCII characters.
                {
                    if (!_gameIsOver)
                    {
                        Raylib.DrawRectangle(                                               // fills each cell with the correct cell color.
                        col * GameSettings.CellSize + (hudOffsetX + GameSettings.CellSize),                          // calculates current pos X in pixels
                        row * GameSettings.CellSize + (3 * GameSettings.CellSize),          // calculates current pos Y in pixels   //lower the print out
                        GameSettings.CellSize,                                              // rectangle width in pixels
                        GameSettings.CellSize,                                              // rectangle height in pixels
                        _toRayLibColor(NextPieceBoard[col, row])); // !!!!                  Fills cell in with the correct cell color for its game board position. !!!!
                    }
                    Raylib.DrawRectangleLines(                                          // draws a gray rectangle around each cell.
                    col * GameSettings.CellSize + (hudOffsetX),              // calculates current pos X in pixels
                    row * GameSettings.CellSize + (2 * GameSettings.CellSize),          // calculates current pos Y in pixels
                    GameSettings.CellSize,                                              // rectangle width in pixels
                    GameSettings.CellSize,                                              // rectangle height in pixels
                    Raylib_cs.Color.DarkGray);                                                    // rectangle color DarkGray
                }                                                                       // This snippet makes the Game Board Cells into a Gridiron.
            }

            // Score Level & Rows Cleared HUD
            Raylib.DrawText($"Score:\n\nLevel:\n\nRows:",      // Score
                hudOffsetX,
                (7 * GameSettings.CellSize),
                27,
                Raylib_cs.Color.White);

            Raylib.DrawText($"{_score} \n\n{Level} \n\n{_totalRowsCleared}",      // Score
                hudOffsetX + (3 * GameSettings.CellSize),
                (7 * GameSettings.CellSize),
                27,
                Raylib_cs.Color.White);


            // Availible Moves Prompt
            Raylib.DrawText($"Moves:\n\nArrow Keys:\nLeft, Right, Down\n\nSpace Bar:\nHard Drop \n\nD Key:\nCounterClockwise\n\nF Key:\nClockwise",  // Level
                hudOffsetX,
                (12 * GameSettings.CellSize),
                24,
                Raylib_cs.Color.White);

            // GAME EVENT NOTIFICATIONS 
            if (_levelUpCongratsTimeAllowed > 0)          // Temporary level up congrats pop up
            {
                Raylib.DrawText("Level Up!",
                ((GameSettings.WindowWidth / 2 ) - (Raylib.MeasureText("Level Up!", 50) / 2)) + GameSettings.CellSize,
                10 + (5 * GameSettings.CellSize),
                50,
                Raylib_cs.Color.White);
            }
            if (_congratsTimeAllowed > 0)          // Temporary level up congrats pop up
            {
                if (_congratsString != null)        // Check for freak case where _addToScore_getCongratsString() returns null value to _congratsString.
                {
                    Raylib.DrawText(_congratsString,
                    ((GameSettings.WindowWidth / 2) - (Raylib.MeasureText(_congratsString, 30) / 2)) + GameSettings.CellSize,
                    10 + (8 * GameSettings.CellSize),
                    30,
                    Raylib_cs.Color.White);
                }
            }
            if (_gameIsOver)          // Temporary level up congrats pop up
            {
                Raylib.DrawText("Game Over!",
                ((GameSettings.WindowWidth / 2) - (Raylib.MeasureText("Game Over!", 50) / 2)) + GameSettings.CellSize,
                10 + (5 * GameSettings.CellSize),
                50,
                Raylib_cs.Color.White);

                int buttonX = (GameSettings.WindowWidth / 2) - ((4 * GameSettings.CellSize) / 2) + (GameSettings.CellSize / 2); // Horiz centered.
                int buttonY = GameSettings.CellSize + (GameSettings.WindowHeight / 3); // 1/3 the way from the top plus a cell height
                int buttonWidth = (5 * GameSettings.CellSize);
                int buttonHeight = (2 * GameSettings.CellSize);

                // Play Again? Button
                Raylib.DrawRectangle( buttonX, buttonY, buttonWidth, buttonHeight, Raylib_cs.Color.DarkGray);

                Raylib.DrawRectangleLines( buttonX, buttonY, buttonWidth, buttonHeight, Raylib_cs.Color.LightGray);

                Raylib.DrawText("Play Again?",
                    buttonX + (buttonWidth / 2) - (Raylib.MeasureText("Play Again?", 30) / 2), 25 + buttonY, 30, Raylib_cs.Color.LightGray);

                Vector2 mousePos = Raylib.GetMousePosition();   // Vector2 is a C# struct type with x,y floats.

                if (mousePos.X >= buttonX && mousePos.X <= buttonX + buttonWidth)
                {                                                                       // if mouse position is inside play again rectangle.
                    if(mousePos.Y >= buttonY && mousePos.Y <= buttonY + buttonHeight)
                    {
                        if (Raylib.IsMouseButtonPressed(MouseButton.Left))
                        {
                            RestartIsRequested = true;
                        }
                    }
                }                 
            }
        }

        // public void HandleUserInput()
        // take raw input from the user
        public void HandleUserInput(double changeInTime)
        {
            bool moveSucceeded = false;

            KeyboardKey key = (KeyboardKey)Raylib.GetKeyPressed();  // gets the key the player pressed and stores it in key variable
            switch (key)
            {
                case KeyboardKey.Left:
                    moveSucceeded = _currentPiece.Move(TetrisGameBoard, Direction.Left);
                    break;

                case KeyboardKey.Right:
                    moveSucceeded = _currentPiece.Move(TetrisGameBoard, Direction.Right);
                    break;

                case KeyboardKey.Down:
                    moveSucceeded = _currentPiece.Move(TetrisGameBoard, Direction.Down);
                    _score++;   // soft drop bonus
                    break;

                case KeyboardKey.Space: // Hard Drop.                    
                    while(_currentPiece.PieceCanMove(TetrisGameBoard, 0, 1)) // while piece can move down
                    {
                        _currentPiece.Move(TetrisGameBoard, Direction.Down); // move down
                        Raylib.BeginDrawing(); // need to do it this way to get a cool animation.
                        DisplayGameBoard();
                        Raylib.EndDrawing();
                        Raylib.WaitTime(.01); // secs // slow while loop for cool hard drop effect.
                        _score += 2;          // hard drop bonus per cell
                    }
                    _timer = _moveTimeAllowed; // No more move time allowed for hard drop
                    moveSucceeded = false;     // Disable the if statement at the bottom that allows infinity spins after hard drop;
                    break;

                case KeyboardKey.F:
                    moveSucceeded = _currentPiece.Move(TetrisGameBoard, RotationalDirection.Clockwise);
                    break;

                case KeyboardKey.D:
                    moveSucceeded = _currentPiece.Move(TetrisGameBoard, RotationalDirection.CounterClockwise);
                    break;
            }

            if (!_currentPiece.PieceCanMove(TetrisGameBoard, 0, 1) && moveSucceeded == true)  //if piece cant move down and move succeeded,      // This allow up to 15 infinity spins
            {
                if (_currentPiece.MaxBottomRotationsAllowed > 0)
                _moveTimeAllowed = 1;
                _timer = 0;
                _currentPiece.MaxBottomRotationsAllowed--;
            }
        }

        // public void DropTimer(double changeInTime)   - From an altered Claude Snippet. It reset the the _dropTimer if the player made a move. (which is bad tetris.) I fixed.
        // runs in the window's while loop. forces the piece to drop at regular intervals - initially every two seconds.
        public void GameLoopTimer(double changeInTime)
        {
            _timer += changeInTime;             // update timers

            if(_levelUpCongratsTimeAllowed > 0)
                _levelUpCongratsTimeAllowed -= changeInTime;

            if (_congratsTimeAllowed > 0)
                _congratsTimeAllowed -= changeInTime;

            if (_currentPiece.PieceCanMove(TetrisGameBoard, 0, 1))       // If Piece has space to move below.
            {
                if (_timer >= _moveTimeAllowed)
                {
                    _timer = 0;                                                 // Reset _dropTimer for next drop
                    _currentPiece.Move(TetrisGameBoard, Direction.Down);        // Move Piece Down Automatically.
                }
            }
            else
            {
                if (_timer >= _moveTimeAllowed)
                {   // "Lock-in piece." No need to actually do anything

                    // PEFORM TETROMINO'S END OF LIFE OPERATIONS:               // This chunck of code is where most
                    int rowsCompleted = _clearRowsAndReportQuantity();          // of the operations occure.
                    _congratsString = _addToScore_getCongratsString(rowsCompleted);
                    _totalRowsCleared += rowsCompleted;
                    _checkForLevelUp(changeInTime);                             // can change increase congrats time allowed
                    _currentPiece = _nextPiece;                                 // next piece becomes current piece.
                    GameUtilities.ApplySpawnOffset(TetrisGameBoard, _currentPiece, 3, 0);
                    _gameIsOver = !_newPieceCanSpawn();                         // game is over if new piece can't spawn
                    _nextPiece = _spawnTetromino(_randomBagofSeven());    // replenish next tetromino
                }
            }            
        }       

        // private int _rowsCompleted(CellColor[,] matrix)
        // return the number of rows completed.
        // Check if row is completed, clear completed rows, return count of completed rows.
        private int _clearRowsAndReportQuantity()
        {
            int rowsCompleted = 0;

            for (int row = 0; row < GameSettings.Height; row++)         // Go thru every row
            {
                int cellsOccupied = 0;

                for (int col = 0; col < GameSettings.Width; col++)      // Go thru every column
                {
                    if (!GameUtilities.CellIsEmpty(TetrisGameBoard, col, row))   // if the cells at the given point are Not Empty:
                    {
                        cellsOccupied++;    // increment cells occupied.
                    }
                }

                if (cellsOccupied == 10)
                {
                    GameUtilities.ClearRowCells(TetrisGameBoard, row);
                    GameUtilities.LowerCells(TetrisGameBoard,row);
                    rowsCompleted++;
                }
            }
            return rowsCompleted;
        }
       
        // private void _addToScore(int rows_completed)
        // add to score based on number of rows completed
        private string? _addToScore_getCongratsString(int rowsCompleted)     // Base on standard tetris rules.
        {
            _congratsTimeAllowed = 2;

            switch (rowsCompleted)
            {
                case 1:
                    _score += (40 * (Level + 1));
                    return "Line Cleared!";

                case 2:
                    _score += (100 * (Level + 1));
                    return "Two Lines Cleared!";

                case 3:
                    _score += (300 * (Level + 1));
                    return "Three Lines Cleared!";

                case 4:
                    _score += (1200 * (Level + 1));
                    return "Tetris!";

                default: return null;
            }
        }

        // void _checkForLevelUp(int score)
        // check score and increment level if eligible. if level up, decay _fallmovetime allowed, set new _highestLevel, put three second on the _levelUpCongratsTimeAllowed.
        private void _checkForLevelUp(double changeInTime)
        {            
            if (Level > _highestLevel) // if a level up occured
            {
                _fallMoveTimeAllowed *= Math.Pow(0.97, Level);      // exponential decay of time to move
                _highestLevel = Level;                              // update new high level
                _levelUpCongratsTimeAllowed = 3;                    // reset timer to 3 seconds          
            }
        }

        // private void _checkIfGameIsOver(CellColor[,] matrix)     !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        // end game if block locks in on the top row.               !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    }
}