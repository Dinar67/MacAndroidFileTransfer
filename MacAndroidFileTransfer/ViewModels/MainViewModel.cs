using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MacAndroidFileTransfer.Classes;
using MacAndroidFileTransfer.Services;

namespace MacAndroidFileTransfer.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private List<FileSystemItem> _items = new List<FileSystemItem>();
    public List<FileSystemItem> Items
    {
        get => _items;
        set {
            _items = value;
            OnPropertyChanged();
        }
    }

    private string _currentPath = "/sdcard/";
    public string CurrentPath
    {
        get => _currentPath;
        set {
            _currentPath = value;
            OnPropertyChanged();
        }
    }
    
    public MainViewModel()
    {
        Refresh();
    }

    [RelayCommand]
    private async Task Refresh()
    {
        Items = await LoadAndroidFilesAsync(CurrentPath);
    }
    
    [RelayCommand]
    private async Task FileDoubleTapped(object sender)
    {
        if (sender != null
            && sender is UserControl us
            && us.DataContext is FileSystemItem fsi
            && fsi.IsDirectory)
        {
            CurrentPath += $"{fsi.FileName}/";
            await Refresh();
        }
            
    }
    
    [RelayCommand]
    private async Task BackToParentDirectory()
    {
        if(CurrentPath == "/sdcard/") return;
        var index = CurrentPath.Substring(0, CurrentPath.Length - 1).LastIndexOf("/");
        CurrentPath = CurrentPath.Remove(index+1);
        await Refresh();
    }

    public async Task<List<FileSystemItem>> LoadAndroidFilesAsync(string path = "/sdcard/")
    {
        try
        {
            string output = await AdbService.RunCommandAsync($"shell ls -1 \"{path}\"");
            var files = output
                .Split('\n')
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => new FileSystemItem(line.Trim()))
                .ToList();

            return new(files);
        }
        catch (Exception ex)
        {
            // Обработайте ошибку (покажите в UI)
            Console.WriteLine($"Error: {ex.Message}");
            return new List<FileSystemItem>();
        }
    }
}