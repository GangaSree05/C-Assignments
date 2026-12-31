using Insurance_Policy_Hierarchy.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance_Policy_Hierarchy.Models
{
    internal class HomePolicy : Policy
    {
        private double propertyValue;

        public HomePolicy(string number, double propertyValue)
            : base(number, PolicyStatus.Active)
        {
            this.propertyValue = propertyValue;
        }

        public override double CalculatePremium()
        {
            return propertyValue * 0.02;
        }

    }
}
