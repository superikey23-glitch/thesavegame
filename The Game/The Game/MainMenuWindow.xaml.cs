using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace TheGame
{
    public partial class MainMenuWindow : Window
    {
        private int selectedDifficulty = 1;
        private int starScore = 0;
        private int deleteKeyCount = 0;

        public MainMenuWindow()
        {
            InitializeComponent();
            UpdateDifficultyVisuals();
            ScoreText.Text = starScore.ToString();
        }

        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            int mazeScale = selectedDifficulty; // 1,4,8
            if (selectedDifficulty == 2) mazeScale = 4;
            else if (selectedDifficulty == 3) mazeScale = 8;

            var game = new MainWindow(mazeScale, starScore);
            game.Show();
            this.Close();
        }

        private void DiffBox_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender == DiffBox1) selectedDifficulty = 1;
            else if (sender == DiffBox2) selectedDifficulty = 2;
            else if (sender == DiffBox3) selectedDifficulty = 3;

            UpdateDifficultyVisuals();
        }

        private void UpdateDifficultyVisuals()
        {
            DiffBox1.Background = (selectedDifficulty == 1) ? Brushes.Cyan : Brushes.Transparent;
            DiffBox2.Background = (selectedDifficulty == 2) ? Brushes.Cyan : Brushes.Transparent;
            DiffBox3.Background = (selectedDifficulty == 3) ? Brushes.Cyan : Brushes.Transparent;
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.D6) deleteKeyCount++;
            if (deleteKeyCount >= 3)
            {
                DeletePopup.Visibility = Visibility.Visible;
                deleteKeyCount = 0;
            }
        }

        private void DeleteYes_Click(object sender, RoutedEventArgs e)
        {
            starScore = 0;
            ScoreText.Text = starScore.ToString();
            DeletePopup.Visibility = Visibility.Collapsed;
        }

        private void DeleteNo_Click(object sender, RoutedEventArgs e)
        {
            DeletePopup.Visibility = Visibility.Collapsed;
        }
    }
}
