using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Shapes;
using System.Windows.Media;

namespace NeonMazeRunner
{
    public partial class MainWindow : Window
    {
        private const int GridSize = 25;
        private const int CellSize = 24;
        private const int FogRadius = 4;
        private const double Speed = 8.0;

        private MazeGenerator _mazeGenerator;
        private Player _player;
        private GameRenderer _renderer;
        private DispatcherTimer _gameTimer;

        private double _playerPx;
        private double _playerPy;
        private int _targetX;
        private int _targetY;

        private HashSet<Key> _keysDown = new HashSet<Key>();

        private int _zeroPressCount = 0;
        private DateTime _lastZeroPressTime = DateTime.MinValue;
        private int _eightPressCount = 0;
        private DateTime _lastEightPressTime = DateTime.MinValue;
        private const int TriplePressIntervalMs = 500;
        private bool _fullLightOn = false;

        private (int x, int y) _starPos;
        private bool _starCollected = false;

        private Random _rand = new Random();

        public MainWindow()
        {
            InitializeComponent();
            InitMaze();
        }

        private void InitMaze()
        {
            WinMenu.Visibility = Visibility.Collapsed;
            _mazeGenerator = new MazeGenerator(GridSize, GridSize);
            bool[,] grid = _mazeGenerator.Generate();

            var start = _mazeGenerator.FindFirstOpenCell();
            _player = new Player(start.x, start.y);

            _mazeGenerator.PlaceExit();
            PlaceStar(grid);

            _renderer = new GameRenderer(GameCanvas, grid, CellSize, FogRadius, _player, _mazeGenerator.ExitCell, _starPos);

            GameCanvas.Width = GridSize * CellSize;
            GameCanvas.Height = GridSize * CellSize;

            _playerPx = _player.X * CellSize;
            _playerPy = _player.Y * CellSize;
            _targetX = _player.X;
            _targetY = _player.Y;

            _renderer.RenderAll(_playerPx, _playerPy, _starCollected);

            _gameTimer = new DispatcherTimer();
            _gameTimer.Interval = TimeSpan.FromMilliseconds(16);
            _gameTimer.Tick += GameTick;
            _gameTimer.Start();

            this.KeyDown += Window_KeyDown;
            this.KeyUp += Window_KeyUp;
        }

        private void PlaceStar(bool[,] grid)
        {
            int x, y;
            do
            {
                x = _rand.Next(1, GridSize - 1);
                y = _rand.Next(1, GridSize - 1);
            } while (grid[x, y] || (x == _mazeGenerator.ExitCell.x && y == _mazeGenerator.ExitCell.y));
            _starPos = (x, y);
            _starCollected = false;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            _keysDown.Add(e.Key);

            if (e.Key == Key.D0)
            {
                var now = DateTime.Now;
                if ((now - _lastZeroPressTime).TotalMilliseconds <= TriplePressIntervalMs)
                    _zeroPressCount++;
                else _zeroPressCount = 1;
                _lastZeroPressTime = now;

                if (_zeroPressCount >= 3)
                {
                    var path = FindShortestPath(_player.X, _player.Y, _mazeGenerator.ExitCell.x, _mazeGenerator.ExitCell.y);
                    _player.CurrentPath = path;
                    _zeroPressCount = 0;
                }
            }

            if (e.Key == Key.D8)
            {
                var now = DateTime.Now;
                if ((now - _lastEightPressTime).TotalMilliseconds <= TriplePressIntervalMs)
                    _eightPressCount++;
                else _eightPressCount = 1;
                _lastEightPressTime = now;

                if (_eightPressCount >= 3)
                {
                    _fullLightOn = !_fullLightOn;
                    _eightPressCount = 0;
                }
            }

            if (e.Key == Key.D9)
            {
                _player.CurrentPath = null;
            }
        }

        private void Window_KeyUp(object sender, KeyEventArgs e)
        {
            _keysDown.Remove(e.Key);
        }

        private void GameTick(object sender, EventArgs e)
        {
            if (Math.Abs(_playerPx - _targetX * CellSize) < 0.1 && Math.Abs(_playerPy - _targetY * CellSize) < 0.1)
            {
                int nx = _player.X;
                int ny = _player.Y;

                if (_keysDown.Contains(Key.W) || _keysDown.Contains(Key.Up)) ny--;
                else if (_keysDown.Contains(Key.S) || _keysDown.Contains(Key.Down)) ny++;
                else if (_keysDown.Contains(Key.A) || _keysDown.Contains(Key.Left)) nx--;
                else if (_keysDown.Contains(Key.D) || _keysDown.Contains(Key.Right)) nx++;

                if (_mazeGenerator.IsInside(nx, ny) && !_mazeGenerator.IsWall(nx, ny))
                {
                    _targetX = nx;
                    _targetY = ny;
                    _player.MoveTo(nx, ny);
                }
            }

            double dx = _targetX * CellSize - _playerPx;
            double dy = _targetY * CellSize - _playerPy;

            if (Math.Abs(dx) > 0.1) _playerPx += Math.Sign(dx) * Speed;
            if (Math.Abs(dy) > 0.1) _playerPy += Math.Sign(dy) * Speed;

            // Сбор звезды
            if (!_starCollected && _player.X == _starPos.x && _player.Y == _starPos.y)
            {
                _starCollected = true;
            }

            // Выход
            if (_player.X == _mazeGenerator.ExitCell.x && _player.Y == _mazeGenerator.ExitCell.y)
            {
                ShowWinMenu();
            }

            _renderer.SetFullLight(_fullLightOn);
            _renderer.RenderAll(_playerPx, _playerPy, _starCollected);
        }

        private void ShowWinMenu()
        {
            WinMenu.Visibility = Visibility.Visible;

            if (_starCollected)
            {
                WinText.Foreground = Brushes.Yellow; // хорошая концовка
            }
            else
            {
                WinText.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 255)); // неоновый
            }
        }

        private void RetryButton_Click(object sender, RoutedEventArgs e)
        {
            InitMaze();
        }

        private List<(int x, int y)> FindShortestPath(int startX, int startY, int goalX, int goalY)
        {
            bool[,] visited = new bool[_mazeGenerator.Width, _mazeGenerator.Height];
            (int x, int y)[,] parent = new (int x, int y)[_mazeGenerator.Width, _mazeGenerator.Height];
            Queue<(int x, int y)> q = new Queue<(int x, int y)>();
            q.Enqueue((startX, startY));
            visited[startX, startY] = true;

            int[] dx = { 0, 0, -1, 1 };
            int[] dy = { -1, 1, 0, 0 };

            while (q.Count > 0)
            {
                var (x, y) = q.Dequeue();
                if (x == goalX && y == goalY) break;

                for (int i = 0; i < 4; i++)
                {
                    int nx = x + dx[i];
                    int ny = y + dy[i];
                    if (_mazeGenerator.IsInside(nx, ny) && !_mazeGenerator.IsWall(nx, ny) && !visited[nx, ny])
                    {
                        visited[nx, ny] = true;
                        parent[nx, ny] = (x, y);
                        q.Enqueue((nx, ny));
                    }
                }
            }

            List<(int x, int y)> path = new List<(int x, int y)>();
            int cx = goalX, cy = goalY;
            while (cx != startX || cy != startY)
            {
                path.Add((cx, cy));
                (cx, cy) = parent[cx, cy];
            }
            path.Reverse();
            return path;
        }
    }
}
