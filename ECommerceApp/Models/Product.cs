namespace ECommerceApp.Models;

public class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string Description { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    // Foreign Key
    public int CategoryId { get; set; }

    // Navigation Property
    public Category Category { get; set; }

    // Navigation Property
    public List<OrderProduct> OrderProducts { get; set; } = new();
}