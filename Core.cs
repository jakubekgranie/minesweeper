using System.Windows;

namespace saper
{
    internal abstract class Core
    {
        /**
         * Core dependencies go here...
         **/
        static protected readonly ResourceDictionary styles = new() // The stylesheet
        {
            Source = new Uri("pack://application:,,,/styles.xaml")
        };
        static protected MainWindow UI  // For accessing controls outside of MainWindow
            => (MainWindow)Application.Current.MainWindow;
        static protected readonly string[] biomes =
        [
            "Grass",
        ];
        static protected string TileGraphicsPath = "pack://application:,,,/tiles/";
    }
}
