using System.Windows;

namespace WpfPacman.Objects
{
    public class Coin : ObjectBase
    {
        public bool IsVisible { get; private set; }
        public int ScoreValue { get; private set; }

        public void CollectCoin()
        {
            IsVisible = false;
            Rectangle.Visibility = Visibility.Hidden;
        }
    }
}
