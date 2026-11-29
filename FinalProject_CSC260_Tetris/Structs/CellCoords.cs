namespace FinalProject_CSC260_Tetris
{
    public struct CellCoords
    {
        public int X;
        public int Y;

        public CellCoords(int x, int y)    // Added Struct Parameterized Constructor for Kick Table Offset Data Input.
        {
            X = x;
            Y = y;
        }
    }
}
