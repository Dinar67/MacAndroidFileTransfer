

using System.IO;

namespace MacAndroidFileTransfer.Classes;

public class FileSystemItem
{
    public string path { get; private set; }
    public string FileName => Path.GetFileName(path);
    public string Name => Path.GetFileNameWithoutExtension(path);
    public string Extension => Path.GetExtension(path);
    public bool IsDirectory => string.IsNullOrWhiteSpace(Extension);

    public FileSystemItem(string path)
    {
        this.path = path;
    }
}