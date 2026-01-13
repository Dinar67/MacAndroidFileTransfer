using System;
using System.IO;
using MacAndroidFileTransfer.Classes;
using Newtonsoft.Json;

namespace MacAndroidFileTransfer.Services;

public class SettingsService : Service
{
    private static string settingsPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"settings.json");
    public SettingsConfig Config { get; private set; }
    
    public SettingsService()
    {
        Config = Load();
    }
    
    public void Save()
    {
        string json = JsonConvert.SerializeObject(this);
        File.WriteAllText(settingsPath, json);
        Console.WriteLine($"Settings saved to path: {settingsPath}");
    }
    public static SettingsConfig Load() => Load(settingsPath);
    public static SettingsConfig Load(string path)
    {
        var config = new SettingsConfig();
        if (Path.Exists(settingsPath))
        {
            var json = File.ReadAllText(settingsPath);
            config = JsonConvert.DeserializeObject<SettingsConfig>(json);
        }
        return config;
    }
}