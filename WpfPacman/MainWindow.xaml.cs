using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Shapes;
using WpfPacman.Enums;
using WpfPacman.Objects;
using static System.Formats.Asn1.AsnWriter;
using System.Windows.Media.Imaging;
using System.Reflection.Emit;
using System.Runtime.InteropServices.JavaScript;

namespace WpfPacman
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private LevelBuilder levelBuilder;
        public bool goLeft, goRight, goDown, goUp;
        public bool noLeft, noRight, noDown, noUp;
        public int speed = 8;
        public int ghostSpeed = 10;
        public int ghostMoveStep = 160;
        public int currentGhostStep;
        public int score = 0;
        private int levelNumber = 1;
        private int numberOfCoins;
        Rectangle pacman;
        DispatcherTimer gameTimer = new DispatcherTimer();
        public Rect pacmanHitBox;

        public MainWindow()
        {
            InitializeComponent();
            levelBuilder = new LevelBuilder();
            NewLevel(30, 30, 30, 30);
        }

        private void NewLevel(int characterWidth, int characterHeight, int pacmanLeft, int pacmanTop)
        {
            MyCanvas.Children.Clear();
            pacman = new()
            {
                Name = "pacman",
                Height = characterHeight,
                Width = characterWidth,
                Fill = Brushes.Yellow
            };
            MyCanvas.Children.Add(pacman);
            Canvas.SetLeft(pacman, pacmanLeft);
            Canvas.SetTop(pacman, pacmanTop);
            numberOfCoins = levelBuilder.LevelSetUp(MyCanvas, pacman, levelNumber);
            GameSetUp();
        }
        private void GameSetUp()
        {
            MyCanvas.Focus();
            gameTimer.Tick += GameLoop;
            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            gameTimer.Start();
            currentGhostStep = ghostMoveStep;

            ImageBrush pacmanImage = new()
            {
                ImageSource = new BitmapImage(new Uri("pack://application:,,,/images/pacman.jpg"))
            };
            pacman.Fill = pacmanImage;

            foreach (var canvasChild in MyCanvas.Children)
            {
                if (canvasChild is not Rectangle rectangle)
                    continue;

                if (rectangle.Tag is not null && ((string)rectangle.Tag) == "ghost")
                {
                    ImageBrush ghost = new()
                    {
                        ImageSource = new BitmapImage(new Uri($"pack://application:,,,/images/{rectangle.Name}.jpg"))
                    };
                    rectangle.Fill = ghost;
                }
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Left && noLeft == false)
            {
                goRight = goUp = goDown = false;
                noRight = noUp = noDown = false;
                goLeft = true;
                pacman.RenderTransform = new RotateTransform(-180, pacman.Width / 2, pacman.Height / 2);
            }
            if (e.Key == Key.Right && noRight == false)
            {
                noLeft = noUp = noDown = false;
                goLeft = goUp = goDown = false;
                goRight = true;
                pacman.RenderTransform = new RotateTransform(0, pacman.Width / 2, pacman.Height / 2);
            }
            if (e.Key == Key.Up && noUp == false)
            {
                noRight = noDown = noLeft = false;
                goRight = goDown = goLeft = false;
                goUp = true;
                pacman.RenderTransform = new RotateTransform(-90, pacman.Width / 2, pacman.Height / 2);
            }
            if (e.Key == Key.Down && noDown == false)
            {
                noUp = noLeft = noRight = false;
                goUp = goLeft = goRight = false;
                goDown = true;
                pacman.RenderTransform = new RotateTransform(90, pacman.Width / 2, pacman.Height / 2);
            }
            if (e.Key==Key.Escape)
            {
                Application.Current.Shutdown();
            }
        }


        private void GameLoop(object sender, EventArgs e)
        {
            txtScore.Content = "Score: " + score;

            if (goRight)
            {
                Canvas.SetLeft(pacman, Canvas.GetLeft(pacman) + speed);
            }
            if (goLeft)
            {
                Canvas.SetLeft(pacman, Canvas.GetLeft(pacman) - speed);
            }
            if (goUp)
            {
                Canvas.SetTop(pacman, Canvas.GetTop(pacman) - speed);
            }
            if (goDown)
            {
                Canvas.SetTop(pacman, Canvas.GetTop(pacman) + speed);
            }

            if (goDown && Canvas.GetTop(pacman) + 80 > Application.Current.MainWindow.Height)
            {
                noDown = true;
                goDown = false;
            }
            if (goUp && Canvas.GetTop(pacman) < 1)
            {
                noUp = true;
                goUp = false;
            }
            if (goLeft && Canvas.GetLeft(pacman) - 10 < 1)
            {
                noLeft = true;
                goLeft = false;
            }
            if (goRight && Canvas.GetLeft(pacman) + 70 > Application.Current.MainWindow.Width)
            {
                noRight = true;
                goRight = false;
            }
            pacmanHitBox = new Rect(Canvas.GetLeft(pacman), Canvas.GetTop(pacman), pacman.Width, pacman.Height);

            foreach (var x in MyCanvas.Children.OfType<Rectangle>())
            {
                Rect hitBox = new Rect(Canvas.GetLeft(x), Canvas.GetTop(x), x.Width, x.Height);

                if ((string)x.Tag == "wall")
                {
                    if (goLeft == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetLeft(pacman, Canvas.GetLeft(pacman) + 10);
                        noLeft = true;
                        goLeft = false;
                    }
                    if (goRight == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetLeft(pacman, Canvas.GetLeft(pacman) - 10);
                        noRight = true;
                        goRight = false;
                    }
                    if (goDown == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetTop(pacman, Canvas.GetTop(pacman) - 10);
                        noDown = true;
                        goDown = false;
                    }
                    if (goUp == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetTop(pacman, Canvas.GetTop(pacman) + 10);
                        noUp = true;
                        goUp = false;
                    }
                }

                if ((string)x.Tag == "coin")
                {
                    if (pacmanHitBox.IntersectsWith(hitBox) && x.Visibility == Visibility.Visible)
                    {
                        x.Visibility = Visibility.Hidden;
                        score++;
                    }
                }

                if ((string)x.Tag == "ghost")
                {
                    if (pacmanHitBox.IntersectsWith(hitBox))
                    {
                        GameOver();
                    }
                    if (x.Name.ToString() == "orange")
                    {
                        Canvas.SetLeft(x, Canvas.GetLeft(x) - ghostSpeed);
                    }
                    else
                    {
                        Canvas.SetLeft(x, Canvas.GetLeft(x) + ghostSpeed);
                    }
                    currentGhostStep--;
                    if (currentGhostStep < 1)
                    {
                        currentGhostStep = ghostMoveStep;
                        ghostSpeed = -ghostSpeed;
                    }
                }
            }
            if (score == 5)
            {
                LevelWin();
                NewLevel(30, 30, 50, 104);
            }
        }
        private void LevelWin()
        {
            gameTimer.Stop();
            MessageBox.Show("You Win, you collected all of the coins");
            levelNumber++;
            score = 0;
        }

        private void GameOver()
        {
            gameTimer.Stop();
            MessageBox.Show("Ghosts got you, click ok to play again");
            System.Diagnostics.Process.Start(Application.ResourceAssembly.Location);
            Application.Current.Shutdown();
        }
    }
}