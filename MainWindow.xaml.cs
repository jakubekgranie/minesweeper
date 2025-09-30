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
        private TileData[,] tileMap = { };
        private int[,] tileData = { };
        public MainWindow()
        {
            InitializeComponent();
        }
        private void GenerateTileData(object s, EventArgs e)
        {
            GameWindow.SizeChanged -= AdjustGrid;
            foreach (TileData tile in tileMap)
                tile.GetCoreTile().MouseLeftButtonUp -= GenerateTileData;
            tileData = Gen.GenerateTileDataCore((Image)s, tileMap);
            _ = new Logic(tileMap, tileData, Gen);
        }
        private void GetTileMap(TileData[,] tileMap)
        {
            if (tileMap.Length == 0)
                return;
            
            this.tileMap = tileMap;
            foreach (TileData tile in this.tileMap)
                tile.GetCoreTile().MouseLeftButtonUp += GenerateTileData;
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