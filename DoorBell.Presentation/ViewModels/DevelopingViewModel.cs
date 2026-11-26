using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace DoorBell.Presentation.ViewModels;

public partial class DevelopingViewModel : MainViewModel
{
    [ObservableProperty]
    public partial IBrush? ScreenBackground { get; set; } = null;

    [RelayCommand]
    public void WakeUp()
    {
        ScreenBackground = null;
    }

    [RelayCommand]
    public void Ring()
    {
        ScreenBackground = null;
    }


    [RelayCommand]
    public void Sleep()
    {
        ScreenBackground = Brushes.Black;
    }
}
