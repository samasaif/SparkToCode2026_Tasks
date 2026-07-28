namespace ECommerceApp.Models;

public class Review
{
    public int ReviewId { get; set; }

    public int Rating { get; set; }

    public string Comment { get; set; }

    public DateTime ReviewDate { get; set; }

    // Foreign Key
    public int OrderId { get; set; }

    // Navigation Property
    public Order Order { get; set; }
}