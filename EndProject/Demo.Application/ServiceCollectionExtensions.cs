using Demo.Application.Services;
using DemoApp.Domain.Abstractions.ApplicationServices;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Application;

public static class ServiceCollectionExtensions
{
    public static void AddServicesApplication(this IServiceCollection services)
    {
        services.AddScoped<IImageService, ImageService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IVariantService, VariantService>();
        services.AddScoped<ICategoryService, CategoryService>();

    }

}