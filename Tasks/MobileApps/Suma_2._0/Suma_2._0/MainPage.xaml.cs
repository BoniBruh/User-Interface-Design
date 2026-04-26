using System;
using Microsoft.Maui.Controls;

namespace Suma_2._0
{
    /// <summary>
    /// Suma 2.0 - .NET MAUI version
    /// </summary>
    public partial class MainPage : ContentPage
    {
        // Constructor
        public MainPage()
        {
            InitializeComponent();
        }

        // Button Click Event Handler
        private void OnButtonClicked(object sender, EventArgs e)
        {
            try
            {
                var A = int.Parse(EntryA.Text);
                var B = int.Parse(EntryB.Text);
                var C = A + B;
                EntryC.Text = C.ToString();
            }
            catch
            {
                // Малко по-сигурно – ако има невалидни числа
                DisplayAlert("Грешка", "Моля, въведете цели числа за A и B.", "OK");
            }
        }
    }
}
