using System;
using System.Collections.Generic;
using System.Text;

namespace Retail_Domain_Modernisation.Models
{
    internal class Custome
    {
        public string Name
        {
            get;
            set
            {
                field = string.IsNullOrWhiteSpace(value)
                    ? "Guest"
                    : value.Trim();
            }
        }

        public string Email
        {
            get;
            set
            {
                field = string.IsNullOrWhiteSpace(value)
                    ? "unknown@example.com"
                    : value.Trim().ToLowerInvariant();
            }
        }

        public Address? Address { get; set; }
    }
}
