
using Retail_Domain_Modernisation.Models;
using RetailModernisation.Models;

namespace RetailModernisation.Extensions;

public static class OrderExtensions
{
    extension(Order order)
    {
        public decimal CalculateDiscount(decimal percentage)
        {
            return order.TotalAmount * percentage / 100;
        }

        public decimal CalculateFinalAmount(decimal percentage)
        {
            return order.TotalAmount -
                   order.CalculateDiscount(percentage);
        }

        public bool IsValid()
        {
            return order.Quantity > 0 &&
                   order.UnitPrice > 0 &&
                   !string.IsNullOrWhiteSpace(order.ProductName);
        }
    }
}
