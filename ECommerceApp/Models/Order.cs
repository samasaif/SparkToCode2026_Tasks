using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ECommerceApp.Models {
    public class Order
    {
        [Key] 
        public int OrderId { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; }

        // User (1:M)
        [ForeignKey("User")] 
        public int UserId { get; set; }

        public User User { get; set; }

        // Review (1:1)
        public Review Review { get; set; }

        // Product (M:M)
        public List<OrderProduct> OrderProducts { get; set; }
    }
}