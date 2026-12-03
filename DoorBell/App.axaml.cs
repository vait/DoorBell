using Avalonia;
using Avalonia.Markup.Xaml;
using DoorBell.Infrastructure.Hardware;
using DoorBell.Presentation;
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
        services
            .AddPresentation()
            .AddHardware();

        var provider = services.BuildServiceProvider();
        provider.InitializeUI(ApplicationLifetime!);


        base.OnFrameworkInitializationCompleted();
    }
}