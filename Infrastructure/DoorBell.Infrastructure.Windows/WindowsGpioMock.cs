using DoorBell.Infrastructure.Hardware.Interfaces;

namespace DoorBell.Infrastructure.Windows;

internal class WindowsGpioMock : IHardwareEvents
{
    public Task Initialize(Action onRinging)
    {
        throw new NotImplementedException("Windows");
    }
}
