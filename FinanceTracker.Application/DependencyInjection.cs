using FinanceTracker.Application.Service;
using FinanceTracker.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;


namespace FinanceTracker.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IExpenseService, ExpenseService>();
            services.AddScoped<ICatagoryService, CatagoryService>();
           services.AddScoped<IInsightService, InsightService>();
            return services;
        }
    }
}
