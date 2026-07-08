using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceTracker.Application.DTOs.Category
{
    public class CreateCatogryDto
    {
       

       public Guid Id { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
       
    }
}
