using FinanceTracker.Application.DTOs.Expense;
using FinanceTracker.DomainEntitites.entities;

namespace FinanceTracker.Application.Interfaces
{
    public interface IExpenseRepository
    {
        Task<IEnumerable<Expense>> GetAllExpensesAsync(Guid userId);
        Task<Expense?> GetExpenseByIdAsync(Guid id);
        Task AddExpenseAsync(Expense expense);
        Task UpdateExpenseAsync(Expense expense);
        Task DeleteExpenseAsync(Expense expense);
        Task SaveChangesAsync();
    }
}
