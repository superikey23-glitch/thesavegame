using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Pr16algo
{
    public partial class MainWindow : Window
    {
        private int[,] maze;
        private int mazeWidth = 31;
        private int mazeHeight = 31;
        private readonly Random rnd = new Random();

        private int playerX;
        private int playerY;
        private int starX;
        private int starY;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            GenerateMaze();
            PlacePlayer();
            PlaceStar();

            DrawMaze();

            PlayButton.Visibility = Visibility.Collapsed;
            DiffBox1.Visibility = Visibility.Collapsed;
            DiffBox2.Visibility = Visibility.Collapsed;
            DiffBox3.Visibility = Visibility.Collapsed;

            MazeImage.Visibility = Visibility.Visible;

            this.Focus();
        }

        private void GenerateMaze()
        {
            maze = new int[mazeHeight, mazeWidth];

            for (int y = 0; y < mazeHeight; y++)
            {
                for (int x = 0; x < mazeWidth; x++)
                {
                    maze[y, x] = 1; // wall
                }
            }

            CarveMaze(1, 1);
            AddDeadEnds();   // повышает сложность
        }

        private void CarveMaze(int x, int y)
        {
            maze[y, x] = 0;
            int[] dirs = { 0, 1, 2, 3 };
            Shuffle(dirs);

            foreach (int dir in dirs)
            {
                int nx = x;
                int ny = y;

                switch (dir)
                {
                    case 0: nx = x + 2; break;
                    case 1: nx = x - 2; break;
                    case 2: ny = y + 2; break;
                    case 3: ny = y - 2; break;
                }

                if (nx > 0 && nx < mazeWidth - 1 && ny > 0 && ny < mazeHeight - 1)
                {
                    if (maze[ny, nx] == 1)
                    {
                        maze[(y + ny) / 2, (x + nx) / 2] = 0;
                        CarveMaze(nx, ny);
                    }
                }
            }
        }

        private void AddDeadEnds()
        {
            // больше тупиков ? выше сложность
            for (int i = 0; i < mazeWidth * 10; i++)
            {
                int x = rnd.Next(1, mazeWidth - 2);
                int y = rnd.Next(1, mazeHeight - 2);

                if (maze[y, x] == 1)
                {
                    int open = 0;
                    if (maze[y + 1, x] == 0) open++;
                    if (maze[y - 1, x] == 0) open++;
                    if (maze[y, x + 1] == 0) open++;
                    if (maze[y, x - 1] == 0) open++;

                    if (open == 1)
                        maze[y, x] = 0;
                }
            }
        }

        private void Shuffle(int[] array)
        {
            for (int i = array.Length - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                (array[i], array[j]) = (array[j], array[i]);
            }
        }

        private void PlacePlayer()
        {
            playerX = 1;
            playerY = 1;
        }

        private void PlaceStar()
        {
            while (true)
            {
                int x = rnd.Next(mazeWidth);
                int y = rnd.Next(mazeHeight);

                if (maze[y, x] == 0 && (x != playerX || y != playerY))
                {
                    starX = x;
                    starY = y;
                    return;
                }
            }
        }

        private void DrawMaze()
        {
            int w = (int)MazeImage.ActualWidth;
            int h = (int)MazeImage.ActualHeight;

            if (w == 0 || h == 0) return;

            WriteableBitmap bmp = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgr32, null);

            int cellW = w / mazeWidth;
            int cellH = h / mazeHeight;

            int stride = w * 4;
            byte[] pixels = new byte[h * stride];

            for (int y = 0; y < mazeHeight; y++)
            {
                for (int x = 0; x < mazeWidth; x++)
                {
                    Color c = maze[y, x] == 1 ? Colors.Black : Colors.Cyan;

                    if (x == playerX && y == playerY) c = Colors.Yellow;
                    if (x == starX && y == starY) c = Colors.Magenta;

                    for (int py = 0; py < cellH; py++)
                    {
                        for (int px = 0; px < cellW; px++)
                        {
                            int iy = y * cellH + py;
                            int ix = x * cellW + px;

                            if (iy < h && ix < w)
                            {
                                int index = iy * stride + ix * 4;
                                pixels[index] = c.B;
                                pixels[index + 1] = c.G;
                                pixels[index + 2] = c.R;
                                pixels[index + 3] = 255;
                            }
                        }
                    }
                }
            }

            bmp.WritePixels(new Int32Rect(0, 0, w, h), pixels, stride, 0);
            MazeImage.Source = bmp;
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (MazeImage.Visibility == Visibility.Visible)
                DrawMaze();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            int nx = playerX;
            int ny = playerY;

            switch (e.Key)
            {
                case Key.W: ny--; break;
                case Key.S: ny++; break;
                case Key.A: nx--; break;
                case Key.D: nx++; break;
            }

            if (nx >= 0 && ny >= 0 && nx < mazeWidth && ny < mazeHeight)
            {
                if (maze[ny, nx] == 0)
                {
                    playerX = nx;
                    playerY = ny;

                    if (playerX == starX && playerY == starY)
                    {
                        MessageBox.Show("Поздравляю! Ты нашёл звезду!");
                        GenerateMaze();
                        PlacePlayer();
                        PlaceStar();
                    }

                    DrawMaze();
                }
            }
        }
    }
}
