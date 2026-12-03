using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DoorBell.Infrastructure.Hardware.Interfaces;
using DoorBell.Presentation.ViewModels;


namespace DoorBell.Presentation.Development.ViewModels;

public partial class DevelopingViewModel
    (
    IHardwareEvents hardwareEvents) : MainViewModel(hardwareEvents)
{
    const string OnLineState = "OnLine";
    const string SleepState = "Sleep";


    [ObservableProperty]
    public partial string CurrentState { get; set; } = OnLineState;





    [RelayCommand]
    public void TouchScreen()
    {
        CurrentState = OnLineState;
    }

    [RelayCommand]
    public void Ring()
    {
        CurrentState = OnLineState;
    }


    [RelayCommand]
    public void Sleep()
    {
        CurrentState = SleepState;
    }
}
