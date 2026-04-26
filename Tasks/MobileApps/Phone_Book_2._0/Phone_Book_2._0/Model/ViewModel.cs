using System.Collections.ObjectModel;

namespace Phone_Book_2._0.Model
{
    public static class ViewModel
    {
        public static ObservableCollection<Contact> Contacts { get; }

        static ViewModel()
        {
            Contacts = new ObservableCollection<Contact>();
        }
    }
}
