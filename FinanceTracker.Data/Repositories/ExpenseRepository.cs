using FinanceTracker.Application.DTOs.Expense;
using FinanceTracker.Application.Interfaces;
using FinanceTracker.Domain.Data;
using FinanceTracker.DomainEntitites.entities;
using Microsoft.EntityFrameworkCore;
namespace FinanceTracker.Data.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly AppDbContext _context;
        public ExpenseRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Expense>> GetAllExpensesAsync(Guid userId)
        {
            return await _context.expenses.Include(e => e.Category)
                .Where(e => e.UserId == userId && !e.IsDeleted).OrderByDescending(e=>e.Date).ToListAsync();

        }
        public async Task<Expense?> GetExpenseByIdAsync(Guid id)
        {
            return await _context.expenses.Include(e => e.Category)
                .Where(e => e.Id == id && !e.IsDeleted).FirstOrDefaultAsync();
        }
        public async Task AddExpenseAsync(Expense expense)
        {
            await _context.expenses.AddAsync(expense);
           
        }
        public  Task UpdateExpenseAsync(Expense expense)
        {
            _context.expenses.Update(expense);
           return  Task.CompletedTask;
        }
        public  Task DeleteExpenseAsync(Expense expense)
        {

            //Not a hard delete, just a soft delete by setting the IsDeleted flag to true and recording the deletion time.
            expense.IsDeleted = true;
            _context.expenses.Update(expense);
            return Task.CompletedTask;
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

    } 
}
    
   

