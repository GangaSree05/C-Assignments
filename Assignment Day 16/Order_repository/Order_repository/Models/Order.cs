using System;
using System.Collections.Generic;
using System.Text;

namespace Order_repository.Models
{
    public class Order
    {
        public int OrderID { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public int ProductID { get; set; }

        public int Quantity { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; }
    }
}
}
