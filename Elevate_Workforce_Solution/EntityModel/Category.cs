using System.ComponentModel.DataAnnotations;

namespace Elevate_Workforce_Solution.EntityModel
{
    public class Category : Common
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}
