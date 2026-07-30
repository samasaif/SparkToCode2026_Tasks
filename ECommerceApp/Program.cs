using System;
using System.Linq;
using ECommerceApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp
{
    internal class Program
    {
        // Shared DbContext - created ONCE, here, so every function below reuses
        // // the exact same instance instead of each function opening its own.
        static ProjectContext context = new ProjectContext();

        // Shared login state - 0 means "nobody is logged in".
        // // Set by Login(), read by any function that requires a logged-in user,
        // // reset back to 0 by Logout().
        static int loggedInUserId = 0;

        static void Main(string[] args)
        {
            bool exitApp = false;

            while (!exitApp)
            {
                Console.WriteLine("\n===== E-Commerce Console App =====");
                Console.WriteLine(" 1. Register New User");
                Console.WriteLine(" 2. Login");
                Console.WriteLine(" 3. Add New Category");
                Console.WriteLine(" 4. Add New Product");
                Console.WriteLine(" 5. View All Products");
                Console.WriteLine(" 6. Place an Order");
                Console.WriteLine(" 7. View My Orders");
                Console.WriteLine(" 8. View Order Details");
                Console.WriteLine(" 9. Add a Review for an Order");
                Console.WriteLine("10. View All Reviews for a Product");
                Console.WriteLine("11. Logout");
                Console.WriteLine(" 0. Exit");
                Console.Write("Enter your choice: ");

                int choice;
                try
                {
                    choice = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1: RegisterUser(); break;
                    case 2: Login(); break;
                    case 3: AddCategory(); break;
                    case 4: AddProduct(); break;
                    case 5: ViewAllProducts(); break;
                    case 6: PlaceOrder(); break;
                    case 7: ViewMyOrders(); break;
                    case 8: ViewOrderDetails(); break;
                    case 9: AddReview(); break;
                    case 10: ViewReviewsForProduct(); break;
                    case 11: Logout(); break;
                    case 0:
                        exitApp = true;
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        // ===================== FUNCTIONS =====================
        // // Every function below talks to the console itself AND uses the
        // // shared "context" field declared above - never create a new
        // // AppDbContext() inside any of these functions.

        // 1. Register New User
        static void RegisterUser()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Password: ");
            string password = Console.ReadLine();

            Console.Write("Enter Phone: ");
            string phone = Console.ReadLine();

            Console.Write("Enter Address: ");
            string address = Console.ReadLine();

            User user = new User
            {
                Name = name,
                Email = email,
                Password = password,
                Phone = phone,
                Address = address
            };

            context.Users.Add(user);
            context.SaveChanges();

            Console.WriteLine("User registered successfully!");
        }

        // 2. Login
        static void Login()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            User user = context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                loggedInUserId = user.UserId;
                Console.WriteLine($"Welcome {user.Name}!");
            }
            else
            {
                Console.WriteLine("Invalid email or password.");
            }
        }

        // 3. Add New Category
        static void AddCategory()
        {
            Console.Write("Category Name: ");
            string name = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Category category = new Category
            {
                CategoryName = name,
                Description = description
            };

            context.Categories.Add(category);
            context.SaveChanges();

            Console.WriteLine("Category added successfully!");
        }

        // 4. Add New Product
        static void AddProduct()
        {
            var categories = context.Categories.ToList();

            if (categories.Count == 0)
            {
                Console.WriteLine("No categories found");
                return;
            }

            Console.WriteLine("Categories:");

            foreach (var category in categories)
            {
                Console.WriteLine($"{category.CategoryId}. {category.CategoryName}");
            }

            Console.Write("Choose Category ID: ");
            int categoryId = int.Parse(Console.ReadLine());

            Console.Write("Product Name: ");
            string name = Console.ReadLine();

            Console.Write("Description: ");
            string description = Console.ReadLine();

            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Stock: ");
            int stock = int.Parse(Console.ReadLine());

            Product product = new Product
            {
                ProductName = name,
                Description = description,
                Price = price,
                Stock = stock,
                CategoryId = categoryId
            };

            context.Products.Add(product);
            context.SaveChanges();

            Console.WriteLine("Product added successfully!");
        }
        
        // 5. View All Products
        static void ViewAllProducts()
        {
            var products = context.Products.ToList();

            if (products.Count == 0)
            {
                Console.WriteLine("No products found");
                return;
            }

            foreach (var product in products)
            {
                Console.WriteLine("---------------------------");
                Console.WriteLine($"ID: {product.ProductId}");
                Console.WriteLine($"Name: {product.ProductName}");
                Console.WriteLine($"Price: {product.Price}");
                Console.WriteLine($"Stock: {product.Stock}");
                Console.WriteLine($"Category ID: {product.CategoryId}");
            }
        }

        // 6. Place an Order
        static void PlaceOrder()
        {
            if (loggedInUserId == 0)
            {
                Console.WriteLine("Please login first");
                return;
            }

            ViewAllProducts();

            Order order = new Order
            {
                UserId = loggedInUserId,
                OrderDate = DateTime.Now,
                Status = "Pending",
                TotalAmount = 0
            };

            context.Orders.Add(order);
            context.SaveChanges();

            decimal total = 0;

            while (true)
            {
                Console.Write("Enter Product ID (0 to finish): ");
                int productId = int.Parse(Console.ReadLine());

                if (productId == 0)
                    break;

                Product product = context.Products.Find(productId);

                if (product == null)
                {
                    Console.WriteLine("Product not found.");
                    continue;
                }

                Console.Write("Quantity: ");
                int quantity = int.Parse(Console.ReadLine());

                if (quantity > product.Stock)
                {
                    Console.WriteLine("Not enough stock");
                    continue;
                }

                OrderProduct orderProduct = new OrderProduct
                {
                    OrderId = order.OrderId,
                    ProductId = productId,
                    Quantity = quantity
                };

                context.OrderProducts.Add(orderProduct);

                product.Stock -= quantity;

                total += product.Price * quantity;
            }

            order.TotalAmount = total;

            context.SaveChanges();

            Console.WriteLine("Order placed successfully!");
        }

        // 7. View My Orders
        static void ViewMyOrders()
        {
            if (loggedInUserId == 0)
            {
                Console.WriteLine("Please login first.");
                return;
            }

            var orders = context.Orders
                .Where(o => o.UserId == loggedInUserId)
                .ToList();

            if (orders.Count == 0)
            {
                Console.WriteLine("No orders found.");
                return;
            }

            foreach (var order in orders)
            {
                Console.WriteLine("---------------------");
                Console.WriteLine($"Order ID: {order.OrderId}");
                Console.WriteLine($"Date: {order.OrderDate}");
                Console.WriteLine($"Total: {order.TotalAmount}");
                Console.WriteLine($"Status: {order.Status}");
            }
        }

        // 8. View Order Details
        static void ViewOrderDetails()
        {
            Console.Write("Enter Order ID: ");
            int orderId = int.Parse(Console.ReadLine());
            
            Order order = context.Orders.FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
            {
                Console.WriteLine("Order not found");
                return;
            }

            var orderProducts = context.OrderProducts.Where(op => op.OrderId == orderId).ToList();

            Console.WriteLine("\nProducts:");

            foreach (var item in orderProducts)
            {
                Product product = context.Products.FirstOrDefault(p => p.ProductId == item.ProductId);

                Console.WriteLine("------------------");
                Console.WriteLine($"Product: {product.ProductName}");
                Console.WriteLine($"Price: {product.Price}");
                Console.WriteLine($"Quantity: {item.Quantity}");
            }

            Console.WriteLine($"\nOrder Total: {order.TotalAmount}");

            Review review = context.Reviews.FirstOrDefault(r => r.OrderId == orderId);

            if (review != null)
            {
                Console.WriteLine("\nReview:");
                Console.WriteLine($"Rating: {review.Rating}");
                Console.WriteLine($"Comment: {review.Comment}");
                Console.WriteLine($"Date: {review.ReviewDate}");
            }
            else
            {
                Console.WriteLine("\nNo review for this order.");
            }
        }

        // 9. Add a Review for an Order
        static void AddReview()
        {
            if (loggedInUserId == 0)
            {
                Console.WriteLine("Please login first");
                return;
            }

            ViewMyOrders();

            Console.Write("Enter Order ID: ");
            int orderId = int.Parse(Console.ReadLine());

            Order order = context.Orders.FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
            {
                Console.WriteLine("Order not found");
                return;
            }

            // The order must belong to the logged-in user - reject otherwise.
            if (order.UserId != loggedInUserId)
            {
                Console.WriteLine("You can only review your own orders");
                return;
            }

            // Check if a review already exists
            Review existingReview = context.Reviews.FirstOrDefault(r => r.OrderId == orderId);

            if (existingReview != null)
            {
                Console.WriteLine("This order already has a review");
                return;
            }

            Console.Write("Rating (1-5): ");
            int rating = int.Parse(Console.ReadLine());

            Console.Write("Comment: ");
            string comment = Console.ReadLine();

            Review review = new Review
            {
                OrderId = orderId,
                Rating = rating,
                Comment = comment,
                ReviewDate = DateTime.Now
            };

            context.Reviews.Add(review);
            context.SaveChanges();

            Console.WriteLine("Review added successfully!");
        }

        // 10. View All Reviews for a Product
        static void ViewReviewsForProduct()
        {
            Console.Write("Enter Product ID: ");
            int productId = int.Parse(Console.ReadLine());

            var reviews = context.Reviews
                .Join(context.OrderProducts,
                    r => r.OrderId,
                    op => op.OrderId,
                    (r, op) => new { r, op })
                .Where(x => x.op.ProductId == productId)
                .ToList();

            if (reviews.Count == 0)
            {
                Console.WriteLine("No reviews found");
                return;
            }

            foreach (var item in reviews)
            {
                Console.WriteLine("--------------------");
                Console.WriteLine($"Rating: {item.r.Rating}");
                Console.WriteLine($"Comment: {item.r.Comment}");
                Console.WriteLine($"Date: {item.r.ReviewDate}");
            }
        }

        // 11. Logout
        static void Logout()
        {
            if (loggedInUserId == 0)
            {
                Console.WriteLine("No user is logged in");
                return;
            }

            loggedInUserId = 0;

            Console.WriteLine("Logged out successfully!");
        }
    }
}