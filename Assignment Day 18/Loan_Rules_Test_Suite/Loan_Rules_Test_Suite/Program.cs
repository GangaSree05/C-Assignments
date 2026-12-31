
using Loan_Rules_Test_Suite;

LoanEligibilityService service = new LoanEligibilityService();

Applicant applicant = new Applicant
{
    Age = 25,
    MonthlyIncome = 50000,
    MonthlyEMI = 15000,
    CreditScore = 780,
    EmploymentStatus = "Salaried",
    ExistingLoanCount = 1
};

bool result = service.IsEligible(applicant);

Console.WriteLine("LOAN ELIGIBILITY CHECK");
Console.WriteLine("----------------------");

Console.WriteLine($"Age: {applicant.Age}");
Console.WriteLine($"Income: {applicant.MonthlyIncome}");
Console.WriteLine($"Credit Score: {applicant.CreditScore}");
Console.WriteLine($"Credit Category: {service.GetCreditCategory(applicant.CreditScore)}");
Console.WriteLine($"Interest Rate: {service.GetInterestRate(applicant.CreditScore)}%");

Console.WriteLine();

if (result)
{
    Console.WriteLine("Applicant is eligible for the loan.");
}
else
{
    Console.WriteLine("Applicant is not eligible for the loan.");
}
