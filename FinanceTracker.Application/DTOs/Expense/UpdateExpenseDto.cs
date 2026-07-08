namespace FinanceTracker.Application.DTOs.Expense
{
    public class UpdateExpenseDto
    {
        public decimal? Amount { get; set; }
        public Guid CatagoryId { get; set; }
        public string? Title { get; set; }
        public string? Notes { get; set; }
        public DateTime? Date { get; set; }
    }
}
