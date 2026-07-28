namespace ECommerceApp.Models;

public class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; }

    public string Description { get; set; }

    // Navigation Property
    public List<Product> Products { get; set; } = new();
}