using Avalonia.Controls.ApplicationLifetimes;
using DoorBell.Presentation.Development.ViewModels;
using DoorBell.Presentation.Development.Views;
using Microsoft.Extensions.DependencyInjection;

namespace DoorBell.Presentation;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddTransient<DevelopingViewModel>();

        return services;
    }

    public static void InitializeUI(this IServiceProvider provider, IApplicationLifetime applicationLifetime)
    {
        if (applicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var dataContext = provider.GetRequiredService<DevelopingViewModel>();
            desktop.MainWindow = new DevelopingWindow
            {
                DataContext = dataContext,
            };
        }
        else
        {
            throw new NotSupportedException("Only for desktop application.");
        }

    }
}
