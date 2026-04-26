using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;

namespace Primes_2._0
{
    /// <summary>
    /// Business Logic (BL): Primes 2.0 - .NET MAUI версия
    /// </summary>
    public partial class MainPage : ContentPage
    {
        // Constructor
        public MainPage()
        {
            InitializeComponent();
        }

        // Button Click Event Handler
        private async void OnButtonClicked(object sender, EventArgs e)
        {
            if (!int.TryParse(boxLimit.Text, out int limit) || limit < 2)
            {
                await DisplayAlert("Грешка",
                    "Моля, въведи цяло число ≥ 2 за лимит.",
                    "OK");
                return;
            }

            var primes = new List<int>();

            for (int k = 2; k < limit; k++)
            {
                bool prime = true;

                // същата идея като в книгата – прост проверяващ цикъл
                for (int j = 2; j < k; j++)
                {
                    if (k % j == 0)
                    {
                        prime = false;
                        break;
                    }
                }

                if (prime)
                    primes.Add(k);
            }

            boxNumbers.ItemsSource = primes;
        }
    }
}
