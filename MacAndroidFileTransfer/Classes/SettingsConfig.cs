using Newtonsoft.Json;

namespace MacAndroidFileTransfer.Classes;

public class SettingsConfig
{
    [JsonProperty]
    public bool ShowHiddenFolders { get; set; }
}