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
    internal class Generator() : Core
    {
        static readonly private string[] biomes = [
            "Grass",
        ];
        static readonly private int[] biomeTileCount = [
            7,
        ];
        private int[] pastDimensions = [],
                      clickCoords = [];

        private int[,] tileValues = { }; // for recursive emptiness generation;
        private int[][] bombs = [];
        private int emptyTiles; // for recursive emptiness generation
        private readonly Random rnd = new();
        static private int[] GetDimensions()
        {
            return [(int)Math.Ceiling((UI.GameWindow.ActualWidth - 45) / 70), (int)Math.Ceiling((UI.GameWindow.ActualHeight - 30) / 70)]; // rows and cols
        }
        public bool AreDimensionsIdentical()
        {
            return pastDimensions == GetDimensions();
        }

        private void RecursiveEmptySpaces(int[] coords, double chance = 0.5)
        {
            if (emptyTiles > 0 &&
                coords[0] != 0 && 
                coords[0] != tileValues.GetLength(0) - 1 &&
                coords[1] != 0 &&
                coords[1] != tileValues.GetLength(1) - 1 && // prevent wasting free spaces on the padding
                tileValues[coords[0], coords[1]] != 10 &&  // no multiple assignments
                rnd.NextDouble() < chance)
            {
                tileValues[coords[0], coords[1]] = 10;
                emptyTiles--;
            }
            else
                return;

            int[][] nextCoords = [[coords[0] - 1, coords[1]], [coords[0] + 1, coords[1]], [coords[0], coords[1] - 1], [coords[0], coords[1] + 1]]; // adjacent tiles
            for (int i = 0; i < nextCoords.Length && emptyTiles > 0; i++)
                RecursiveEmptySpaces(nextCoords[i]);
        }
        public int[][] GetBombs()
        {
            return bombs;
        }
        public int[] GetClickCoords()
        {
            return clickCoords;
        }
        public int[,] GenerateTileDataCore(Image sender, Image[,] tileMap)
        {
            int[] dimensions = [tileMap.GetLength(0), tileMap.GetLength(1)];
            tileValues = new int[dimensions[0] + 2, dimensions[1] + 2]; // 2s as padding

            /*
            // Clean slate
            for (int i = 0; i < tileValues.GetLength(0); i++)
                for (int j = 0; j < tileValues.GetLength(1); j++)
                    tileValues[i, j] = -1;
            */

            clickCoords = ((TileData)sender.Tag).Coordinates;
            emptyTiles = (int)Math.Round((double)Math.Max(rnd.Next((int)(tileMap.Length * 0.1 - 9)), 0));
            int bombTiles = (int)Math.Round(0.2);

            // designate empty spaces; 10 is a discovered empty space
            for (int i = clickCoords[0]; i < clickCoords[0] + 2; i++)
                for (int j = clickCoords[1]; j < clickCoords[1] + 2; j++)
                    tileValues[i, j] = 10;
            for (int i = clickCoords[0]; i < clickCoords[0] + 2; i++)
                for (int j = clickCoords[1]; j < clickCoords[1] + 2; j++)
                {
                    if (i == clickCoords[0] + 1 && j == clickCoords[1] + 1)
                        continue;
                    RecursiveEmptySpaces([i, j], 1);
                }

            // place bombs
            bombs = new int[bombTiles][];
            for(int bombAmount = 0; bombAmount < bombTiles; bombAmount++)
            {
                int[] coords;
                do
                {
                    coords = [rnd.Next(dimensions[0] + 1), rnd.Next(dimensions[1] + 1)];
                } while(
                    tileValues[coords[0], coords[1]] == 10 && // is an empty discovered tile
                    tileValues[coords[0], coords[1]] == -9 // is a bomb
                );
                tileValues[coords[0], coords[1]] = -9;
                bombs[bombAmount] = coords;
            }

            // clean up
            for (int i = clickCoords[0]; i < clickCoords[0] + 2; i++)
                for (int j = clickCoords[1]; j < clickCoords[1] + 2; j++)
                    if (tileValues[i, j] == 10)
                        tileValues[i, j] = 0;
            return tileValues;
        }
        public Image[,] GenerateMap()
        {
            Grid gameGrid = new()
            {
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
            int[,] tileSkins = new int[dimensions[0] + 2, dimensions[1] + 2];

            for (int i = 0; i < tileSkins.GetLength(0); i++)
                for (int j = 0; j < tileSkins.GetLength(1); j++)
                    tileSkins[i, j] = -1;

            Image[,] imageGrid = new Image[dimensions[0], dimensions[1]];
            for (int i = 1; i < dimensions[0] + 1; i++)
                for (int j = 1; j < dimensions[1] + 1; j++)
                {
                    int tileId;
                    do
                    {
                        tileId = rnd.Next(biomeTileCount[biome]);
                    } while ( // ensures adjacent tiles are different
                        tileSkins[i - 1, j] == tileId ||
                        tileSkins[i + 1, j] == tileId ||
                        tileSkins[i, j - 1] == tileId ||
                        tileSkins[i, j + 1] == tileId
                    );
                    tileSkins[i, j] = tileId;

                    Image tile = new()
                    {
                        Source = new BitmapImage(new Uri($"pack://application:,,,/tiles/{biomes[biome]}Tile{tileId + 1}.jpg")),
                        Style = styles["Tile"] as Style,
                        Tag = new TileData([i - 1, j - 1]),
                    };
                    Trace.WriteLine(tile.Source);
                    Grid.SetColumn(tile, i - 1);
                    Grid.SetRow(tile, j - 1);
                    gameGrid.Children.Add(tile);
                    imageGrid[i - 1, j - 1] = tile;
                }

            //Setting the background
            UI.GameGridBackground.Source = new BitmapImage(new Uri($"pack://application:,,,/tiles/{biomes[biome]}TileBackground.png"));
            UI.GameGridInternalBorder.Margin = new(Math.Min(7 * dimensions[0], 7 * dimensions[1]));
            UI.GameGridInternalBorder.Child = gameGrid;
            pastDimensions = dimensions;
            return imageGrid;
        }
    }
}