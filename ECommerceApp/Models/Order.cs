namespace ECommerceApp.Models;

public class Order
{
    public int OrderId { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; }

    // Foreign Key
    public int UserId { get; set; }

    // Navigation Property
    public User User { get; set; }

    // Navigation Property
    public Review Review { get; set; }

    // Navigation Property
    public List<OrderProduct> OrderProducts { get; set; } = new();
}