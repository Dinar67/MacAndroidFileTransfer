using System.Collections.Generic;
using Avalonia.Controls;
using MacAndroidFileTransfer.Views;

namespace MacAndroidFileTransfer.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private static MainViewModel _instance;

    private List<UserControl> _history = new();
    private UserControl _currentPage;

    public UserControl CurrentPage
    {
        get => _currentPage;
        set
        {
            _currentPage = value;
            (_currentPage.DataContext as ViewModelBase).Refresh();
            OnPropertyChanged();
        }
    }

    private int _pageIndex;

    private bool CanGoBack => _pageIndex > 0;

    public MainViewModel()
    {
        _instance = this;
        Navigate(new FileManagerView());
    }

    public static void Navigate(UserControl page)
    {
        if(_instance == null) return;
        _instance.CurrentPage = page;
        _instance._history.Add(page);
        _instance._pageIndex = _instance._history.Count - 1;
    }
    private static void NavigateOnHistory(int pageIndex)
    {
        if(_instance == null) return;
        _instance.CurrentPage = _instance._history[pageIndex];
    }

    public static void BackPage()
    {
        if(!_instance.CanGoBack) return;
        NavigateOnHistory(--_instance._pageIndex);
        _instance._history.RemoveAt(_instance._history.Count - 1);
    }
}