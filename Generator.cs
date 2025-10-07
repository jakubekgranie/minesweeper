using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Text;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WpfAnimatedGif;

namespace saper
{
    internal class Generator() : Core
    {
        
        private int[][] bombs = []; // for efficient proximity generation in Logic.cs
        private int[,] Values = { }; // for recursive emptiness generation;
        private int[] clickCoords = []; // critical for revealing all the empty fields with the first click in Logic.cs' grid init preparations
        static readonly private int[] biomeTileCount = [ // for generating random tile skins
            7,
        ];
        private int pastDimensions, // for halting regeneration if the grid is of the same size after window resizing
                    emptyTiles = 0, // for recursive emptiness generation
                    biome = 0;
        private readonly Random rnd = new(); // random number generation

        static private int GetDimensions()
        {
            return Math.Min((int)Math.Ceiling((UI.GameWindow.ActualWidth - 45) / 70), (int)Math.Ceiling((UI.GameWindow.ActualHeight - 30) / 70)); // rows and cols
        }
        public int[][] GetBombs()
        {
            return bombs;
        }
        public int[] GetClickCoords()
        {
            return clickCoords;
        }
        public bool AreDimensionsIdentical()
        {
            return pastDimensions == GetDimensions();
        }

        static private bool UncoveredTileCheck(int[,] Values, int[] coords)
        {
            for (int i = coords[0] - 1; i < coords[0] + 2; i++)
                for (int j = coords[1] - 1; j < coords[1] + 2; j++)
                    if (Values[i, j] == 10)
                        return true;
            return false;
        }
        private void RecursiveEmptySpaces(int[] coords, double chance, bool forced = false)
        {
            Trace.WriteLine("0");
            if (emptyTiles > 0 || forced) // forced being the 8 surrounding tiles
            {
                if (coords[0] != 0 &&
                    coords[0] != Values.GetLength(0) - 1 &&
                    coords[1] != 0 &&
                    coords[1] != Values.GetLength(1) - 1 && // prevent wasting free spaces on the padding
                    Values[coords[0], coords[1]] != 10 &&  // no multiple assignments
                    rnd.NextDouble() < chance)
                {
                    Values[coords[0], coords[1]] = 10;
                    emptyTiles--;
                }
                else
                    return;

                int[][] nextCoords = [[coords[0] - 1, coords[1]], [coords[0] + 1, coords[1]], [coords[0], coords[1] - 1], [coords[0], coords[1] + 1]]; // adjacent tiles
                for (int i = 0; i < nextCoords.Length; i++)
                    RecursiveEmptySpaces(nextCoords[i], chance - 0.07);
            }
        }
        public int[,] GenerateTileCore(Image sender, Tile[,] tileMap)
        {
            int[] dimensions = [tileMap.GetLength(0), tileMap.GetLength(1)];
            Values = new int[dimensions[0] + 2, dimensions[1] + 2]; // 2s as padding

            /*
            // Clean slate
            for (int i = 0; i < Values.GetLength(0); i++)
                for (int j = 0; j < Values.GetLength(1); j++)
                    Values[i, j] = -1;
            */

            clickCoords = (int[])sender.Tag;

            int maxEmptyTiles = (int)(tileMap.Length * 0.075 - 9); // for estabilishing whether randomising would be possible (must be a *non-negative* real number)
            if (maxEmptyTiles < 0)
                emptyTiles = 0;
            else
                emptyTiles = (int)Math.Round((double)rnd.Next(maxEmptyTiles)); // base amount halved because of new bomb rules

            int bombTiles = (int)Math.Round(tileMap.Length * 0.2);
            
            // designate empty spaces; 10 is a discovered empty space
            for (int i = clickCoords[0]; i < clickCoords[0] + 2; i++)
                for (int j = clickCoords[1]; j < clickCoords[1] + 2; j++)
                    Values[i, j] = 10;

            List<int[]> recursionCandidates = []; // this is added so all sides have an equal chance of starting the recursion
            for (int i = clickCoords[0]; i < clickCoords[0] + 2; i++)
                for (int j = clickCoords[1]; j < clickCoords[1] + 2; j++)
                {
                    if (i == clickCoords[0] + 1 && j == clickCoords[1] + 1)
                        continue;
                    recursionCandidates.Add([i, j]);
                }
            for (int i = 0; i < recursionCandidates.Count; i++)
            {
                int currentCandidate = rnd.Next(recursionCandidates.Count);
                RecursiveEmptySpaces(recursionCandidates[currentCandidate], 1, true);
                recursionCandidates.RemoveAt(currentCandidate);
            }
            
            // place bombs
            bombs = new int[bombTiles][];
            for(int bombAmount = 0; bombAmount < bombTiles; bombAmount++)
            {
                int[] coords;
                do
                {
                    coords = [rnd.Next(dimensions[0]) + 1, rnd.Next(dimensions[1]) + 1];
                } while(
                    UncoveredTileCheck(Values, coords) || // has been marked for uncovering @ Logic.cs
                    Values[coords[0], coords[1]] == 10 ||  // is an empty discovered tile
                    Values[coords[0], coords[1]] == -9     // is a bomb
                );
                Values[coords[0], coords[1]] = -9;
                bombs[bombAmount] = coords;
            }

            // clean up
            for (int i = clickCoords[0]; i < clickCoords[0] + 2; i++)
                for (int j = clickCoords[1]; j < clickCoords[1] + 2; j++)
                    if (Values[i, j] == 10)
                        Values[i, j] = 0;
            return Values;
        }
        public Tile[,] GenerateMap()
        {
            Grid gameGrid = new()
            {
                Name = "GameGrid"
            };

            // Setting up the grid
            int dimensions = GetDimensions();
            for (int i = 0; i < dimensions; i++)
                gameGrid.RowDefinitions.Add(new() { Height = new(1, GridUnitType.Star) });
            for (int i = 0; i < dimensions; i++)
                gameGrid.ColumnDefinitions.Add(new() { Width = new(1, GridUnitType.Star) });

            // Filling the grid
            Random rnd = new();
            biome = rnd.Next(biomes.Length);
            UI.GameGridInternalBorder.Style = styles[$"GGIB{biomes[biome]}"] as Style;
            int[,] tileSkins = new int[dimensions + 2, dimensions + 2];

            Tile[,] tileGrid = new Tile[dimensions, dimensions];
            for (int i = 1; i < dimensions + 1; i++)
                for (int j = 1; j < dimensions + 1; j++)
                {
                    int tileId;
                    do
                    {
                        tileId = rnd.Next(biomeTileCount[biome] - 1) + 1;
                    } while ( // ensures adjacent tiles are different
                        tileSkins[i - 1, j] == tileId ||
                        tileSkins[i + 1, j] == tileId ||
                        tileSkins[i, j - 1] == tileId ||
                        tileSkins[i, j + 1] == tileId
                    );
                    tileSkins[i, j] = tileId;
                    int[] coordinates = [i - 1, j - 1];

                    Grid imageContainer = new();
                    Image coreTile = new()
                    {
                        Source = new BitmapImage(new Uri($"pack://application:,,,/tiles/{biomes[biome]}Tile{tileId}.jpg")),
                        Style = styles["Tile"] as Style,
                        Tag = coordinates, // tileMap coordinates
                    },
                    animationTile = new()
                    {
                        Style = styles["UnclickableTile"] as Style,
                    };
                    ImageBehavior.AddAnimationCompletedHandler(animationTile, (s, e) => Panel.SetZIndex(animationTile, 0)); // remove from view when animation is over

                    Panel.SetZIndex(coreTile, 1);
                    Panel.SetZIndex(animationTile, 0);
                    imageContainer.Children.Add( coreTile );
                    imageContainer.Children.Add( animationTile );

                    Grid.SetColumn(imageContainer, i - 1);
                    Grid.SetRow(imageContainer, j - 1);
                    gameGrid.Children.Add(imageContainer);
                    tileGrid[i - 1, j - 1] = new(coreTile, animationTile, coordinates, tileId);
                }

            //Setting the background
            UI.GameGridBackground.Source = new BitmapImage(new Uri($"pack://application:,,,/tiles/{biomes[biome]}TileBackground.png"));
            UI.GameGridInternalBorder.Margin = new(Math.Min(7 * dimensions, 7 * dimensions));
            UI.GameGridInternalBorder.Child = gameGrid;
            pastDimensions = dimensions;
            return tileGrid;
        }
    }
}