using System;
using System.Collections.Generic;

namespace NeonMazeRunner
{
    public class MazeGenerator
    {
        private readonly int _width;
        private readonly int _height;
        private bool[,] _grid;
        private Random _rand = new Random();

        public int Width => _width;
        public int Height => _height;
        public (int x, int y) ExitCell { get; private set; }

        public MazeGenerator(int width, int height)
        {
            // Гарантируем нечётные размеры для генерации
            _width = (width % 2 == 0) ? width + 1 : width;
            _height = (height % 2 == 0) ? height + 1 : height;
            _grid = new bool[_width, _height];
        }

        public bool[,] Generate()
        {
            // Инициализация всех клеток как стены
            for (int x = 0; x < _width; x++)
                for (int y = 0; y < _height; y++)
                    _grid[x, y] = true;

            // Выбираем случайную стартовую клетку
            int startX = _rand.Next(0, _width / 2) * 2 + 1;
            int startY = _rand.Next(0, _height / 2) * 2 + 1;

            DFS(startX, startY);

            return _grid;
        }

        private void DFS(int x, int y)
        {
            _grid[x, y] = false;

            foreach (var (nx, ny) in GetShuffledNeighbors(x, y))
            {
                if (_grid[nx, ny])
                {
                    int wallX = x + (nx - x) / 2;
                    int wallY = y + (ny - y) / 2;
                    _grid[wallX, wallY] = false;
                    DFS(nx, ny);
                }
            }
        }

        private List<(int x, int y)> GetShuffledNeighbors(int x, int y)
        {
            var neighbors = new List<(int x, int y)>
            {
                (x + 2, y),
                (x - 2, y),
                (x, y + 2),
                (x, y - 2)
            };

            // Перемешиваем, чтобы уменьшить длинные прямые коридоры
            for (int i = neighbors.Count - 1; i > 0; i--)
            {
                int j = _rand.Next(i + 1);
                var temp = neighbors[i];
                neighbors[i] = neighbors[j];
                neighbors[j] = temp;
            }

            // Отбрасываем клетки вне границ
            neighbors.RemoveAll(n => n.x <= 0 || n.x >= _width - 1 || n.y <= 0 || n.y >= _height - 1);
            return neighbors;
        }

        public (int x, int y) FindFirstOpenCell()
        {
            for (int y = 1; y < _height; y += 2)
                for (int x = 1; x < _width; x += 2)
                    if (!_grid[x, y]) return (x, y);
            return (1, 1);
        }

        public void PlaceExit()
        {
            // Ставим выход на границе
            for (int x = _width - 2; x >= 1; x--)
                if (!_grid[x, _height - 2])
                {
                    ExitCell = (x, _height - 1);
                    _grid[ExitCell.x, ExitCell.y] = false;
                    return;
                }
            ExitCell = (_width - 2, _height - 1);
            _grid[ExitCell.x, ExitCell.y] = false;
        }

        public bool IsWall(int x, int y)
        {
            return _grid[x, y];
        }

        public bool IsInside(int x, int y)
        {
            return x >= 0 && x < _width && y >= 0 && y < _height;
        }
    }
}
