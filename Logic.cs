using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace saper
{
    class Logic : Core
    {
        private Image[,] tileMap;
        private bool[,] isClicked;
        public Logic() {
            tileMap = new Image[,] { };
            isClicked = new bool[,] { };
        }

        private void UncoverCore(int[] coords)
        {
            coords[0]++;
            coords[1]++;

        }
        public void Uncover(object s, EventArgs? e = null)
        {
            UncoverCore(((TileData)((Image)s).Tag).Coordinates);
        }
        public Logic(Image[,] tileMap, int[,] tileData, int[][] bombs, int[] clickCoords)
        {
            // assign numbers to tileData based on bomb proximity
            for(int i = 0; i < bombs.Length; i++)
                for (int j = bombs[i][0] - 1; j < bombs[i][0] + 1; j++)
                    for(int k = bombs[i][1] - 1; j < bombs[i][1] + 1; k++)
                    {
                        if (i == bombs[i][0] && j == bombs[i][1])
                            continue;
                        tileData[i, j]++;
                    }

            isClicked = new bool[tileMap.GetLength(0) - 2, tileMap.GetLength(1) - 2]; // given the padding is not considered

        }
    }
}
