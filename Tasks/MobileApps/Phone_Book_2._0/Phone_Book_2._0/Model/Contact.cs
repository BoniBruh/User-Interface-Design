using System;

namespace Phone_Book_2._0.Model
{
    public class Contact
    {
        public Uri? Picture { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public Contact()
        {
        }

        public Contact(Uri? picture, string name, string phone)
        {
            Picture = picture;
            Name = name;
            Phone = phone;
        }
    }
}
