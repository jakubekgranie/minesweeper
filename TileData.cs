using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace saper
{
    internal class TileData(Image coreTile, Image animationTile, int[] coordinates, int skin) : Core
    {
        private readonly int[] coordinates = coordinates;
        private int skin = skin,
                   value = -1;
        private bool flagged = false;
        private readonly Image coreTile = coreTile,
                               animationTile = animationTile;

        public Image GetCoreTile() { return coreTile; }
        public int[] GetCoordinates() { return coordinates; }

        public int GetSkin() { return skin; }
        public void SetSkin(int skin) { this.skin = skin; }

        public int GetValue() { return value; }
        public void SetValue(int value) { this.value = value; }

        public bool IsFlagged() { return flagged; }
        public void ToggleFlag() { flagged = !flagged; }
    }
}
