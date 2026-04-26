using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace Phone_Book_1._0
{
    /// <summary>
    /// Business Logic (BL): Phone Book 1.0
    /// </summary>
    public sealed partial class MainPage : Page
    {
        // Constructor
        public MainPage()
        {
            this.InitializeComponent();
            boxContacts.ItemsSource = App.contacts;
        }

        // "Add Contact" button
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Frame.Navigate(typeof(AddPage));
        }

        // When navigated back from AddPage
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            if (e.Parameter is Contact contact)
            {
                App.contacts.Add(contact);
            }

            base.OnNavigatedTo(e);
        }
    }
}
