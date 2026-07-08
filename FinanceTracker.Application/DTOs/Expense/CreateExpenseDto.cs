using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceTracker.Application.DTOs.Expense
{
    public class CreateExpenseDto
    {
      
        public decimal Amount { get; set; }
        public Guid CatagoryId { get; set; }
        public string Title { get; set; } 
        public string? Notes { get; set; } 
        public DateTime Date { get; set; }
    }
}
