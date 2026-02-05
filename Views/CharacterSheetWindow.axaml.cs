using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;

namespace RPGCharacterCreator.Views
{
    public partial class CharacterSheetWindow : Window
    {
        public CharacterSheetWindow()
        {
            InitializeComponent();
        }

        private async void OnExportClick(object sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);
            if (topLevel == null) return;

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Exporter la fiche",
                DefaultExtension = "png",
                FileTypeChoices = new[] { FilePickerFileTypes.ImagePng }
            });

            if (file != null)
            {
                var control = this.FindControl<StackPanel>("PrintableArea");

                if (control != null)
                {
                    var pixelSize = new Avalonia.PixelSize((int)control.Bounds.Width, (int)control.Bounds.Height);
                    var bitmap = new RenderTargetBitmap(pixelSize, new Avalonia.Vector(96, 96));
                    
                    bitmap.Render(control);

                    using (var stream = await file.OpenWriteAsync())
                    {
                        bitmap.Save(stream);
                    }
                }
            }
        }
    }
}