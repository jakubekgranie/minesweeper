using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using WpfAnimatedGif;

namespace saper
{
    class Logic : Core
    {
        private readonly Tile[,] tileMap;
        private readonly int biome = 0;
        private int points = 0,
            flags = 0;
        private bool bombLock = false;
        private readonly System.Timers.Timer time = new();
        private readonly int[] timeData = [0, 0, 0];

        public void Flag(object s, EventArgs e)
        {
            Image coreTile = (Image)s;
            int[] coords = (int[])coreTile.Tag;
            Tile tile = tileMap[coords[0], coords[1]];
            string uri;

            tile.ToggleFlag(); // done early because of events being retoggled
            
            if (!tile.IsFlagged())
            {
                ImageBehavior.SetAnimatedSource(coreTile, null);
                coreTile.MouseLeftButtonUp += Uncover;
                coreTile.Style = styles["Tile"] as Style;
                uri = $"{TileGraphicsPath}{biomes[biome]}Tile{tile.GetSkin()}.jpg";
                flags--;
            }
            else
            {
                SetGifSource(coreTile, "FlagAnimation.gif", -1);
                coreTile.MouseLeftButtonUp -= Uncover;
                coreTile.Style = styles["UnclickableTile"] as Style;
                uri = $"{TileGraphicsPath}{biomes[biome]}Flag.jpg";
                flags++;
            }
            UI.flags.Text = flags.ToString();
            coreTile.Source = new BitmapImage(new Uri(uri));
        }
        private static void SetGifSource(Image animatedTile, string uri, int repeat = 1)
        {
            BitmapImage bmap = new();
            bmap.BeginInit();
            bmap.UriSource = new Uri($"{TileGraphicsPath}{uri}");
            bmap.EndInit();

            ImageBehavior.SetRepeatBehavior(animatedTile, repeat == -1 ? RepeatBehavior.Forever : new(repeat)); // so it can repeat
            ImageBehavior.SetAnimatedSource(animatedTile, bmap);
            Panel.SetZIndex(animatedTile, 2);
        }
        private void CheckWin()
        {
            for (int i = 0; i < tileMap.GetLength(0); i++)
                for (int j = 0; j < tileMap.GetLength(i); j++) {
                    int tileValue = tileMap[i, j].GetValue();
                    if (tileValue < 8 && tileValue > -1)
                        return;
                }

            points += 5000;
            UI.points.Text = "" + points;
            Summary summary = new(points, UI.elapsed.Text, true);
            summary.ShowDialog();
            Application.Current.Shutdown();
        }
        private void UncoverCore(int[] coords)
        {
            if (bombLock)
                return;

            Tile tile = tileMap[coords[0], coords[1]];
            int tileValue = tile.GetValue();

            if (tile.IsFlagged()) // uncovered or flagged
                return;

            Image coreTile = tile.GetCoreTile(), animatedTile = tile.GetAnimatedTile();
            coreTile.MouseRightButtonUp -= Flag; // prevent reflagging
            coreTile.MouseLeftButtonUp -= Uncover; // disable further uncovering
            coreTile.Style = styles["UnclickableTile"] as Style;
            string UncoverAnimationSource = "DustCloud.gif"; // since a bomb has a different animation

            if (tileValue < 9 && tileValue > 0) // number tile
            {
                coreTile.Source = new BitmapImage(new Uri($"{TileGraphicsPath}{biomes[biome]}UnsafeTile{tileValue}.jpg"));
                SetGifSource(animatedTile, UncoverAnimationSource);
                tile.SetValue(tileValue + 9);
                points += 10;
                UI.points.Text = points.ToString();
            }
            else if (tileValue == 0) // an empty tile
            {
                coreTile.Source = new BitmapImage(new Uri($"{TileGraphicsPath}{biomes[biome]}SafeTile.jpg"));
                SetGifSource(animatedTile, UncoverAnimationSource);

                tile.SetValue(tileValue + 9);
                for (int i = coords[0] - 1; i < coords[0] + 2; i++)
                    for (int j = coords[1] - 1; j < coords[1] + 2; j++)
                    {
                        if (i > -1 &&
                            i < tileMap.GetLength(0) &&
                            j > -1 &&
                            j < tileMap.GetLength(1) &&
                            new int[]{ i, j } != coords) // do not recheck the caller; an optimization
                            UncoverCore([i, j]);
                    }
                points += 10;
                UI.points.Text = points.ToString();
            }
            else if (tileValue < 0) // a bomb
            {
                bombLock = true;
                points -= tileMap.GetLength(0) * tileMap.GetLength(0) * 25;
                time.Stop();
                Image gnome = UI.gnome;

                UI.points.Text = points.ToString();
                SetGifSource(coreTile, "MineAnimation.gif");
                SetGifSource(gnome, "GnomeNuke.gif");
                ImageBehavior.AddAnimationCompletedHandler(coreTile, (s, e) =>
                {
                    Summary summary = new(points, UI.elapsed.Text);
                    summary.ShowDialog();
                    if (summary.retry)
                        Process.Start(Environment.ProcessPath);
                    Application.Current.Shutdown();
                });
                CheckWin();
            }

            // check if the player has won
            for (int i = 0; i < tileMap.GetLength(0); i++)
                for (int j = 0; j < tileMap.GetLength(1); j++)
                {
                    int currentTileValue = tileMap[i, j].GetValue();
                    if (currentTileValue < 9 && currentTileValue > -1) // is not uncovered and is not a bomb
                        return;
                }
            MessageBox.Show("Wygrałeś!", "OK", MessageBoxButton.OK, MessageBoxImage.Asterisk);
            Application.Current.Shutdown();
        }
        public void Uncover(object s, EventArgs? e = null)
        {
            UncoverCore((int[])((Image)s).Tag);
        }
        private void ChangeTime(object? s, EventArgs? e)
        {
            if (++timeData[2] == 60)
            {
                timeData[2] = 0;
                if (++timeData[1] == 60)
                {
                    timeData[1] = 0;
                    timeData[0]++;
                }
            }
            Application.Current.Dispatcher.Invoke(() => UI.elapsed.Text = $"{timeData[0].ToString().PadLeft(2, '0')}:{timeData[1].ToString().PadLeft(2, '0')}:{timeData[2].ToString().PadLeft(2, '0')}");
        }
        public Logic(Tile[,] tileMap, int[,] Tile, Generator Gen)
        {
            int[][] bombs = Gen.GetBombs();
            // assign numbers to Tile based on bomb proximity
            for (int i = 0; i < bombs.Length; i++)
                for (int j = bombs[i][0] - 1; j < bombs[i][0] + 2; j++)
                    for (int k = bombs[i][1] - 1; k < bombs[i][1] + 2; k++)
                    {
                        if (j == bombs[i][0] && k == bombs[i][1])
                            continue;
                        Tile[j, k]++;
                    }

            // complete the struct by providing the numdata
            for(int i = 0; i < tileMap.GetLength(0); i++)
                for(int j = 0; j < tileMap.GetLength(1); j++)
                    tileMap[i, j].SetValue(Tile[i + 1, j + 1]);

            this.tileMap = tileMap;
            UncoverCore(Gen.GetClickCoords());

            // Start normal ops
            foreach (Tile tile in tileMap)
            {
                Image coreTile = tile.GetCoreTile();
                coreTile.MouseLeftButtonUp += Uncover;
                coreTile.MouseRightButtonUp += Flag;
            }

            time.Interval = 1000;
            time.Elapsed += ChangeTime;
            time.Start();
        }
    }
}
