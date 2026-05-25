namespace EcommerceApi.Models;
public enum OrderStatus { Pending, Paid, Shipped, Delivered, Cancelled }
public class Cart { public Guid Id { get; set; } = Guid.NewGuid(); public string UserId { get; set; } = string.Empty; public List<CartItem> Items { get; set; } = new(); public DateTime CreatedAt { get; set; } = DateTime.UtcNow; }
public class CartItem { public int Id { get; set; } public Guid CartId { get; set; } public int ProductId { get; set; } public string ProductName { get; set; } = string.Empty; public decimal Price { get; set; } public int Quantity { get; set; } }
public class Order { public Guid Id { get; set; } = Guid.NewGuid(); public string UserId { get; set; } = string.Empty; public List<OrderItem> Items { get; set; } = new(); public decimal Total { get; set; } public OrderStatus Status { get; set; } = OrderStatus.Pending; public string? StripePaymentIntentId { get; set; } public DateTime CreatedAt { get; set; } = DateTime.UtcNow; }
public class OrderItem { public int Id { get; set; } public Guid OrderId { get; set; } public string ProductName { get; set; } = string.Empty; public decimal Price { get; set; } public int Quantity { get; set; } }
