using System;
using System.IO;
using System.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage;

namespace Clicker_Mania_1._0
{
    /// <summary>
    /// Business Logic (BL): Clicker Mania 1.0
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        // Counter
        private int counter = 0;

        // Constructor
        public MainWindow()
        {
            this.InitializeComponent();
            Read();
        }

        // Button Click Event Handler
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            counter = counter + 1;
            Clicks.Text = counter.ToString();
            Save(Clicks.Text);
        }

        // Save to File
        private async void Save(string content)
        {
            try
            {
                StorageFolder storage = ApplicationData.Current.LocalFolder;
                byte[] bytes = Encoding.UTF8.GetBytes(content.ToCharArray());
                var file = await storage.CreateFileAsync(
                    "clicker.txt",
                    CreationCollisionOption.ReplaceExisting);

                using (var stream = await file.OpenStreamForWriteAsync())
                {
                    stream.Write(bytes, 0, bytes.Length);
                }
            }
            catch
            {
                // On Error - ignore for this simple demo
            }
        }

        // Read from File
        private async void Read()
        {
            try
            {
                StorageFolder storage = ApplicationData.Current.LocalFolder;
                StorageFile file = await storage.GetFileAsync("clicker.txt");

                if (file != null)
                {
                    Stream stream = await file.OpenStreamForReadAsync();
                    using var reader = new StreamReader(stream);
                    Clicks.Text = reader.ReadToEnd();

                    if (string.IsNullOrWhiteSpace(Clicks.Text))
                    {
                        Clicks.Text = "0";
                        counter = 0;
                    }
                    else
                    {
                        counter = int.Parse(Clicks.Text);
                    }
                }
            }
            catch
            {
                // On Error (e.g. file doesn't exist on first run) – keep 0
                Clicks.Text = "0";
                counter = 0;
            }
        }
    }
}
