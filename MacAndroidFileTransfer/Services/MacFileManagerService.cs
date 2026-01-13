using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MacAndroidFileTransfer.Classes;

namespace MacAndroidFileTransfer.Services;

public class MacFileManagerService : Service
{
    public async Task<List<FileSystemItem>> LoadFilesAsync(string path = "/Users/")
    {
        var files = await Task.Run(() =>
        {
             var files = Directory.GetFiles(path)
                .Select(file => new FileSystemItem(file))
                .ToList();
             var directories = Directory.GetDirectories(path)
                 .Select(directory => new FileSystemItem(directory))
                 .ToList();
             files.AddRange(directories);
             var settings = ServiceManager.GetService<SettingsService>().Config;
             if (!settings.ShowHiddenFolders) 
                 files = files.Where(x => !x.FileName.StartsWith('.')).ToList();
             return files;
        });
        return files;
    }
}