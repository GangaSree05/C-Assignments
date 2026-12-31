using System;
using System.Collections.Generic;
using System.Text;

namespace Order_Validation_and_Notification.Models
{
    internal class OrderEventArgs : EventArgs
    {
        public int OrderId { get; }

        public OrderEventArgs(int orderId)
        {
            OrderId = orderId;
        }
    }
}
