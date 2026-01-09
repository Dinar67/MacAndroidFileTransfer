

using System.IO;

namespace MacAndroidFileTransfer.Classes;

public class FileSystemItem
{
    public string FileName { get; private set; }
    public string Name { get; private set; }
    public string Extension { get; private set; }
    public bool IsDirectory => string.IsNullOrWhiteSpace(Extension);

    public FileSystemItem(string fileName)
    {
        FileName = fileName;
        Name = Path.GetFileNameWithoutExtension(fileName);
        Extension = Path.GetExtension(fileName);
    }
}