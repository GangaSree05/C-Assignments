
namespace Loan_Rules_Test_Suite;

public class LoanEligibilityService
{
    // Rule 1: Age validation
    public bool CheckAge(int age)
    {
        return age >= 21 && age <= 60;
    }

    // Rule 2: Income validation
    public bool CheckIncome(decimal income)
    {
        return income > 0;
    }

    // Rule 3: EMI validation
    public bool CheckEMI(decimal income, decimal emi)
    {
        if (income <= 0 || emi < 0)
            return false;

        return emi / income <= 0.40m;
    }

    // Rule 4: Credit score category
    public string GetCreditCategory(int score)
    {
        return score switch
        {
            >= 750 and <= 850 => "Premium",
            >= 700 and < 750 => "Standard",
            >= 650 and < 700 => "Basic",
            >= 300 and < 650 => "High Risk",
            _ => "Not Eligible"
        };
    }

    // Credit score interest rate
    public decimal GetInterestRate(int score)
    {
        return score switch
        {
            >= 750 and <= 850 => 8.5m,
            >= 700 and < 750 => 10m,
            >= 650 and < 700 => 12m,
            >= 300 and < 650 => 15m,
            _ => 0m
        };
    }

    // Rule 5: Employment validation
    public bool CheckEmployment(string status)
    {
        return status == "Salaried" ||
               status == "Self-Employed";
    }

    // Rule 6: Existing loan validation
    public bool CheckExistingLoans(int count)
    {
        return count >= 0 && count <= 2;
    }

    // Overall eligibility
    public bool IsEligible(Applicant applicant)
    {
        return applicant != null
            && CheckAge(applicant.Age)
            && CheckIncome(applicant.MonthlyIncome)
            && CheckEMI(
                applicant.MonthlyIncome,
                applicant.MonthlyEMI)
            && GetCreditCategory(applicant.CreditScore)
                != "Not Eligible"
            && CheckEmployment(applicant.EmploymentStatus)
            && CheckExistingLoans(applicant.ExistingLoanCount);
    }
}
