using System.ComponentModel.DataAnnotations;

namespace ECommerceApp.Models
{
    public class Category
    {
        [Key] 
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string Description { get; set; }

        // Navigation Property - Has (1:M)
        public List<Product> Products { get; set; }
    }
}