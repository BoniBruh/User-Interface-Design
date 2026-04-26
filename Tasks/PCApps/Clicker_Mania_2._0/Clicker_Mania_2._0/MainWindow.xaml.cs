using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Clicker_Mania_2._0
{
    /// <summary>
    /// Business Logic (BL): Clicker Mania 2.0
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        // Dispatcher Timer
        private DispatcherTimer timer = new DispatcherTimer();

        // Constructor
        public MainWindow()
        {
            this.InitializeComponent();

            // Timer: tick every 1 second
            timer.Interval = new TimeSpan(0, 0, 1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        // Timer Tick Event Handler
        private void Timer_Tick(object sender, object e)
        {
            int T = int.Parse(Timer.Text);
            Timer.Text = (++T).ToString();

            // Clicks Per Minute = clicks / seconds * 60
            float clicks = float.Parse(Clicks.Text);
            float seconds = float.Parse(Timer.Text);

            if (seconds > 0)
            {
                CPM.Text = (clicks / seconds * 60f).ToString("N2");
            }
            else
            {
                CPM.Text = "0.00";
            }
        }

        // Button Click Event Handler
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int N = int.Parse(Clicks.Text);
            Clicks.Text = (++N).ToString();
        }
    }
}
