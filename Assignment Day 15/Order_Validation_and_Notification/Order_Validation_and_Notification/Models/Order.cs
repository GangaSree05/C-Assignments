using System;
using System.Collections.Generic;
using System.Text;

namespace Order_Validation_and_Notification.Models
{
    internal class Order
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string Pincode { get; set; }
        public bool StockAvailable { get; set; }
        public DateTime CouponExpiry { get; set; }
        public string PaymentMode { get; set; }

        public Order(int id, decimal amount, string pincode,
            bool stock, DateTime expiry, string payment)
        {
            OrderId = id;
            Amount = amount;
            Pincode = pincode;
            StockAvailable = stock;
            CouponExpiry = expiry;
            PaymentMode = payment;
        }
    }
}
