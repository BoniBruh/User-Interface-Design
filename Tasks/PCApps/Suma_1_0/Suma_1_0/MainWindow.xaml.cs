using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Suma_1_0
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
        }

        private void Calc_Click(object sender, RoutedEventArgs e)
        {
            double a = double.TryParse(BoxA.Text, out double n1) ? n1 : 0;
            double b = double.TryParse(BoxB.Text, out double n2) ? n2 : 0;

            double sum = a + b;
            BoxResult.Text = sum.ToString();
        }
    }
}
