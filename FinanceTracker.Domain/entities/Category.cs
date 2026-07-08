using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceTracker.DomainEntitites.entities
{
    public class Category
    {

        [Key]
        public Guid CatagoryId { get; set; }

        [ForeignKey("UserId")]
        public Guid? UserId { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public bool IsSystem { get; set; }
        public ICollection<Expense> Expenses { get; set; } = new List<Expense>();


    }
}
