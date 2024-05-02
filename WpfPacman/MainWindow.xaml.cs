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
            // this function will run when the program loads
            MyCanvas.Focus(); // set my canvas as the main focus for the program
            gameTimer.Tick += GameLoop; // link the game loop event to the time tick
            gameTimer.Interval = TimeSpan.FromMilliseconds(20); // set time to tick every 20 milliseconds
            gameTimer.Start(); // start the time
            currentGhostStep = ghostMoveStep; // set current ghost step to the ghost move step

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
                // if the left key is down and the boolean noLeft is set to false
                goRight = goUp = goDown = false; // set rest of the direction booleans to false
                noRight = noUp = noDown = false; // set rest of the restriction boolean to false
                goLeft = true; // set go left true
                pacman.RenderTransform = new RotateTransform(-180, pacman.Width / 2, pacman.Height / 2); // rotate the pac man image to face left
            }
            if (e.Key == Key.Right && noRight == false)
            {
                // if the right key pressed and no right boolean is false
                noLeft = noUp = noDown = false; // set rest of the direction boolean to false
                goLeft = goUp = goDown = false; // set rest of the restriction boolean to false
                goRight = true; // set go right to true
                pacman.RenderTransform = new RotateTransform(0, pacman.Width / 2, pacman.Height / 2); // rotate the pac man image to face right
            }
            if (e.Key == Key.Up && noUp == false)
            {
                // if the up key is pressed and no up is set to false
                noRight = noDown = noLeft = false; // set rest of the direction boolean to false
                goRight = goDown = goLeft = false; // set rest of the restriction boolean to false
                goUp = true; // set go up to true
                pacman.RenderTransform = new RotateTransform(-90, pacman.Width / 2, pacman.Height / 2); // rotate the pac man character to face up
            }
            if (e.Key == Key.Down && noDown == false)
            {
                // if the down key is press and the no down boolean is false
                noUp = noLeft = noRight = false; // set rest of the direction boolean to false
                goUp = goLeft = goRight = false; // set rest of the restriction boolean to false
                goDown = true; // set go down to true
                pacman.RenderTransform = new RotateTransform(90, pacman.Width / 2, pacman.Height / 2); // rotate the pac man character to face down
            }
        }

        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    Level level1 = new Level()
        //    {
        //        Walls =
        //        [new Wall() { Height = 20, Width = 578, Left = 142, Top = 70 },
        //            new Wall() { Height = 20, Width = 402, Left = 231, Top = 159 },
        //            new Wall() { Height = 20, Width = 124, Left = 142, Top = 339 },
        //            new Wall() { Height = 20, Width = 124, Left = 142, Top = 467 },
        //            new Wall() { Height = 20, Width = 124, Left = 596, Top = 467 },
        //            new Wall() { Height = 20, Width = 124, Left = 596, Top = 339 },
        //            new Wall() { Height = 187, Width = 20, Left = 142, Top = 155 },
        //            new Wall() { Height = 187, Width = 20, Left = 700, Top = 155 },
        //            new Wall() { Height = 109, Width = 20, Left = 613, Top = 178 },
        //            new Wall() { Height = 109, Width = 20, Left = 231, Top = 178 },
        //            new Wall() { Height = 82, Width = 20, Left = 142, Top = 485 },
        //            new Wall() { Height = 82, Width = 20, Left = 700, Top = 485 },
        //            new Wall() { Height = 82, Width = 76, Left = 395, Top = 487 }
        //        ],
        //        WallColor = Enums.Color.Aqua,
        //        WallStrokeThickness = 3,
        //        Coins =
        //        [new Coin() { Left = 204, Top = 134 },
        //            new Coin() { Left = 160, Top = 134 },
        //            new Coin() { Left = 278, Top = 134 },
        //            new Coin() { Left = 241, Top = 134 },
        //            new Coin() { Left = 378, Top = 134 },
        //            new Coin() { Left = 325, Top = 134 },
        //            new Coin() { Left = 482, Top = 134 },
        //            new Coin() { Left = 421, Top = 134 },
        //            new Coin() { Left = 266, Top = 248 },
        //            new Coin() { Left = 266, Top = 200 },
        //            new Coin() { Left = 298, Top = 248 },
        //            new Coin() { Left = 298, Top = 200 },
        //            new Coin() { Left = 325, Top = 248 },
        //            new Coin() { Left = 325, Top = 200 },
        //            new Coin() { Left = 357, Top = 248 },
        //            new Coin() { Left = 357, Top = 200 },
        //            new Coin() { Left = 383, Top = 248 },
        //            new Coin() { Left = 383, Top = 200 },
        //            new Coin() { Left = 410, Top = 248 },
        //            new Coin() { Left = 410, Top = 200 },
        //            new Coin() { Left = 437, Top = 248 },
        //            new Coin() { Left = 437, Top = 200 },
        //            new Coin() { Left = 469, Top = 248 },
        //            new Coin() { Left = 469, Top = 200 },
        //            new Coin() { Left = 497, Top = 248 },
        //            new Coin() { Left = 497, Top = 200 },
        //            new Coin() { Left = 529, Top = 248 },
        //            new Coin() { Left = 529, Top = 200 },
        //            new Coin() { Left = 556, Top = 248 },
        //            new Coin() { Left = 556, Top = 200 },
        //            new Coin() { Left = 588, Top = 248 },
        //            new Coin() { Left = 588, Top = 200 },
        //            new Coin() { Left = 187, Top = 49 },
        //            new Coin() { Left = 143, Top = 49 },
        //            new Coin() { Left = 261, Top = 49 },
        //            new Coin() { Left = 224, Top = 49 },
        //            new Coin() { Left = 361, Top = 49 },
        //            new Coin() { Left = 308, Top = 49 },
        //            new Coin() { Left = 465, Top = 49 },
        //            new Coin() { Left = 404, Top = 49 },
        //            new Coin() { Left = 557, Top = 49 },
        //            new Coin() { Left = 520, Top = 49 },
        //            new Coin() { Left = 657, Top = 49 },
        //            new Coin() { Left = 604, Top = 49 },
        //            new Coin() { Left = 700, Top = 49 },
        //            new Coin() { Left = 530, Top = 134 },
        //            new Coin() { Left = 634, Top = 134 },
        //            new Coin() { Left = 574, Top = 134 },
        //            new Coin() { Left = 187, Top = 404 },
        //            new Coin() { Left = 143, Top = 404 },
        //            new Coin() { Left = 261, Top = 404 },
        //            new Coin() { Left = 224, Top = 404 },
        //            new Coin() { Left = 361, Top = 404 },
        //            new Coin() { Left = 308, Top = 404 },
        //            new Coin() { Left = 465, Top = 404 },
        //            new Coin() { Left = 404, Top = 404 },
        //            new Coin() { Left = 557, Top = 404 },
        //            new Coin() { Left = 520, Top = 404 },
        //            new Coin() { Left = 657, Top = 404 },
        //            new Coin() { Left = 604, Top = 404 },
        //            new Coin() { Left = 700, Top = 404 },
        //            new Coin() { Left = 504, Top = 544 },
        //            new Coin() { Left = 504, Top = 510 },
        //            new Coin() { Left = 531, Top = 544 },
        //            new Coin() { Left = 531, Top = 510 },
        //            new Coin() { Left = 563, Top = 544 },
        //            new Coin() { Left = 563, Top = 510 },
        //            new Coin() { Left = 592, Top = 544 },
        //            new Coin() { Left = 592, Top = 510 },
        //            new Coin() { Left = 619, Top = 544 },
        //            new Coin() { Left = 619, Top = 510 },
        //            new Coin() { Left = 651, Top = 544 },
        //            new Coin() { Left = 651, Top = 510 },
        //            new Coin() { Left = 204, Top = 544 },
        //            new Coin() { Left = 204, Top = 510 },
        //            new Coin() { Left = 230, Top = 544 },
        //            new Coin() { Left = 230, Top = 510 },
        //            new Coin() { Left = 262, Top = 544 },
        //            new Coin() { Left = 262, Top = 510 },
        //            new Coin() { Left = 292, Top = 544 },
        //            new Coin() { Left = 292, Top = 510 },
        //            new Coin() { Left = 318, Top = 544 },
        //            new Coin() { Left = 318, Top = 510 },
        //            new Coin() { Left = 350, Top = 544 },
        //            new Coin() { Left = 350, Top = 510 }
        //        ],
        //        CoinColor = Enums.Color.Gold,
        //        CoinHeight = 10,
        //        CoinWidth = 10,
        //        Ghosts =
        //        [new Character() { Color = Enums.Color.Orange, Left = 651, Top = 104 },
        //         new Character() { Color = Enums.Color.Pink, Left = 173, Top = 404 },
        //         new Character() { Color = Enums.Color.Red, Left = 173, Top = 29}
        //        ],
               
        //        CharacterHeight = 30,
        //        CharacterWidth = 30,
               
        //    };

        //    string jsonLevel1 = JsonSerializer.Serialize(level1);
        //    File.WriteAllText("level1.json", jsonLevel1);
        //}
        
        private void GameLoop( object sender, EventArgs e)
        {
            // this is the game loop event, this event will control all of the movements, outcome, collision and score for the game
            txtScore.Content = "Score: " + score; // show the scoreo to the txtscore label. 
            // start moving the character in the movement directions
            if (goRight)
            {
                // if go right boolean is true then move pac man to the right direction by adding the speed to the left 
                Canvas.SetLeft(pacman, Canvas.GetLeft(pacman) + speed);
            }
            if (goLeft)
            {
                // if go left boolean is then move pac man to the left direction by deducting the speed from the left
                Canvas.SetLeft(pacman, Canvas.GetLeft(pacman) - speed);
            }
            if (goUp)
            {
                // if go up boolean is true then deduct the speed integer from the top position of the pac man
                Canvas.SetTop(pacman, Canvas.GetTop(pacman) - speed);
            }
            if (goDown)
            {
                // if go down boolean is true then add speed integer value to the pac man top position
                Canvas.SetTop(pacman, Canvas.GetTop(pacman) + speed);
            }
            // end the movement 
            // restrict the movement
            if (goDown && Canvas.GetTop(pacman) + 80 > Application.Current.MainWindow.Height)
            {
                // if pac man is moving down the position of pac man is grater than the main window height then stop down movement
                noDown = true;
                goDown = false;
            }
            if (goUp && Canvas.GetTop(pacman) < 1)
            {
                // is pac man is moving and position of pac man is less than 1 then stop up movement
                noUp = true;
                goUp = false;
            }
            if (goLeft && Canvas.GetLeft(pacman) - 10 < 1)
            {
                // if pac man is moving left and pac man position is less than 1 then stop moving left
                noLeft = true;
                goLeft = false;
            }
            if (goRight && Canvas.GetLeft(pacman) + 70 > Application.Current.MainWindow.Width)
            {
                // if pac man is moving right and pac man position is greater than the main window then stop moving right
                noRight = true;
                goRight = false;
            }
            pacmanHitBox = new Rect(Canvas.GetLeft(pacman), Canvas.GetTop(pacman), pacman.Width, pacman.Height); // asssign the pac man hit box to the pac man rectangle
            // below is the main game loop that will scan through all of the rectangles available inside of the game
            foreach (var x in MyCanvas.Children.OfType<Rectangle>())
            {
                // loop through all of the rectangles inside of the game and identify them using the x variable
                Rect hitBox = new Rect(Canvas.GetLeft(x), Canvas.GetTop(x), x.Width, x.Height); // create a new rect called hit box for all of the available rectangles inside of the game
                // find the walls, if any of the rectangles inside of the game has the tag wall inside of it
                if ((string)x.Tag == "wall")
                {
                    // check if we are colliding with the wall while moving left if true then stop the pac man movement
                    if (goLeft == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetLeft(pacman, Canvas.GetLeft(pacman) + 10);
                        noLeft = true;
                        goLeft = false;
                    }
                    // check if we are colliding with the wall while moving right if true then stop the pac man movement
                    if (goRight == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetLeft(pacman, Canvas.GetLeft(pacman) - 10);
                        noRight = true;
                        goRight = false;
                    }
                    // check if we are colliding with the wall while moving down if true then stop the pac man movement
                    if (goDown == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetTop(pacman, Canvas.GetTop(pacman) - 10);
                        noDown = true;
                        goDown = false;
                    }
                    // check if we are colliding with the wall while moving up if true then stop the pac man movement
                    if (goUp == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetTop(pacman, Canvas.GetTop(pacman) + 10);
                        noUp = true;
                        goUp = false;
                    }
                }
                // check if the any of the rectangles has a coin tag inside of them
                if ((string)x.Tag == "coin")
                {
                    // if pac man collides with any of the coin and coin is still visible to the screen
                    if (pacmanHitBox.IntersectsWith(hitBox) && x.Visibility == Visibility.Visible)
                    {
                        // set the coin visiblity to hidden
                        x.Visibility = Visibility.Hidden;
                        // add 1 to the score
                        score++;
                    }
                }
                // if any rectangle has the tag ghost inside of it
                if ((string)x.Tag == "ghost")
                {
                    // check if pac man collides with the ghost 
                    if (pacmanHitBox.IntersectsWith(hitBox))
                    {
                        // if collision has happened, then end the game by calling the game over function and passing in the message
                        GameOver();
                    }
                    // if there is a rectangle called orange guy in the game
                    if (x.Name.ToString() == "orange")
                    {
                        // move that rectangle to towards the left of the screen
                        Canvas.SetLeft(x, Canvas.GetLeft(x) - ghostSpeed);
                    }
                    else
                    {
                        // other ones can move towards the right of the screen
                        Canvas.SetLeft(x, Canvas.GetLeft(x) + ghostSpeed);
                    }
                    // reduce one from the current ghost step integer
                    currentGhostStep--;
                    // if the current ghost step integer goes below 1 
                    if (currentGhostStep < 1)
                    {
                        // reset the current ghost step to the ghost move step value
                        currentGhostStep = ghostMoveStep;
                        // reverse the ghost speed integer
                        ghostSpeed = -ghostSpeed;
                    }
                }
            }
            // if the player collected 85 coins in the game
            if (score == 5)
            {
                // show game over function with the you win message
                LevelWin();
                NewLevel(30, 30, 50, 104);
            }
        }
        private void LevelWin()
        {
            gameTimer.Stop(); // stop the game timer
            MessageBox.Show("You Win, you collected all of the coins", "The Pac Man Game WPF MOO ICT");
            levelNumber++;
            score = 0;
        }
        
        private void GameOver()
        {
            // inside the game over function we passing in a string to show the final message to the game
            gameTimer.Stop(); // stop the game timer
            MessageBox.Show("Ghosts got you, click ok to play again", "The Pac Man Game WPF MOO ICT"); // show a mesage box with the message that is passed in this function
            // when the player clicks ok on the message box
            // restart the application
            System.Diagnostics.Process.Start(Application.ResourceAssembly.Location);
            Application.Current.Shutdown();
        }
    }



    // zde pouze vytvářet instance tříd a volat metody - co nejméně kódu
}
