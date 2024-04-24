using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using WpfPacman.Objects;
using static System.Formats.Asn1.AsnWriter;

namespace WpfPacman
{
    public class Game
    {
        private const string level1FilePath = "level1.json";
        private Level? level1;
        public bool goLeft, goRight, goDown, goUp;
        public bool noLeft, noRight, noDown, noUp;
        public int speed = 8;
        public int ghostSpeed = 10; 
        public int ghostMoveStep = 160; 
        public int currentGhostStep; 
        public int score = 0;
        DispatcherTimer gameTimer = new DispatcherTimer();
        public Rect pacmanHitBox;
        public void GameSetUp(Canvas canvas)
        {             
            // načíst vstupní data
            if (File.Exists(level1FilePath))
            {
                string level1String = File.ReadAllText(level1FilePath);
                level1 = JsonSerializer.Deserialize<Level>(level1String);
            }

            if (level1 is null)
                throw new InvalidDataException($"The '{level1FilePath}' file is in incorrect format.");

            // vytvořit zdi
            foreach (var wall in level1.Walls)
            {
                Rectangle rectangle = new()
                {
                    Tag = "wall",
                    Height = wall.Height,
                    Width = wall.Width,
                    StrokeThickness = level1.WallStrokeThickness,
                    Stroke = GetBrush(level1.WallColor)
                };
                canvas.Children.Add(rectangle);
                Canvas.SetLeft(rectangle, wall.Left);
                Canvas.SetTop(rectangle, wall.Top);
            }

            // vytvořit mince
            foreach (var coin in level1.Coins)
            {
                Rectangle rectangle = new()
                {
                    Tag = "coin",
                    Height = level1.CoinHeight,
                    Width = level1.CoinWidth,
                    Fill = GetBrush(level1.CoinColor)
                };
                canvas.Children.Add(rectangle);
                Canvas.SetLeft(rectangle, coin.Left);
                Canvas.SetTop(rectangle, coin.Top);
            }

            // vytvořit duchy
            foreach (var ghost in level1.Ghosts)
            {
                Rectangle rectangle = new()
                {
                    Tag = "ghost",
                    Height = level1.CharacterHeight,
                    Width = level1.CharacterWidth,
                    Fill = GetBrush(ghost.Color)
                };
                canvas.Children.Add(rectangle);
                Canvas.SetLeft(rectangle, ghost.Left);
                Canvas.SetTop(rectangle, ghost.Top);
            }

            // vytvořit Pacmana
            if (level1.Pacman != null)
            {
                Rectangle rectangle1 = new()
                {
                    Height = level1.CharacterHeight,
                    Width = level1.CharacterWidth,
                    Fill = GetBrush(level1.Pacman.Color)
                };
                canvas.Children.Add(rectangle1);
                Canvas.SetLeft(rectangle1, level1.Pacman.Left);
                Canvas.SetTop(rectangle1, level1.Pacman.Top);
            }

        }
        public void GameLoop(object sender, EventArgs e)
        {
            
            txtScore.Content = "Score: " + score; // show the scoreo to the txtscore label. 
           
                if (goRight)
                {
                    // if go right boolean is true then move pac man to the right direction by adding the speed to the left 
                    Canvas.SetLeft(level1.Pacman, Canvas.GetLeft(Game.Pacman) + speed);
                } 



            if (goLeft)
            {
                // if go left boolean is then move pac man to the left direction by deducting the speed from the left
                Canvas.SetLeft(level1.Pacman, Canvas.GetLeft(Pacman) - speed);
            }
            if (goUp)
            {
                // if go up boolean is true then deduct the speed integer from the top position of the pac man
                Canvas.SetTop(level1.Pacman, Canvas.GetTop(pacman) - speed);
            }
            if (goDown)
            {
                // if go down boolean is true then add speed integer value to the pac man top position
                Canvas.SetTop(level1.Pacman, Canvas.GetTop(pacman) + speed);
            }
            // end the movement 
            // restrict the movement
            if (goDown && Canvas.GetTop(Pacman) + 80 > Application.Current.MainWindow.Height)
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
            foreach (var x in Canvas.Children.OfType<Rectangle>())
            {
                // loop through all of the rectangles inside of the game and identify them using the x variable
                Rect hitBox = new Rect(Canvas.GetLeft(x), Canvas.GetTop(x), x.Width, x.Height); // create a new rect called hit box for all of the available rectangles inside of the game
                // find the walls, if any of the rectangles inside of the game has the tag wall inside of it
                if ((string)x.Tag == "wall")
                {
                    // check if we are colliding with the wall while moving left if true then stop the pac man movement
                    if (goLeft == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetLeft(level1.Pacman, Canvas.GetLeft(pacman) + 10);
                        noLeft = true;
                        goLeft = false;
                    }
                    // check if we are colliding with the wall while moving right if true then stop the pac man movement
                    if (goRight == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetLeft(level1.Pacman, Canvas.GetLeft(pacman) - 10);
                        noRight = true;
                        goRight = false;
                    }
                    // check if we are colliding with the wall while moving down if true then stop the pac man movement
                    if (goDown == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetTop(level1.Pacman, Canvas.GetTop(pacman) - 10);
                        noDown = true;
                        goDown = false;
                    }
                    // check if we are colliding with the wall while moving up if true then stop the pac man movement
                    if (goUp == true && pacmanHitBox.IntersectsWith(hitBox))
                    {
                        Canvas.SetTop(level1.Pacman, Canvas.GetTop(pacman) + 10);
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
                        GameOver("Ghosts got you, click ok to play again");
                    }
                    // if there is a rectangle called orange guy in the game
                    if (x.Name.ToString() == "orangeGuy")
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
            if (score == 85)
            {
                // show game over function with the you win message
                GameOver("You Win, you collected all of the coins");
            }
        }



        private SolidColorBrush GetBrush(Enums.Color color)
            => color switch
            {
                Enums.Color.Red => Brushes.Red,
                Enums.Color.Orange => Brushes.Orange,
                Enums.Color.Pink => Brushes.Pink,
                Enums.Color.Aqua => Brushes.Aqua,
                Enums.Color.Yellow => Brushes.Yellow,
                Enums.Color.Gold => Brushes.Gold,
                _ => Brushes.White
            };
    }
}
