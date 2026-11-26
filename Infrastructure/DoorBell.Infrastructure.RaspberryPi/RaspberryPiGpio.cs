using DoorBell.Infrastructure.Hardware.Interfaces;

namespace DoorBell.Infrastructure.RaspberryPi;

internal class RaspberryPiGpio : IHardwareEvents
{
    public Task Initialize(Action onRinging)
    {
        throw new NotImplementedException("Pi");
    }
}
