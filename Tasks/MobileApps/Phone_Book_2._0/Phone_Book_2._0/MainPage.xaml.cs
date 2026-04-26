using System;
using Microsoft.Maui.Controls;
using Phone_Book_2._0.Model;

namespace Phone_Book_2._0
{
    public partial class MainPage : ContentPage
    {
        public MainPage(Model.Contact? contact = null)
        {
            InitializeComponent();

            // връзваме ListView към споделената колекция
            ListView.ItemsSource = ViewModel.Contacts;

            // ако е подаден контакт (от AddPage) – добавяме го
            if (contact != null)
            {
                ViewModel.Contacts.Add(contact);
            }
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushModalAsync(new AddPage());
        }
    }
}
