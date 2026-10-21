using FinanceTracker.API.Services;
using FinanceTracker.Application.Interfaces;
using FinanceTracker.Application.Service;
using Microsoft.AspNetCore.Identity;

namespace FinanceTracker.API.Dependency_Injection
{
    public static class DependencyInjection 
    {
        public static IServiceCollection AddAPIServices(this IServiceCollection services)
        {
            services.AddScoped<IPasswordHasher, PasswordHasherService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IInsightService, InsightService>();
            return services;
        }
    }
}
