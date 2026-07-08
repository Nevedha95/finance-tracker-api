using FinanceTracker.Application.DTOs.Expense;
using FinanceTracker.Application.Interfaces;
using FinanceTracker.Application.Middleware;
using FinanceTracker.DomainEntitites.entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FinanceTracker.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        public readonly IExpenseService _expenseService;
        public ExpensesController(IExpenseService expenseService)
        {
            _expenseService = expenseService;

        }
        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
                throw new UnauthorizedException("Invalid token");
            return Guid.Parse(userIdClaim);
        }
        [HttpGet]
        public async Task<ActionResult<ExpenseResponseDto>> GetAll()
        {
            var _userId = GetUserId();
            var result = await _expenseService.GetAllExpenseByAsync(_userId);
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ExpenseResponseDto>> GetExpenseByIdAsync(Guid id)
        {
            var _userId = GetUserId();
            var getExpenseById = await _expenseService.GetExpenseByIdAsync(id, _userId);
            //if (getExpenseById == null)
            //{
            //    return NotFound("No expense for the User");
            //}
            return Ok(getExpenseById);
        }
        [HttpPost]
        public async Task<ActionResult<ExpenseResponseDto>> AddExpenseAsync( [FromBody]CreateExpenseDto dto)
        {
            var _userId = GetUserId();
            //if (userId == Guid.Empty)
            //{
            //    return BadRequest("cannot add no user found");

            //}
            var addExpense = await _expenseService.AddExpenseAsync(_userId, dto);
            // return CreatedAtAction(nameof(GetExpenseByIdAsync), new { id = addExpense.Id  },addExpense);
            return Created($"/api/expenses/{addExpense.Id}", addExpense);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<ExpenseResponseDto>> UpdateExpenseAsync(Guid expenseId,[FromBody] UpdateExpenseDto dto)
        {
          
            var _userId = GetUserId();
            var updateExpense = await _expenseService.UpdateExpenseAsync(expenseId, _userId, dto);
            return Ok(updateExpense);

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteExpenseAsync(Guid expenseId)
        {
            var _userId = GetUserId();
            await _expenseService.DeleteExpenseAsync(expenseId, _userId);
            return NoContent();
        }
    }
}
