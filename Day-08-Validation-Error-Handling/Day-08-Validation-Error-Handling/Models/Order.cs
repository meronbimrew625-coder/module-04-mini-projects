namespace Day08.ValidationErrorHandling.Models;

public enum OrderStatus { Pending, Accepted, Preparing, Delivered, Cancelled }
public sealed record Order(int Id, int RestaurantId, string CustomerMobileNumber, decimal TotalEtb, OrderStatus Status, DateTime CreatedAtUtc);
public sealed record Product(int Id, string Name, decimal UnitPriceEtb);
