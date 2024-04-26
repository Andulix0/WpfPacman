using WpfPacman.Enums;
using WpfPacman.Objects;

namespace WpfPacman
{
    /// <summary>
    /// Informace o objektech nutné pro vytvoření hrací plochy.
    /// </summary>
    public class Level
    {
        // walls
        public List<Wall> Walls { get; set; }
        public Color WallColor { get; set; }
        public byte WallStrokeThickness { get; set; }

        // coins
        public List<Coin> Coins { get; set; }
        public Color CoinColor { get; set; }
        public int CoinWidth { get; set; }
        public int CoinHeight { get; set; }

        // characters
        public List<Character> Ghosts { get; set; }
        public int PacmanLeft {  get; set; }

        public int PacmanTop { get; set; }
        public int CharacterWidth { get; set; }
        public int CharacterHeight { get; set; }
    }
}
