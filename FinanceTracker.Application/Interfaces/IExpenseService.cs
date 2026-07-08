using FinanceTracker.Application.DTOs.Expense;

namespace FinanceTracker.Application.Interfaces
{
    public interface IExpenseService
    {
        Task<IEnumerable<ExpenseResponseDto>> GetAllExpenseByAsync(Guid userId);
        Task<ExpenseResponseDto?> GetExpenseByIdAsync(Guid expenseId, Guid userId);
        Task<ExpenseResponseDto> AddExpenseAsync(Guid userId, CreateExpenseDto dto);
        Task<ExpenseResponseDto?> UpdateExpenseAsync(Guid expenseId, Guid userId, UpdateExpenseDto dto);
        Task DeleteExpenseAsync(Guid expenseId, Guid userId);
    }
}
