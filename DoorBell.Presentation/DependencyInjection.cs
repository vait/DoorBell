using DoorBell.Presentation.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace DoorBell.Presentation
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPresentation(this IServiceCollection services)
        {
            services.AddTransient<MainViewModel>();
            services.AddTransient<DevelopingViewModel>();



            // Регистрация сервисов и хендлеров слоя Application
            return services;
        }
    }
}
