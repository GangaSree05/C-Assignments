using Insurance_Policy_Hierarchy.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance_Policy_Hierarchy.Models
{
    class MotorPolicy(string number, double vehicleValue)
     : Policy(number, PolicyStatus.Active)
    {
        public override double CalculatePremium()
        {
            return vehicleValue * 0.05;
        }
    }
}

