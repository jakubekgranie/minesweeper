using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace saper
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // locks!
        private bool loaded = false;
        private readonly Generator Gen = new();
        private Image[,] tileMap = { };
        private int[,] tileData = { };
        private Logic Game = new();
        public MainWindow()
        {
            InitializeComponent();
        }
        private void GenerateTileData(object s, EventArgs e)
        {
            GameWindow.SizeChanged -= AdjustGrid;
            foreach (Image tile in tileMap)
                tile.MouseLeftButtonUp -= GenerateTileData;
            tileData = Gen.GenerateTileDataCore((Image)s, tileMap);
            Game = new(tileMap, tileData, Gen.GetBombs(), Gen.GetClickCoords());
        }
        private void GetTileMap(Image[,] tileMap)
        {
            if (tileMap.Length == 0)
                return;
            
            this.tileMap = tileMap;
            foreach (Image tile in this.tileMap)
                tile.MouseLeftButtonUp += GenerateTileData;
        }
        private void LoadGrid(object sender, RoutedEventArgs e)
        {
            GetTileMap(Gen.GenerateMap());
            loaded = true;
        }
        private void AdjustGrid(object sender, RoutedEventArgs e)
        {
            if(loaded && !Gen.AreDimensionsIdentical())
                GetTileMap(Gen.GenerateMap());
        }
    }
}