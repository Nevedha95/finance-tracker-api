using FinanceTracker.DomainEntitites.entities;

namespace FinanceTracker.Application.Interfaces
{
    public interface ICatagoryRepository
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync(Guid userId);
        Task<Category?> GetCategoryByIdAsync(Guid id);
        Task<bool> HasExpensesAsync(Guid categoryId);
        Task AddCategoryAsync(Category category);
        Task DeleteCategoryAsync(Category category);
        Task SaveChangesAsync();



    }
}
