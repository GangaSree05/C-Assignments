using Insurance_Policy_Hierarchy.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance_Policy_Hierarchy.Models
{
    internal class CustomerReport : IReportable
    {
        public void GenerateReport()
        {
            Console.WriteLine("Customer report generated successfully.");
        }
    
    }
}
