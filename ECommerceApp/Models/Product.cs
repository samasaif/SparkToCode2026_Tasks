using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ECommerceApp.Models
{
    public class Product
    {
        [Key] public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        // Category (1:M)
        [ForeignKey("Category")] 
        public int CategoryId { get; set; }

        public Category Category { get; set; }

        // Order M:M
        public List<OrderProduct> OrderProducts { get; set; }
    }
}