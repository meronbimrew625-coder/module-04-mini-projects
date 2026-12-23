using Day12Authorization.Models;

namespace Day12Authorization.Data;

public sealed class DemoData
{
    public static readonly Guid CustomerA = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    public static readonly Guid CustomerB = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
    public static readonly Guid OwnerA = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
    public static readonly Guid CourierA = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
    public static readonly Guid Admin = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
    public static readonly Guid RestaurantA = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid RestaurantB = Guid.Parse("22222222-2222-2222-2222-222222222222");

    private readonly Dictionary<Guid, Order> _orders = new()
    {
        [Guid.Parse("10000000-0000-0000-0000-000000000001")] = new Order
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000001"),
            CustomerId = CustomerA, RestaurantId = RestaurantA, CourierId = CourierA,
            Status = "Placed", TotalEtb = 850m
        },
        [Guid.Parse("10000000-0000-0000-0000-000000000002")] = new Order
        {
            Id = Guid.Parse("10000000-0000-0000-0000-000000000002"),
            CustomerId = CustomerB, RestaurantId = RestaurantB, CourierId = Guid.Empty,
            Status = "Placed", TotalEtb = 420m
        }
    };

    public Order? FindOrder(Guid id) => _orders.GetValueOrDefault(id);
    public IReadOnlyCollection<Order> Orders => _orders.Values.ToArray();
}
