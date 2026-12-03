using DoorBell.Infrastructure.Hardware.Interfaces;

namespace DoorBell.Infrastructure.Development;

internal class WindowsGpioMock : IHardwareEvents
{
    private Action? _onRinging = null;

    public void Dispose()
    {

    }

    public Task Initialize(Action onRinging)
    {
        _onRinging = onRinging;


        return Task.CompletedTask;
    }
}
