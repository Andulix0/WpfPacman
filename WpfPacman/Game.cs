using System;
using System.Collections.Generic;
using System.Windows.Shapes;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace WpfPacman
{
    public class Game
    {
        public void GameSetUp(Canvas canvas)
        {
            //Level level = JsonSerializer.Deserialize()

            Level level1 = new();

            //walls
            foreach (var wall in level1.Walls)
            {
                Rectangle rectangle = new Rectangle() { Height = wall.Height, Width = wall.Width };
                canvas.Children.Add(rectangle);
                Canvas.SetLeft(rectangle, wall.Left);
            }
        }
    }
}
