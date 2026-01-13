using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.Input;
using MacAndroidFileTransfer.Classes;
using MacAndroidFileTransfer.Services;
using MacAndroidFileTransfer.Views;

namespace MacAndroidFileTransfer.ViewModels;

public partial class FileManagerViewModel : ViewModelBase
{
    private List<FileSystemItem> _items = new();
    public List<FileSystemItem> Items
    {
        get => _items;
        set {
            _items = value;
            OnPropertyChanged();
        }
    }

    private string _currentPath = "/Users/";
    public string CurrentPath
    {
        get => _currentPath;
        set {
            _currentPath = value;
            OnPropertyChanged();
        }
    }

    private bool _isAndroidPath = false;
    
    public FileManagerViewModel()
    {
        Refresh();
    }

    public override void Refresh() => RefreshAsync();

    [RelayCommand]
    private async Task RefreshAsync()
    {
        if(_isAndroidPath)
            Items = await LoadAndroidFilesAsync(CurrentPath);
        else
            Items = await LoadMacOsFilesAsync(CurrentPath);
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
            await RefreshAsync();
        }
            
    }
    
    [RelayCommand]
    private async Task BackToParentDirectory()
    {
        if(CurrentPath == "/sdcard/" || CurrentPath == "/Users/") return;
        var index = CurrentPath.Substring(0, CurrentPath.Length - 1).LastIndexOf("/");
        CurrentPath = CurrentPath.Remove(index+1);
        await RefreshAsync();
    }
    
    [RelayCommand]
    private async Task OpenSettings()
    {
        MainViewModel.Navigate(new SettingsView());
    }

    public async Task<List<FileSystemItem>> LoadMacOsFilesAsync(string path = "/Users/")
    {
        try
        {
            var files = await ServiceManager.GetService<MacFileManagerService>().LoadFilesAsync(path);
            return files;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return new List<FileSystemItem>();
        }
    }
    public async Task<List<FileSystemItem>> LoadAndroidFilesAsync(string path = "/sdcard/")
    {
        try
        {
            string output = await ServiceManager.GetService<AdbService>().RunCommandAsync($"shell ls -1 \"{path}\"");
            var files = output
                .Split('\n')
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => new FileSystemItem(line.Trim()))
                .ToList();

            return new(files);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return new List<FileSystemItem>();
        }
    }
}