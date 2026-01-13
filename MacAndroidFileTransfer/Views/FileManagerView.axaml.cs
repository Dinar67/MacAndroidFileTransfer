using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using MacAndroidFileTransfer.ViewModels;

namespace MacAndroidFileTransfer.Views;

public partial class FileManagerView : UserControl
{
    public FileManagerView()
    {
        InitializeComponent();
    }
    
    private void InputElement_OnPointerEntered(object? sender, PointerEventArgs e)
    {
        if(sender is UserControl us) 
            us.Background = new SolidColorBrush(new Color(255, 185, 184, 184));
    }

    private void InputElement_OnPointerExited(object? sender, PointerEventArgs e)
    {
        if(sender is UserControl us) 
            us.Background = new SolidColorBrush(new Color(255, 255, 255, 255));
    }

    private void InputElement_OnDoubleTapped(object? sender, TappedEventArgs e)
    {
        if(DataContext is FileManagerViewModel mv) 
            mv.FileDoubleTappedCommand.Execute(sender);
    }
}