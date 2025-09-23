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
        private bool loaded = false;
        private Generator Gen;
        public MainWindow()
        {
            InitializeComponent();
            Gen = new();
        }
        private void LoadGrid(object sender, RoutedEventArgs e)
        {
            GameGridInternalBorder.Child = Gen.GenerateMap();
            loaded = true;
        }
        private void AdjustGrid(object sender, RoutedEventArgs e)
        {
            if(loaded && !Gen.AreDimensionsIdentical())
                GameGridInternalBorder.Child = Gen.GenerateMap();
        }
    }
}