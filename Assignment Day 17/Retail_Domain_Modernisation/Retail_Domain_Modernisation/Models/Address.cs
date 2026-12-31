using System;
using System.Collections.Generic;
using System.Text;

namespace Retail_Domain_Modernisation.Models
{
    internal class Address
    {
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Pincode { get; set; } = string.Empty;
    }
}
