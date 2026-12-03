using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DoorBell.Infrastructure.Hardware.Interfaces;

namespace DoorBell.Presentation.ViewModels;

public partial class MainViewModel(
    IHardwareEvents hardwareEvents) : ViewModelBase
{



    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";


    [RelayCommand]
    public void Close()
    {
        Environment.Exit(0);
    }


    [RelayCommand]
    public void OnLoaded(RoutedEventArgs e)
    {
        hardwareEvents.Initialize(OnRinging)
            .ContinueWith(Continuation);
    }


    [RelayCommand]
    public void Save()
    {

        if (Greeting == "ring")
        {
            Greeting = "off";
        }
        else
        {
            Greeting = "ring";
        }



        /*

          if (_tokenSource == null)
          {
              _controller = new GpioController();
              _tokenSource = new CancellationTokenSource();


              Test(_tokenSource.Token).ContinueWith(x => { });
          }
          else
          {
              _tokenSource.Cancel();
              _tokenSource.Dispose();
              _tokenSource = null;


              _controller.UnregisterCallbackForPinValueChangedEvent(
                  bellPin,
                  OnBellPressed
              );

              _controller.ClosePin(bellPin);
              _controller.Dispose();

              _controller = null;
          }


          // Логика при нажатии*/
    }

    private void  OnRinging()
    {
        Greeting = "ring";
        Task.Delay(2000)
            .ContinueWith(_ =>
            {
                Greeting = "off";
            });
    }

    private void Continuation(Task task)
    {
        if (task.IsFaulted)
        {
            //Logger
        }
    }

    /* private async Task Test(CancellationToken ct)
     {
         // Номер GPIO (физический пин 11)

         try
         {
             //using var controller = new GpioController();

             Console.WriteLine("Opening pin");



             Console.WriteLine("Pin opened");

             /*while (!ct.IsCancellationRequested)
             {
                 Console.WriteLine("Waiting for signal");

                 await controller.WaitForEventAsync(
                     bellPin,
                     PinEventTypes.Falling,
                     ct
                 );

                 if (ct.IsCancellationRequested)
                     break;

                 Console.WriteLine("Signal detected");

                 Greeting = "ring";

                 await Task.Delay(1000, ct);

                 Greeting = "off";

                 Console.WriteLine("Reset");
             }*/
    /*     _controller.RegisterCallbackForPinValueChangedEvent(
             bellPin,
             PinEventTypes.Falling,
             OnBellPressed
         );


     }
     catch (OperationCanceledException)
     {
         Console.WriteLine("Bell listener stopped");
     }
     catch (Exception ex)
     {
         Console.WriteLine(ex);
     }

 }

 private async void OnBellPressed(object? sender, PinValueChangedEventArgs args)
 {
     if (args.ChangeType != PinEventTypes.Falling)
         return;


     Greeting = "ring";

     Console.WriteLine(args.ChangeType);

     await Task.Delay(1000);

     /*
      *    var now = DateTime.UtcNow;

 if ((now - _lastPress).TotalMilliseconds < 200)
     return;*/

    /*   Greeting = "off";

       Console.WriteLine();
       Console.WriteLine();
       Console.WriteLine();
   }*/



}
