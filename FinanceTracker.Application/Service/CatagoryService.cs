using FinanceTracker.Application.DTOs.Category;
using FinanceTracker.Application.Interfaces;
using FinanceTracker.Application.Middleware;
using FinanceTracker.DomainEntitites.entities;

namespace FinanceTracker.Application.Service
{
    public class CatagoryService : ICatagoryService
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ICatagoryRepository _catagoryRepository;

        public CatagoryService(ICatagoryRepository catagoryRepository, IExpenseRepository expenseRepository)
        {
            _catagoryRepository = catagoryRepository;
            _expenseRepository = expenseRepository;
        }
        public async Task<IEnumerable<CatagoryResponseDto>> GetAllCategoriesAsync(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
            }
            var catagories = await _catagoryRepository.GetAllCategoriesAsync(userId);
            var result =new  List<CatagoryResponseDto>();
            foreach (var catagory in catagories)
            {
                result.Add(new CatagoryResponseDto
                {
                    Id = catagory.CatagoryId,
                    Name = catagory.Name,
                    Icon = catagory.Icon
                });
            }
            return result;
        }

        public async Task<CatagoryResponseDto?> GetCategoryByIdAsync(Guid categoryId, Guid userId)
        {
            if (userId == Guid.Empty)
            { 
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
            }
            var catagory = await _catagoryRepository.GetCategoryByIdAsync(categoryId);
            if (catagory == null)
                return null;

            // allow system categories
            if (catagory.UserId != null && catagory.UserId != userId)
                return null;
            return new CatagoryResponseDto
            {
                Id = catagory.CatagoryId,
                Name = catagory.Name,
                Icon = catagory.Icon
            };
        }

        public async Task<CatagoryResponseDto> AddCategoryAsync(Guid userId, CreateCatogryDto dto)
        {
            if (userId == Guid.Empty)
            { 
                throw new ArgumentException("User ID cannot be empty.", nameof(userId));
            }
            var catagory = new Category
            { 
                CatagoryId = Guid.NewGuid(),
                UserId = userId,
                Name = dto.Name,
                Icon = dto.Icon,
                IsSystem = false

            };
            await _catagoryRepository.AddCategoryAsync(catagory);
            await _catagoryRepository.SaveChangesAsync();
            return new CatagoryResponseDto
            {
                Id = catagory.CatagoryId,
                Name = catagory.Name,
                Icon = catagory.Icon
            };
        }

        public async Task DeleteCategoryAsync(Guid categoryId, Guid userId)
        {

            if (userId == Guid.Empty)
            { 
                throw new ValidationException("User ID cannot be empty.");
            }
            var catagory = await _catagoryRepository.GetCategoryByIdAsync(categoryId);
            if(catagory == null)
            {
                throw new NotFoundException("Category not found for the user.");
            }
            if(catagory.UserId!=userId)
            {
                throw new ForbiddenException("User is not found");
            }
            if (catagory.IsSystem)
                throw new ValidationException("Cannot delete system categories");
            var hasexpenses = await _catagoryRepository.HasExpensesAsync(categoryId);
            if(hasexpenses)
            {
                throw new ValidationException("Cannot delete category with associated expenses.");
            }
            await _catagoryRepository.DeleteCategoryAsync(catagory);
            await _catagoryRepository.SaveChangesAsync();


        }
    }
}
