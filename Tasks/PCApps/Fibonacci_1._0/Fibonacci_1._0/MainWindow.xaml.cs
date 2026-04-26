using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace Fibonacci_1._0
{
    public sealed partial class MainWindow : Window
    {
        private ObservableCollection<int> numbers = new ObservableCollection<int>();

        public MainWindow()
        {
            this.InitializeComponent();
            boxNumbers.ItemsSource = numbers;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            numbers.Clear();
            numbers.Add(1);
            numbers.Add(1);

            int limit = int.Parse(boxLimit.Text);
            int a = 1, b = 1, c = a + b;

            while (c < limit)
            {
                numbers.Add(c);
                a = b;
                b = c;
                c = a + b;
            }
        }
    }
}
