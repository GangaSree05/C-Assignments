using Insurance_Policy_Hierarchy.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance_Policy_Hierarchy.Models
{
    internal class HealthPolicy : Policy
    {
        private int age;

        public HealthPolicy(string number, int age)
            : base(number, PolicyStatus.Active)
        {
            this.age = age;
        }

        public override double CalculatePremium()
        {
            return age * 500;
        }

    }
}
