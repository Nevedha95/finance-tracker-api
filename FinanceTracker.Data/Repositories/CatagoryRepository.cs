using FinanceTracker.Application.Interfaces;
using FinanceTracker.Domain.Data;
using FinanceTracker.DomainEntitites.entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Data.Repositories
{
    public class CatagoryRepository:ICatagoryRepository
    {
        private readonly AppDbContext _appDbContext;
        public CatagoryRepository(AppDbContext appDbContext) 
        {
            _appDbContext = appDbContext;
        }
        public async Task<IEnumerable<Category>> GetAllCategoriesAsync(Guid userId)
        {
            return await _appDbContext.categories.Where(c =>c.UserId==null || c.UserId==userId).ToListAsync();
        }
        public async Task<Category?> GetCategoryByIdAsync(Guid id)
        {
            return await _appDbContext.categories.Where(c =>c.CatagoryId==id).FirstOrDefaultAsync();
        }
        public async Task<bool> HasExpensesAsync(Guid categoryId)
        {
            return await _appDbContext.expenses
                .AnyAsync(c => c.CatagoryId == categoryId && !c.IsDeleted);
        }
        public async Task AddCategoryAsync(Category category)
        { 
         await _appDbContext.categories.AddAsync(category);
            
        }
        public  Task DeleteCategoryAsync(Category category)
        {

            _appDbContext.categories.Remove(category);
            return Task.CompletedTask;

        }
        public async Task SaveChangesAsync()
        {
            await _appDbContext.SaveChangesAsync();
        }
    }
}
