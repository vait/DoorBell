using DoorBell.Infrastructure.Development;
using DoorBell.Infrastructure.Hardware.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace DoorBell.Infrastructure.Hardware;

public static class DependencyInjection
{
    public static IServiceCollection AddHardware(this IServiceCollection services)
    {
        services.AddTransient<IHardwareEvents, WindowsGpioMock>();

        return services;
    }
}
