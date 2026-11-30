// Michael McAdaragh 11/27/26
// CSC 260 Object Orientated Design
// Proffesor Nicholas Handberg
// Final Project: Tetris

//////////////////////////////////////////////////////////////////////////////////

// CREDITS AND ATTRIBUTIONS:

// Human Comrades & Collaborators:

// Alexey Pajitov:
// Thanks to the father of Tetris(1984) for developing the Tetris game concept.

// Tetris.wiki was used to obtain Kick Offset Tables and to review Scoring Systems (I kept it simple and used BPS scoring system).
// https://tetris.wiki:
// https://tetris.wiki/Random_Generator information about 7 Bag random selection.
// https://tetris.wiki/Ghost_piece
// https://tetris.wiki/Super_Rotation_System
// https://tetris.wiki/Scoring

// Ramon Santamaria and Raylib Community:
// Developers of Raylib. Used for GUI and user input.
// https://www.raylib.com/index.html

// Limited AI use disclosure:

// Code obtained from AI:
// Claude was used to help write bool rotatedSuccessfully() function. I had the correct return type and parameters and all the right elements figured out but just couldn't crack it.
// I was actually pretty close to the final result but after a 12 hour session I gave into curiosity & temptation and peaked at a solution.
// After reviewing it, it was too close to my algorithmic intentions not to keep. This was is the only such piece of non-original code in the project.
// Claude was also used to provide Raylib code snippets and help with the standard layout of the game loop.
// It was used to obtain Raylib Methods: Raylib.InitWindow(), Raylib.SetTargetFPS(), Raylib.BeginDrawing, Raylib.Draw.Rectangle(), Draw.Text(), ect.
// It was used to templete out the operational order of a Raylib game loop.
// It was used to templete out an accumulator timer working off of frames per second to control when game loop operations occur.

// Concepts obtained from AI:
// Claude was used to obtain rotational concepts such as the pivot, the pivot offset, and the 90 degree case of the trigonometric rotation formula.
// Rotational Kick offsets were explained at a high level.
// It was used to discuss how to keep my modular arithmatic for rotation state from breaking. (the answer was to add 4 so result does not go negative.)
// It explained what a Vector2 struct in C# was. (Basically my CellCoords struct but floating point instead of integer.)
// It was also used to learn the basics of making a Clickable box for "Play Again?" button using Raylib Utilities.
// It was used to gain conceptual data on how a ghost piece could be implemented.
// (its basically a hard dropped copy of the piece that draws over the print out without being actually stored in the CellColor[,] matrix.)

// AI was occassionally used for debugging hints. Mostly stuff like a return statement on the wrong side of a curly bracket inside a for loop and other such typos.
// I also used it to check for data entry errors in my kick tables.

// All other code not specified was developed by me, Michael McAdaragh(2026).
// I estimate spending about four full weeks of time on this from conception to completion.
// Now I have a fun executable the Tetris Company might not appreciate! Enjoy!
//////////////////////////////////////////////////////////////////////////////////

// Added to project via Visual Studio Community's Manage Nuget Feature. I Chose top result for raylib-cs.
// Raylib is a free open source library that abstracts away connecting your code's logic to your hardware.
using Raylib_cs;    // As a beginner, I found it useful for this project as well an amateur Conway's Game of Life.

namespace FinalProject_CSC260_Tetris.Main           // Credit Claude on the basics of the Raylib Game Loop.
{
    internal class Program
    {
        static void Main(string[] args)
        {   //////////////////////////////////////////////////////////////////////////////////////////////// RAYLIB METHODS - SETUP WINDOW AND RUN SPEED
            Raylib.InitWindow(GameSettings.WindowWidth + (2 * GameSettings.CellSize),
                GameSettings.WindowHeight + (4 * GameSettings.CellSize), "Tetris");   // This creates the window.
            Raylib.SetTargetFPS(60);                                                  // limits game loop to 60 Frames per second.
            //////////////////////////////////////////////////////////////////////////////////////////////// MY CODE / METHODS


            Game game = new Game();


            //////////////////////////////////////////////////////////////////////////////////////////////// RAYLIB METHODS / GAME LOOP SETUP
            while (!Raylib.WindowShouldClose())             // while user attempt to close window == false.
            {
                //////////////////////////////////////////////////////////////////////////////////////////////// MY CODE - HANDLE INPUT & HANDLE GAME LOOP EVENTS
                if (game.RestartIsRequested)
                    game = new Game();               

                game.HandleUserInput(Raylib.GetFrameTime());// (handles user inputs to move a piece)
                game.GameLoopTimer(Raylib.GetFrameTime());  // GetFrameTime() is currently 1/60 of a sec (Because thats the same as 60FPS)
                                                            // auto-drops or "locks" piece if no move is made by end of _timeAllowed


            /////////////////////////////////////////////////////////////////////////////////////////////// RAYLIB METHODS - ENABLE DRAWING METHODS
                Raylib.BeginDrawing();                                          // Start Drawing.
                Raylib.ClearBackground(Color.Black);
            /////////////////////////////////////////////////////////////////////////////////////////////// MY CODE - DISPLAY CURRENT STATE OF TETRISBOARD


                game.DisplayGameBoard();                                        // Draw Current Game State.

        
            /////////////////////////////////////////////////////////////////////////////////////////////// RAYLIB METHODS - DISABLE DRAWING METHODS
                Raylib.EndDrawing();                                            // End Drawing.             RAYLIB METHODS - CLOSE WINDOW
            }
            Raylib.CloseWindow();                                               // Terminate the window.           
        }   ///////////////////////////////////////////////////////////////////////////////////////////////
    }
}
