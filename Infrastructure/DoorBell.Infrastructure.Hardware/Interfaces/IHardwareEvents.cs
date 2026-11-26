namespace DoorBell.Infrastructure.Hardware.Interfaces;

public interface IHardwareEvents
{
     Task Initialize(Action onRinging);
}
