using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceTracker.DomainEntitites.entities
{
    public class Budget
    {
        public Guid Id { get; set; }
        [ForeignKey("UserId")]
        public Guid UserId { get; set; }
        [ForeignKey("CatagoryId")]
        public Guid CatagoryId { get; set; }
        public decimal LimitAmount { get; set; }
        public int Month { get; set; }
        public int First {  get; set; }

    }
}
