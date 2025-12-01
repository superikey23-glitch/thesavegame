using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NeonMazeRunner
{
    public class GameRenderer
    {
        private Canvas _canvas;
        private bool[,] _grid;
        private int _cellSize;
        private int _rows;
        private int _cols;
        private int _fogRadius;
        private Player _player;
        private (int x, int y) _exitCell;
        private (int x, int y) _starPos;

        private Brush _floorBrush = new SolidColorBrush(Color.FromRgb(10, 10, 15));
        private Brush _wallBrush = new SolidColorBrush(Color.FromRgb(0, 255, 255));
        private Brush _playerBrush = new SolidColorBrush(Color.FromRgb(255, 0, 255));
        private Brush _pathBrush = new SolidColorBrush(Color.FromRgb(255, 255, 0));
        private bool _fullLightOn = false;

        public GameRenderer(Canvas canvas, bool[,] grid, int cellSize, int fogRadius, Player player, (int x, int y) exitCell, (int x, int y) starPos)
        {
            _canvas = canvas;
            _grid = grid;
            _cellSize = cellSize;
            _fogRadius = fogRadius;
            _player = player;
            _exitCell = exitCell;
            _starPos = starPos;
            _cols = grid.GetLength(0);
            _rows = grid.GetLength(1);
        }

        public void SetFullLight(bool value)
        {
            _fullLightOn = value;
        }

        public void RenderAll(double playerPx, double playerPy, bool starCollected)
        {
            _canvas.Children.Clear();

            for (int x = 0; x < _cols; x++)
            {
                for (int y = 0; y < _rows; y++)
                {
                    double px = x * _cellSize;
                    double py = y * _cellSize;

                    var floorRect = new Rectangle { Width = _cellSize, Height = _cellSize, Fill = _floorBrush };
                    Canvas.SetLeft(floorRect, px);
                    Canvas.SetTop(floorRect, py);
                    _canvas.Children.Add(floorRect);

                    if (_grid[x, y])
                    {
                        var wallRect = new Rectangle { Width = _cellSize - 2, Height = _cellSize - 2, Fill = _wallBrush };
                        Canvas.SetLeft(wallRect, px + 1);
                        Canvas.SetTop(wallRect, py + 1);
                        _canvas.Children.Add(wallRect);
                    }
                }
            }

            if (_player.CurrentPath != null)
            {
                foreach (var (px, py) in _player.CurrentPath)
                {
                    var rect = new Rectangle
                    {
                        Width = _cellSize * 0.5,
                        Height = _cellSize * 0.5,
                        Fill = _pathBrush
                    };
                    Canvas.SetLeft(rect, px * _cellSize + _cellSize * 0.25);
                    Canvas.SetTop(rect, py * _cellSize + _cellSize * 0.25);
                    _canvas.Children.Add(rect);
                }
            }

            double ps = _cellSize * 0.8;
            var playerRect = new Rectangle
            {
                Width = ps,
                Height = ps,
                Fill = _playerBrush
            };
            Canvas.SetLeft(playerRect, playerPx + (_cellSize - ps) / 2);
            Canvas.SetTop(playerRect, playerPy + (_cellSize - ps) / 2);
            _canvas.Children.Add(playerRect);

            if (!starCollected)
            {
                var starRect = new Rectangle
                {
                    Width = _cellSize * 0.7,
                    Height = _cellSize * 0.7,
                    Fill = Brushes.Yellow
                };
                Canvas.SetLeft(starRect, _starPos.x * _cellSize + _cellSize * 0.15);
                Canvas.SetTop(starRect, _starPos.y * _cellSize + _cellSize * 0.15);
                _canvas.Children.Add(starRect);
            }

            if (!_fullLightOn)
            {
                int playerCellX = _player.X;
                int playerCellY = _player.Y;

                for (int x = 0; x < _cols; x++)
                {
                    for (int y = 0; y < _rows; y++)
                    {
                        int dx = Math.Abs(x - playerCellX);
                        int dy = Math.Abs(y - playerCellY);
                        if (dx + dy > _fogRadius)
                        {
                            var fogRect = new Rectangle
                            {
                                Width = _cellSize,
                                Height = _cellSize,
                                Fill = new SolidColorBrush(Color.FromRgb(0, 0, 0))
                            };
                            Canvas.SetLeft(fogRect, x * _cellSize);
                            Canvas.SetTop(fogRect, y * _cellSize);
                            _canvas.Children.Add(fogRect);
                        }
                    }
                }
            }
        }
    }
}
