using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Sdelka.Desktop.ViewModels;
using System.Collections.Generic;

namespace Sdelka.Desktop.Views;

public partial class AddProductWindow : Window
{
    public AddProductWindow()
    {
        InitializeComponent();
    }

    private async void OnSelectPhotoClick(object? sender, RoutedEventArgs e)
    {
        FilePickerOpenOptions options = new FilePickerOpenOptions();
        options.Title = "Выберите фотографию товара";
        options.AllowMultiple = false;

        FilePickerFileType imageFilter = new FilePickerFileType("Изображения");
        List<string> patterns = new List<string>();
        patterns.Add("*.png");
        patterns.Add("*.jpg");
        patterns.Add("*.jpeg");
        imageFilter.Patterns = patterns;

        List<FilePickerFileType> filterList = new List<FilePickerFileType>();
        filterList.Add(imageFilter);
        options.FileTypeFilter = filterList;

        IReadOnlyList<IStorageFile> files = await this.StorageProvider.OpenFilePickerAsync(options);
        if (files.Count > 0)
        {
            string sourcePath = files[0].Path.LocalPath;
            AddProductViewModel? vm = this.DataContext as AddProductViewModel;
            if (vm != null)
            {
                vm.SetPhotoPath(sourcePath);
            }
        }
    }

    private void OnPublishClick(object? sender, RoutedEventArgs e)
    {
        AddProductViewModel? vm = this.DataContext as AddProductViewModel;
        if (vm != null)
        {
            bool ok = vm.Publish();
            if (ok == true)
            {
                this.Close();
            }
        }
    }

    private void OnCancelClick(object? sender, RoutedEventArgs e)
    {
        this.Close();
    }
}