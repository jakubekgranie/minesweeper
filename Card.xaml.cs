using System.Windows;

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
