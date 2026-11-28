using CommunityToolkit.Mvvm.ComponentModel;

namespace ImageHotspotEditor.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Твой первый проект";
}
