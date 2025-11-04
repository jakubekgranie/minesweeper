using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace saper
{
    /// <summary>
    /// Interaction logic for Card.xaml
    /// </summary>
    public partial class Card : Window
    {
        private void Finalize(double difficulty)
        {
            MainWindow mainWindow = new(difficulty);
            Application.Current.MainWindow = mainWindow;
            mainWindow.Show();
            Close();
        }
        public Card()
        {
            InitializeComponent();
            easy.MouseLeftButtonUp += (s, e) => Finalize(0.2);
            medium.MouseLeftButtonUp += (s, e) => Finalize(0.35);
            hard.MouseLeftButtonUp += (s, e) => Finalize(0.5);
        }
    }
}
