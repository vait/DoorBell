using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using DoorBell.Infrastructure.Hardware;
using DoorBell.Presentation;
using DoorBell.Presentation.ViewModels;
using DoorBell.Presentation.Views;
using Microsoft.Extensions.DependencyInjection;

namespace DoorBell;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var services = new ServiceCollection();
        services.AddPresentation()
            .AddHardware();

        var provider = services.BuildServiceProvider();


        //Windows Developing mode
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var dataContext = provider.GetRequiredService<DevelopingViewModel>();
            desktop.MainWindow = new DevelopingWindow
            {
                DataContext = dataContext,
            };
        }

        //Debian Release mode
        if (ApplicationLifetime is ISingleViewApplicationLifetime singleView)
        {
            var dataContext = provider.GetRequiredService<MainViewModel>();
            singleView.MainView = new MainView
            {
                DataContext = dataContext
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}