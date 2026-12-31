using Insurance_Policy_Hierarchy.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance_Policy_Hierarchy.Models
{
    internal class SalesReport : IReportable
    {
        public void GenerateReport()
        {
            Console.WriteLine("Sales report generated successfully.");
        }
    
    }
}
