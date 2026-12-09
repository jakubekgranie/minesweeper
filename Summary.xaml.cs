using System.Windows;

namespace saper
{
    /// <summary>
    /// Interaction logic for Loss.xaml
    /// </summary>
    public partial class Summary : Window
    {
        public bool retry = false;
        public Summary(int points, string time, bool won = false)
        {
            InitializeComponent();

            (finalScore.Text, finalTime.Text) 
                = (points.ToString(), time);

            retryButton.MouseLeftButtonUp += (s, e) =>
            {
                retry = true;
                Close();
            };
            exitButton.MouseLeftButtonUp += (s, e) => Close();

            if (won)
                statusText.Text = "won";
        }
    }
}
