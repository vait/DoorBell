using Avalonia.Controls.ApplicationLifetimes;
using DoorBell.Presentation.ViewModels;
using DoorBell.Presentation.Views;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace DoorBell.Presentation;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddTransient<MainViewModel>();

        return services;
    }

    public static void InitializeUI(this IServiceProvider provider, IApplicationLifetime applicationLifetime)
    {
        if (applicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            var dataContext = provider.GetRequiredService<MainViewModel>();
            singleView.MainView = new MainView
            {
                DataContext = dataContext
            };
        }
        else
        {
            throw new NotSupportedException("Only for desktop application.");
        }

    }
}
