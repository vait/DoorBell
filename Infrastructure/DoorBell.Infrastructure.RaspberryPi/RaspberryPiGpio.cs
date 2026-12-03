using DoorBell.Infrastructure.Hardware.Interfaces;
using System.Device.Gpio;

namespace DoorBell.Infrastructure.RaspberryPi;

internal class RaspberryPiGpio : IHardwareEvents
{
    private Action? _onRinging = null;
    const int bellPin = 17;
    private readonly GpioController _controller;
    private readonly CancellationTokenSource _tokenSource;

    public RaspberryPiGpio()
    {
        _controller = new GpioController();
        _tokenSource = new CancellationTokenSource();
    }


    public Task Initialize(Action onRinging)
    {
        /*        _controller.OpenPin(bellPin, PinMode.InputPullUp);
                _controller.RegisterCallbackForPinValueChangedEvent(
                     bellPin,
                     PinEventTypes.Falling,
                     OnBellPressed
                 );*/

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _tokenSource.Cancel();
        _tokenSource.Dispose();
    }
}
