
using Retail_Domain_Modernisation.Models;
using RetailModernisation.Extensions;
using RetailModernisation.Models;

namespace RetailModernisation.Services;

public class OrderService
{
    // C# 14 Collection Expression
    private List<Order> orders =
    [
        new Order
        {
            OrderId = 101,
            ProductName = "Laptop",
            Quantity = 1,
            UnitPrice = 55000
        },
        new Order
        {
            OrderId = 102,
            ProductName = "Mouse",
            Quantity = 2,
            UnitPrice = 750
        }
    ];

    public void AddOrder(Order order)
    {
        if (order.IsValid())
        {
            orders.Add(order);
        }
    }

    public List<Order> GetOrders()
    {
        return orders;
    }

    public void UpdateCustomerAddress(
        Customer? customer,
        Address address)
    {
        // C# 14 Null-conditional assignment
        customer?.Address = address;
    }

    public void DisplayOrders()
    {
        foreach (var order in orders)
        {
            Console.WriteLine(
                $"Order ID: {order.OrderId}");

            Console.WriteLine(
                $"Product: {order.ProductName}");

            Console.WriteLine(
                $"Quantity: {order.Quantity}");

            Console.WriteLine(
                $"Total: {order.TotalAmount}");

            Console.WriteLine(
                $"Final Amount (10% discount): " +
                $"{order.CalculateFinalAmount(10)}");

            Console.WriteLine("-------------------------");
        }
    }
}
