using System.Windows.Controls;

namespace saper
{
    internal class Tile(Image coreTile, Image animatedTile, int[] coordinates, int skin) : Core
    {
        private readonly int[] coordinates = coordinates;
        private int skin = skin,
                   value = -1;
        private bool flagged = false;
        private readonly Image coreTile = coreTile,
                               animatedTile = animatedTile;

        public Image GetCoreTile() => coreTile;
        public Image GetAnimatedTile() => animatedTile;
        public int[] GetCoordinates() => coordinates;

        public int GetSkin() => skin;
        public void SetSkin(int skin) => this.skin = skin;

        public int GetValue() => value;
        public void SetValue(int value) => this.value = value;

        public bool IsFlagged() => flagged;
        public void ToggleFlag() => flagged = !flagged;
    }
}
