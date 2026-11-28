using CommunityToolkit.Mvvm.ComponentModel;

namespace Personal.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Твой второй проект";
}
