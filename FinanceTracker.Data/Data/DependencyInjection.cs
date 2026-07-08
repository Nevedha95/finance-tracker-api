using FinanceTracker.Data.Repositories;
using FinanceTracker.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
namespace FinanceTracker.Data.Data

{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<ICatagoryRepository, CatagoryRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            return services;
        }
    }
}
