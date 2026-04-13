using Lab7_8.UI.Pages;
using Lab7_8.UI.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace Lab7_8.UI;

public static class DependencyInjection
{
    public static IServiceCollection RegisterPages(this IServiceCollection services)
    {
        services
            .AddSingleton<CarBrandsWindow>()
            .AddTransient<CarModelDetailsWindow>()
            .AddTransient<AddOrEditCarBrandWindow>()
            .AddTransient<AddOrEditCarModelWindow>();
        return services;
    }

    public static IServiceCollection RegisterViewModels(this IServiceCollection services)
    {
        services
            .AddSingleton<CarBrandsViewModel>()
            .AddTransient<CarModelDetailsViewModel>()
            .AddTransient<AddCarBrandViewModel>()
            .AddTransient<AddOrEditCarModelViewModel>();
        return services;
    }
}