namespace MacAndroidFileTransfer.Classes;

public class FileSystemItem
{
    public string FileName { get; private set; }

    public FileSystemItem(string fileName)
    {
        FileName = fileName;
    }
}