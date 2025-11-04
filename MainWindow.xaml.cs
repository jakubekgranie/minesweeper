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
        private readonly Generator Gen;
        private Tile[,] tileMap = { };
        private int[,] Tile = { };
        
        public MainWindow(double bombMultiplier)
        {
            InitializeComponent();
            Gen = new(bombMultiplier);
        }
        private void GenerateTile(object s, EventArgs e)
        {
            GameWindow.SizeChanged -= AdjustGrid;
            foreach (Tile tile in tileMap)
                tile.GetCoreTile().MouseLeftButtonUp -= GenerateTile;
            Tile = Gen.GenerateTileCore((Image)s, tileMap);
            _ = new Logic(tileMap, Tile, Gen);
        }
        private void GetTileMap(Tile[,] tileMap)
        {
            if (tileMap.Length == 0)
                return;
            
            this.tileMap = tileMap;
            foreach (Tile tile in this.tileMap)
                tile.GetCoreTile().MouseLeftButtonUp += GenerateTile;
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