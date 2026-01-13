using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MacAndroidFileTransfer.ViewModels;

public abstract class ViewModelBase : ObservableObject
{
    public virtual void Refresh() {}
}