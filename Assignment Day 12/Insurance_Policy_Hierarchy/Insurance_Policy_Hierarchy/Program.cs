using Insurance_Policy_Hierarchy.Interface;
using Insurance_Policy_Hierarchy.Models;

List<Policy> policies = new List<Policy>
        {
            new MotorPolicy("M101", 500000),
            new HealthPolicy("H101", 30),
            new TravelPolicy("T101", 10),
            new MotorPolicy("M102", 800000),
            new HealthPolicy("H102", 40),
            new TravelPolicy("T102", 15),
            new MotorPolicy("M103", 600000),
            new HomePolicy("HM101", 1000000)
        };

Console.WriteLine("INSURANCE POLICY DETAILS");
Console.WriteLine("------------------------");

// Runtime polymorphism
foreach (Policy policy in policies)
{
    policy.DisplayReport();
    Console.WriteLine();
}

Console.WriteLine("Total Policies: " + Policy.PolicyCount);

// Default interface method
Console.WriteLine("\nDEFAULT INTERFACE REPORT");

MotorPolicy motorPolicy = new("M104", 400000);

IReportable report = motorPolicy;
report.GenerateReport();

// Other interface implementations
Console.WriteLine("\nOTHER REPORTS");
IReportable customer = new CustomerReport();
customer.GenerateReport();

IReportable sales = new SalesReport();
sales.GenerateReport();
