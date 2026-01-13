using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MacAndroidFileTransfer.Services;

namespace MacAndroidFileTransfer.ViewModels;

public partial class SettingsViewModel : ViewModelBase
{
    [ObservableProperty]
    public SettingsService settingsService;
    
    public SettingsViewModel()
    {
        try
        {
            settingsService = ServiceManager.GetService<SettingsService>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при загрузке настроек:\n{ex.Message}");
        }
    }
    
    [RelayCommand]
    public void SaveSettings()
    {
        if(settingsService == null) return;
        settingsService.Save();
        BackToFileManager();
    }
    
    [RelayCommand]
    public void BackToFileManager()
    {
        MainViewModel.BackPage();
    }
}