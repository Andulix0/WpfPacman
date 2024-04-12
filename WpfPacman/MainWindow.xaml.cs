using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using WpfPacman.Enums;
using WpfPacman.Objects;

namespace WpfPacman
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Level level = new Level()
            {
                Walls =
                [ new Wall() { Height = 20, Width = 20, Left = 50, Top = 40}
                ],
                WallColor = Color.Red,
                WallStrokeThickness = 3
            };

            string jsonLevel = JsonSerializer.Serialize(level);
            File.WriteAllText("level1.json", jsonLevel);
        }

        // zde pouze vytvářet instance tříd a volat metody - co nejméně kódu
    }
}