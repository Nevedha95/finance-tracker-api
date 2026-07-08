using FinanceTracker.Application.DTOs.Category;
using FinanceTracker.DomainEntitites.entities;

namespace FinanceTracker.Application.Interfaces
{
    public interface ICatagoryService
    {
        Task<IEnumerable<CatagoryResponseDto>> GetAllCategoriesAsync(Guid userId);
        Task<CatagoryResponseDto?> GetCategoryByIdAsync(Guid categoryId, Guid userId);
        Task<CatagoryResponseDto> AddCategoryAsync(Guid userId, CreateCatogryDto dto);
        Task DeleteCategoryAsync(Guid categoryId, Guid userId);
    }
}
