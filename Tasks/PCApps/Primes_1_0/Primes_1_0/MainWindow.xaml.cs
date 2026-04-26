using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace Primes_1_0
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            this.InitializeComponent();
        }

        // Button Click Event Handler
        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            BoxNumbers.Items.Clear();

            if (!int.TryParse(BoxLimit.Text, out int limit) || limit < 2)
            {
                BoxNumbers.Items.Add("Please enter an integer ≥ 2.");
                return;
            }

            for (int k = 2; k < limit; k++)
            {
                bool prime = true;

                for (int j = 2; j < k; j++)
                {
                    if (k % j == 0)
                    {
                        prime = false;
                        break;
                    }
                }

                if (prime)
                {
                    BoxNumbers.Items.Add(k);
                }
            }
        }
    }
}
