using System.IO;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using WpfPacman.Objects;

namespace WpfPacman
{
    public class Game
    {
        private const string levelFilePath = "level1.json";
        private Level? level;

        public void GameSetUp(Canvas canvas)
        {
            // načíst vstupní data
            if (File.Exists(levelFilePath))
            {
                string levelString = File.ReadAllText(levelFilePath);
                level = JsonSerializer.Deserialize<Level>(levelString);
            }

            if (level is null)
                throw new InvalidDataException($"The '{levelFilePath}' file is in incorrect format.");

            // vytvořit zdi
            foreach (var wall in level.Walls)
            {
                Rectangle rectangle = new()
                {
                    Tag = "wall",
                    Height = wall.Height,
                    Width = wall.Width,
                    StrokeThickness = level.WallStrokeThickness,
                    Stroke = GetBrush(level.WallColor)
                };
                canvas.Children.Add(rectangle);
                Canvas.SetLeft(rectangle, wall.Left);
                Canvas.SetTop(rectangle, wall.Top);
            }

            // vytvořit mince
            foreach (var coin in level.Coins)
            {
                Rectangle rectangle = new()
                {
                    Tag = "coin",
                    Height = level.CoinHeight,
                    Width = level.CoinWidth,
                    Fill = GetBrush(level.CoinColor)
                };
                canvas.Children.Add(rectangle);
                Canvas.SetLeft(rectangle, coin.Left);
                Canvas.SetTop(rectangle, coin.Top);
            }

            // vytvořit duchy
            foreach (var ghost in level.Ghosts)
            {
                Rectangle rectangle = new()
                {
                    Tag = "ghost",
                    Height = level.CharacterHeight,
                    Width = level.CharacterWidth,
                    Fill = GetBrush(ghost.Color)
                };
                canvas.Children.Add(rectangle);
                Canvas.SetLeft(rectangle, ghost.Left);
                Canvas.SetTop(rectangle, ghost.Top);
            }

            // vytvořit Pacmana
           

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
