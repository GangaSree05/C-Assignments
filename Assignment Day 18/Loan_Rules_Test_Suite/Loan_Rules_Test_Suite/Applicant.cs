
namespace Loan_Rules_Test_Suite;

public class Applicant
{
    public int Age { get; set; }

    public decimal MonthlyIncome { get; set; }

    public decimal MonthlyEMI { get; set; }

    public int CreditScore { get; set; }

    public string EmploymentStatus { get; set; } = "";

    public int ExistingLoanCount { get; set; }
}
