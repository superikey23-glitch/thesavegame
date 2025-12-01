using System.Collections.Generic;

namespace NeonMazeRunner
{
    public enum Direction { None, Up, Down, Left, Right }

    public class Player
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public Direction CurrentDirection { get; set; } = Direction.None;

        public List<(int x, int y)> CurrentPath { get; set; } = null;

        public Player(int startX, int startY)
        {
            X = startX;
            Y = startY;
        }

        public void MoveTo(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
}
