using Avalonia.Controls;
using System.Diagnostics;
using Avalonia.Input;
using Avalonia.Media;
using MacAndroidFileTransfer.ViewModels;

namespace MacAndroidFileTransfer.Views;

public partial class MainView : UserControl
{
    public MainView()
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
        (DataContext as MainViewModel).FileDoubleTappedCommand.Execute(sender);
    }
}