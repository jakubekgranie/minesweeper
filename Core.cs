using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace saper
{
    internal abstract class Core
    {
        /**
         * Core dependencies go here...
         **/
        static protected readonly ResourceDictionary styles = new() { Source = new Uri("pack://application:,,,/styles.xaml") }; // The stylesheet
        static protected readonly MainWindow UI = Application.Current.MainWindow as MainWindow; // For accessing controls outside of MainWindow
        static protected readonly string[] biomes = [
            "Grass",
        ];
        static protected string TileGraphicsPath = "pack://application:,,,/tiles/";
    }
}
