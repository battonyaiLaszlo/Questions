using AutoMapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Questions.DataAccess;
using Questions.DataAccess.Models;

namespace Questions.WebAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAutomapper(this IServiceCollection services)
    {
        var automapperConfig = new MapperConfiguration(cfg => cfg.AddProfile(new MappingProfile()));
        automapperConfig.AssertConfigurationIsValid();
        
        services.AddAutoMapper(typeof(MappingProfile));
        
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });
        
        return services;
    }
}