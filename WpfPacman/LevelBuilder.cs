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
    public class LevelBuilder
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
