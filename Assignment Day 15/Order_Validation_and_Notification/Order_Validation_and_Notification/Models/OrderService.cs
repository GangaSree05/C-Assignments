using System;
using System.Collections.Generic;
using System.Text;

namespace Order_Validation_and_Notification.Models
{
    internal class OrderService
    {
        public event EventHandler<OrderEventArgs> OrderConfirmed;

        public void ConfirmOrder(Order order)
        {
            Console.WriteLine("\nOrder confirmed!");

            OrderConfirmed?.Invoke(
                this,
                new OrderEventArgs(order.OrderId));
        }
    }
}
