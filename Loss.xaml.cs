using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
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
    /// Interaction logic for Loss.xaml
    /// </summary>
    public partial class Loss : Window
    {
        public bool retry = false;
        public Loss(int points, string time)
        {
            InitializeComponent();
            finalScore.Inlines.Clear();
            finalScore.Inlines.Add(points.ToString());
            finalTime.Inlines.Clear();
            finalTime.Inlines.Add(time);

            retryButton.MouseLeftButtonUp += (s, e) =>
            {
                retry = true;
                Close();
            };
            exitButton.MouseLeftButtonUp += (s, e) => Close();
        }
    }
}
