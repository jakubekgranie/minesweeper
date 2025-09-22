using System;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Diagnostics;

namespace saper
{
    internal class Generator : Core
    {
        static readonly private string[] biomes = [
            "Grass",
        ];
        static readonly private int[] biomeTileCount = [
            7,
        ];
        private int[] pastDimensions = [];
        static private int[] GetDimensions()
        {
            return [(int)Math.Ceiling((UI.GameWindow.ActualWidth - 45) / 70), (int)Math.Ceiling((UI.GameWindow.ActualHeight - 30) / 70)]; // rows and cols
        }
        public bool AreDimensionsIdentical()
        {
            return pastDimensions == GetDimensions();
        }

        public Generator()
        {
            GetDimensions();
        }
        public Grid GenerateMap()
        {
            Grid gameGrid = new() {
                Name = "GameGrid"
            };

            // Setting up the grid
            int[] dimensions = GetDimensions();
            for (int i = 0; i < dimensions[0]; i++)
                gameGrid.RowDefinitions.Add(new() { Height = new(1, GridUnitType.Star) });
            for (int i = 0; i < dimensions[1]; i++)
                gameGrid.ColumnDefinitions.Add(new() { Width = new(1, GridUnitType.Star) });

            // Filling the grid
            Random rnd = new();
            int biome = rnd.Next(biomes.Length);
            UI.GameGridInternalBorder.Style = styles[$"GGIB{biomes[biome]}"] as Style;
            int[,] tileIndexes = new int[dimensions[0] + 2, dimensions[1] + 2];

            for(int i = 1; i < dimensions[0] + 2; i++)
                for (int j = 1; j < dimensions[1] + 2; j++)
                    tileIndexes[i, j] = -1;
            for(int i = 1; i < dimensions[0] + 1; i++)
                for (int j = 1; j < dimensions[1] + 1; j++)
                {
                    int tileId;
                    do
                    {
                        tileId = rnd.Next(biomeTileCount[biome]);
                    } while ( // ensures adjacent tiles are different
                        tileIndexes[i - 1, j] == tileId ||
                        tileIndexes[i + 1, j] == tileId ||
                        tileIndexes[i, j - 1] == tileId ||
                        tileIndexes[i, j + 1] == tileId
                    );
                    tileIndexes[i, j] = tileId;
                    Image tile = new(){
                        Source = new BitmapImage(new Uri($"pack://application:,,,/tiles/{biomes[biome]}Tile{tileId + 1}.jpg")),
                        Style = styles["Tile"] as Style
                    };
                    Grid.SetColumn(tile, i - 1);
                    Grid.SetRow(tile, j - 1);
                    gameGrid.Children.Add(tile);
                }

            //Setting the background
            UI.GameGridBackground.Source = new BitmapImage(new Uri($"pack://application:,,,/tiles/{biomes[biome]}TileBackground.png"));
            UI.GameGridInternalBorder.Margin = new(Math.Min(7 * dimensions[0], 7 * dimensions[1]));
            pastDimensions = dimensions;
            return gameGrid;
        }
    }
}
