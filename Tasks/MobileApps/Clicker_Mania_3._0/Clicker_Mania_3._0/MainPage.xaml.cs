using System;
using Microsoft.Maui.Controls;

namespace Clicker_Mania_3._0
{
    /// <summary>
    /// Clicker Mania 3.0 - .NET MAUI версия
    /// </summary>
    public partial class MainPage : ContentPage
    {
        private readonly IDispatcherTimer _timer;

        public MainPage()
        {
            InitializeComponent();

            // Създаваме таймер, който се изпълнява на UI нишката
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        // Timer Event Handler
        private void Timer_Tick(object? sender, EventArgs e)
        {
            // Timer (секунди)
            if (!int.TryParse(Timer.Text, out var t))
                t = 0;
            t++;
            Timer.Text = t.ToString();

            // Clicks
            if (!float.TryParse(Clicks.Text, out var clicks))
                clicks = 0;

            // Clicks Per Minute
            if (t > 0)
            {
                var cpm = clicks / t * 60f;
                CPM.Text = cpm.ToString("N2");
            }
            else
            {
                CPM.Text = "0";
            }
        }

        // Button Event Handler
        private void OnButtonClicked(object sender, EventArgs e)
        {
            if (!int.TryParse(Clicks.Text, out var n))
                n = 0;

            n++;
            Clicks.Text = n.ToString();
        }
    }
}
