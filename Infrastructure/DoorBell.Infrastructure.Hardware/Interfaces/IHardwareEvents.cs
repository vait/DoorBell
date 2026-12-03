namespace DoorBell.Infrastructure.Hardware.Interfaces;

public interface IHardwareEvents : IDisposable
{
     Task Initialize(Action onRinging);
}
