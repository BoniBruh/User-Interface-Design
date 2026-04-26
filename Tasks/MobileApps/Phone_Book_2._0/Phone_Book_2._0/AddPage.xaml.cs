using System;
using Microsoft.Maui.Controls;
using Phone_Book_2._0.Model;

namespace Phone_Book_2._0
{
    public partial class AddPage : ContentPage
    {
        public AddPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            Uri? pictureUri = null;

            if (!string.IsNullOrWhiteSpace(Picture.Text) &&
                Uri.TryCreate(Picture.Text, UriKind.Absolute, out var parsed))
            {
                pictureUri = parsed;
            }

            var contact = new Model.Contact(
                pictureUri,
                Name.Text ?? string.Empty,
                Phone.Text ?? string.Empty
            );

            ViewModel.Contacts.Add(contact);

            await Navigation.PopModalAsync();
        }
    }
}
