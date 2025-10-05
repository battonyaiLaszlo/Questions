using Questions.Blazor.Services;
using Blazored.LocalStorage;

namespace Questions.Blazor.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddBlazoredLocalStorage();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IAdminsService, AdminsService>();
        

        
        return services;
    }
}