using FinanceTracker.Application.DTOs.Category;
using FinanceTracker.Application.Interfaces;
using FinanceTracker.Application.Middleware;
using FinanceTracker.Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinanceTracker.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CatagoriesController : ControllerBase
    {
        private readonly ICatagoryService _catagoryService;
        public CatagoriesController(ICatagoryService catagoryService)
        {
            _catagoryService = catagoryService;
        }
        
        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                throw new UnauthorizedException("Invalid token");
            return Guid.Parse(userIdClaim);
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CatagoryResponseDto>>> GetAll()
        {
            var _userId = GetUserId();
            var result = await _catagoryService.GetAllCategoriesAsync(_userId);
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CatagoryResponseDto>> GetById(Guid id)
        {
            var _userId = GetUserId();
            var category = await _catagoryService.GetCategoryByIdAsync(id, _userId);
            if (category == null) return NotFound();
            
            return Ok(category);
        }
        [HttpPost]
        public async Task<ActionResult<CatagoryResponseDto>> Add(
         [FromBody] CreateCatogryDto dto)
        {
            var _userId = GetUserId();
            var category = await _catagoryService.AddCategoryAsync(_userId, dto);
            return CreatedAtAction(nameof(GetById),
                new { id = category.Id }, category);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var _userId = GetUserId();
            await _catagoryService.DeleteCategoryAsync(_userId, id);
            return NoContent();

           
        }
    }
}
