using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceTracker.DomainEntitites.entities
{
    public class Expense
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
       
        public Guid CatagoryId { get; set; }
        [ForeignKey("UserId")]
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime DeletedAt   { get; set; }
        public bool IsRecurring { get; set; }
        [ForeignKey("CatagoryId")]
        public Category Category { get; set; } = null!;
    }
}
