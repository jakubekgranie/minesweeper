using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace saper
{
    class Logic : Core
    {
        private readonly TileData[,] tileMap;
        private readonly int biome = 0;

        public void Flag(object s, EventArgs e)
        {
            Image tile = (Image)s;
            TileData tileData = (TileData)tile.Tag;
            string uri;

            tileData.Flagged = !tileData.Flagged; // done early because of events being retoggled
            tile.Tag = tileData;
            
            if (!tileData.Flagged)
            {
                tile.MouseLeftButtonUp += Uncover;
                tile.Style = styles["Tile"] as Style;
                uri = $"pack://application:,,,/tiles/{biomes[biome]}Tile{tileData.Skin}.jpg";
            }
            else
            {
                tile.MouseLeftButtonUp -= Uncover;
                tile.Style = styles["PixelatedImage"] as Style;
                uri = $"pack://application:,,,/tiles/{biomes[biome]}Flag.jpg";
            }
            tile.Source = new BitmapImage(new Uri(uri));
        }
        private void UncoverCore(int[] coords)
        {
            Image tile = tileMap[coords[0], coords[1]];
            TileData tileData = (TileData)tile.Tag;
            if (tileData.Value == 10 || tileData.Flagged) // uncovered or flagged
                return;

            tile.Style = styles["PixelatedImage"] as Style;
            tile.MouseRightButtonUp -= Flag; // prevent reflagging
            if (tileData.Value < 9 && tileData.Value > 0) // number tile
            { 
                tile.Source = new BitmapImage(new Uri($"pack://application:,,,/tiles/{biomes[biome]}UnsafeTile{tileData.Value}.jpg"));
                tileData.Value += 9;
                tile.Tag = tileData;
            }
            else if(tileData.Value == 0) // empty tile
            {
                tile.Source = new BitmapImage(new Uri($"pack://application:,,,/tiles/{biomes[biome]}SafeTile.jpg"));
                tileData.Value += 9;
                tile.Tag = tileData;
                for (int i = coords[0] - 1; i < coords[0] + 2; i++)
                    for (int j = coords[1] - 1; j < coords[1] + 2; j++) {
                        if (i > -1 &&
                            i < tileMap.GetLength(0) &&
                            j > -1 &&
                            j < tileMap.GetLength(1)) // do not recheck the caller; an optimization
                            UncoverCore([i, j]);
                    }
            }
            else if (tileData.Value < 0) // bomb
            {
                tile.Source = new BitmapImage(new Uri($"pack://application:,,,/tiles/{biomes[biome]}BombTile.jpg")); // placeholder
            }
        }
        public void Uncover(object s, EventArgs? e = null)
        {
            UncoverCore(((TileData)((Image)s).Tag).Coordinates);
        }
        public Logic(TileData[,] tileMap, int[,] tileData, Generator Gen)
        {
            int[][] bombs = Gen.GetBombs();
            // assign numbers to tileData based on bomb proximity
            for (int i = 0; i < bombs.Length; i++)
                for (int j = bombs[i][0] - 1; j < bombs[i][0] + 2; j++)
                    for (int k = bombs[i][1] - 1; k < bombs[i][1] + 2; k++)
                    {
                        if (j == bombs[i][0] && k == bombs[i][1])
                            continue;
                        tileData[j, k]++;
                    }

            // complete the struct by providing the numdata
            for(int i = 0; i < tileMap.GetLength(0); i++)
                for(int j = 0; j < tileMap.GetLength(1); j++)
                {
                    TileData final = (TileData)tileMap[i, j].Tag;
                    final.Value = tileData[i + 1, j + 1];
                    tileMap[i, j].Tag = final;
                }
            this.tileMap = tileMap;
            UncoverCore(Gen.GetClickCoords());

            // Start normal ops
            foreach (Image tile in tileMap)
            {
                tile.MouseLeftButtonUp += Uncover;
                tile.MouseRightButtonUp += Flag;
            }
        }
    }
}
