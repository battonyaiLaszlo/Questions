using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Questions.DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Questions.DataAccess.Services;

namespace Questions.DataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DefaultConnection");
        
        services.AddDbContext<QuestionsDbContext>(options => options
            .UseSqlite(connectionString)
            .UseLazyLoadingProxies()
        );
        

        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IQuestionsService, QuestionsService>();
        services.AddScoped<IAnswersService, AnswersService>();
        services.AddScoped<IAnsweredByUsersService, AnsweredByUsersService>();
        
        return services;
    }
}