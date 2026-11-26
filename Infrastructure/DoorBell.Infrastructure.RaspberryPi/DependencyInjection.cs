using DoorBell.Infrastructure.Hardware.Interfaces;
using DoorBell.Infrastructure.RaspberryPi;
using Microsoft.Extensions.DependencyInjection;

namespace DoorBell.Infrastructure.Hardware;

public static class DependencyInjection
{
    public static IServiceCollection AddHardware(this IServiceCollection services)
    {
        services.AddTransient<IHardwareEvents, RaspberryPiGpio>();

        return services;
    }
}
