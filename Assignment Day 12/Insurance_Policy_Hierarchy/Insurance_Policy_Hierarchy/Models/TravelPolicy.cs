using Insurance_Policy_Hierarchy.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance_Policy_Hierarchy.Models
{
    class TravelPolicy : Policy
    {
        private int travelDays;

        public TravelPolicy(string number, int travelDays)
            : base(number, PolicyStatus.Active)
        {
            this.travelDays = travelDays;
        }

        public override double CalculatePremium()
        {
            return travelDays * 200;
        }

    }
}
