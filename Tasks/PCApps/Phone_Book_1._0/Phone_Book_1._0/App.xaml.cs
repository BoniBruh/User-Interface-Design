using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace Phone_Book_1._0
{
    /// <summary>
    /// Application: Phone Book 1.0
    /// </summary>
    public partial class App : Application
    {
        // Contacts (shared across pages)
        public static ObservableCollection<Contact> contacts = new ObservableCollection<Contact>();

        private Window m_window;

        public App()
        {
            this.InitializeComponent();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            // Create the main window
            m_window = new Window();

            // Create a Frame to support page navigation
            var rootFrame = new Frame();

            // Navigate to MainPage
            rootFrame.Navigate(typeof(MainPage));

            // Set window content and show
            m_window.Content = rootFrame;
            m_window.Activate();
        }
    }
}
