using FinanceTracker.Application.DTOs.Expense;
using FinanceTracker.Application.Interfaces;
using FinanceTracker.Application.Middleware;
using FinanceTracker.DomainEntitites.entities;

namespace FinanceTracker.Application.Service
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ICatagoryRepository _catagoryRepository;
        public ExpenseService(IExpenseRepository expenseRepository,ICatagoryRepository catagoryRepository) 
        {
            _expenseRepository = expenseRepository;
            _catagoryRepository = catagoryRepository;
        } 
        public async Task<IEnumerable<ExpenseResponseDto>> GetAllExpenseByAsync(Guid userId)
        { 

            //1.List of All Expense Based on UserId
            if(userId == Guid.Empty)
            {
                throw new ArgumentException("User Id is required");
            }
            
           var expenses = await _expenseRepository.GetAllExpensesAsync(userId);
           
            var result = new List<ExpenseResponseDto>();
            foreach (var item in expenses)
            {
                result.Add(new ExpenseResponseDto
                {
                    Id = item.Id,
                    Title = item.Title,
                    Amount = item.Amount,
                    Date = item.Date,
                    Notes = item.Notes,
                    CategoryName = item.Category.Name,
                    CreatedAt = item.CreatedAt


                });

                
            }
          

            return result;

        }
        public async Task<ExpenseResponseDto?> GetExpenseByIdAsync(Guid expenseId, Guid userId)
        {
            //check if user is not null || if expenseId is not null
            if (userId == Guid.Empty)
            {
                throw new NotFoundException("UserId is required");
            }
            if (expenseId == Guid.Empty)
            {
                throw new NotFoundException("There is no expense for the user Found");
            }
            var expense = await _expenseRepository.GetExpenseByIdAsync(expenseId);
            if(expense == null || expense.UserId != userId)
            {
                throw new ForbiddenException("Forbidden could not access");
            }
            
            return new ExpenseResponseDto
            {
                Id=expense.Id,
                Title =expense.Title,
                Amount = expense.Amount,
                Date = expense.Date,
                Notes = expense.Notes,
                CategoryName = expense.Category.Name,
                CreatedAt = expense.CreatedAt
            };
            
        }
        public async Task<ExpenseResponseDto> AddExpenseAsync(Guid userId, CreateExpenseDto dto)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentException("User Id is required");
            }
            var catagory = await _catagoryRepository.GetCategoryByIdAsync(dto.CatagoryId);
            if (catagory == null)
            {
                throw new ArgumentException("There is no category for the user Found");
            }
            var addList = new Expense
            {
                Id = Guid.NewGuid(),
                Title = dto.Title,
                Amount = dto.Amount,
                Date = dto.Date,
                Notes = dto.Notes,
                CatagoryId = dto.CatagoryId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false,


            };
            await _expenseRepository.AddExpenseAsync(addList);
            await _expenseRepository.SaveChangesAsync();
            return new ExpenseResponseDto
            {
                Id = addList.Id,
                Title = addList.Title,
                Amount = addList.Amount,
                Date = addList.Date,
                Notes = addList.Notes,
                CategoryName = catagory.Name,
                CreatedAt = addList.CreatedAt


            };

        }
        public async Task<ExpenseResponseDto?> UpdateExpenseAsync(Guid expenseId, Guid userId, UpdateExpenseDto dto)
        {
        var expense = await _expenseRepository.GetExpenseByIdAsync(expenseId);
            if (expense == null)
                throw new NotFoundException("Expense not found");
            if (expense.UserId != userId)
                throw new ForbiddenException("You do not own this expense");
            var catagory = await _catagoryRepository.GetCategoryByIdAsync(dto.CatagoryId);
            if (catagory == null)
            {
                throw new NotFoundException("There is no category for the user Found");
            }
            expense.Title = dto.Title ?? expense.Title;
            expense.Amount = dto.Amount ?? expense.Amount;
            expense.Date = dto.Date ?? expense.Date;
            expense.Notes = dto.Notes ?? expense.Notes;
            expense.CatagoryId = dto.CatagoryId != Guid.Empty ? dto.CatagoryId : expense.CatagoryId;
            //Update will stop EF fromtracking
            //await _expenseRepository.UpdateExpenseAsync(expense);
            await _expenseRepository.SaveChangesAsync();
            return new ExpenseResponseDto
            {
                Id = expense.Id,
                Title = expense.Title,
                Amount = expense.Amount,
                Date = expense.Date,
                Notes = expense.Notes,
                CategoryName = catagory.Name,
                CreatedAt = expense.CreatedAt
            };

        }
        public async Task DeleteExpenseAsync(Guid expenseId, Guid userId)
        {
            var expense = await _expenseRepository.GetExpenseByIdAsync(expenseId);
            if (expense == null || expense.UserId != userId)
            {
                throw new ArgumentException("There is no expense for the user Found");
            }
            expense.IsDeleted = true;
            expense.DeletedAt = DateTime.UtcNow;
            await _expenseRepository.UpdateExpenseAsync(expense);
            await _expenseRepository.SaveChangesAsync();
            
        }

    }
}
