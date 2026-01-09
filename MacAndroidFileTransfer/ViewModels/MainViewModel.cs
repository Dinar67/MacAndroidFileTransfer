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
    public ICommand StartCommand { get; private set; }
    
    public MainViewModel()
    {
        StartCommand = new AsyncRelayCommand(Start);
        Items.Add(new FileSystemItem("Android!"));
        Items.Add(new FileSystemItem("Dinar!"));
    }

    private async Task Start()
    {
        await LoadAndroidFilesAsync();
        
        Console.WriteLine($"File 0: {_androidFiles[3]}");
    }
    
    [ObservableProperty]
    private ObservableCollection<string> _androidFiles = [];

    public async Task LoadAndroidFilesAsync(string path = "/sdcard/")
    {
        try
        {
            string output = await AdbService.RunCommandAsync($"shell ls -1 \"{path}\"");
            var files = output
                .Split('\n')
                .Select(line => line.Trim())
                .ToList();

            AndroidFiles = new(files);
        }
        catch (Exception ex)
        {
            // Обработайте ошибку (покажите в UI)
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}