using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;

namespace Fibonacci_2._0
{
    /// <summary>
    /// Business Logic (BL): Fibonacci 2.0 - .NET MAUI версия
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
            if (!int.TryParse(boxLimit.Text, out int limit) || limit <= 0)
            {
                await DisplayAlert("Грешка", "Моля, въведи положително цяло число за лимит.", "OK");
                return;
            }

            var numbers = new List<int>();

            // Първите два члена
            numbers.Add(1);
            numbers.Add(1);

            int a = 1, b = 1, c = a + b;

            while (c < limit)
            {
                numbers.Add(c);
                a = b;
                b = c;
                c = a + b;
            }

            boxNumbers.ItemsSource = numbers;
        }
    }
}
