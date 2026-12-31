using System;
using System.Collections.Generic;
using System.Text;

namespace Order_repository.Models
{
    public class OrderSummary
    {
        public int OrderID { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; }
    }
}
