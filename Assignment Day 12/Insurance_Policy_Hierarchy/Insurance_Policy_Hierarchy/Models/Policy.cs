using Insurance_Policy_Hierarchy.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance_Policy_Hierarchy.Models
{
    public abstract class Policy
    {
        private string policyNumber;

        public string PolicyNumber
        {
            get => policyNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Policy number cannot be empty.");

                policyNumber = value;
            }
        }

        public PolicyStatus Status { get; set; }

        public static int PolicyCount = 0;

        public Policy(string policyNumber, PolicyStatus status)
        {
            PolicyNumber = policyNumber;
            Status = status;
            PolicyCount++;
        }

        public abstract double CalculatePremium();

        public virtual void DisplayReport()
        {
            Console.WriteLine($"Policy: {PolicyNumber}");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine($"Premium: Rs.{CalculatePremium():F2}");
        }
    }
}
