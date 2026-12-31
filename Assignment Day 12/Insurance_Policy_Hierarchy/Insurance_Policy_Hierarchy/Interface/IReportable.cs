using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance_Policy_Hierarchy.Interface
{
    public interface IReportable
    {
        void GenerateReport()
        {
            Console.WriteLine("Generating a general policy report...");
        }
    }
}
