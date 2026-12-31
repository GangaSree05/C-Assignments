//qn 2
// Applicant Details

int age = 30;
decimal monthlyIncome = 50000m;
decimal existingMonthlyEMI = 10000m;
decimal requestedMonthlyEMI = 5000m;
int creditScore = 720;
string? employmentType = "Salaried";
int existingLoanCount = 1;

// Eligibility Results

bool ageEligible = false;
bool incomeEligible = false;
bool creditEligible = false;
bool employmentEligible = false;
bool loanEligible = false;
bool finalEligible = false;

// Rule 1: Age Eligibility

if (age >= 21 && age <= 60)
{
    ageEligible = true;
    Console.WriteLine("Age: Eligible");
}
else
{
    Console.WriteLine("Age: Not Eligible");
}

// Rule 2: Income-to-EMI Ratio

if (monthlyIncome > 0)
{
    decimal emiRatio =
        (existingMonthlyEMI + requestedMonthlyEMI) / monthlyIncome;

    if (emiRatio <= 0.40m)
    {
        incomeEligible = true;
        Console.WriteLine("Income: Eligible");
    }
    else
    {
        Console.WriteLine("Income: Not Eligible");
    }
}
else
{
    Console.WriteLine("Income: Invalid");
}

// Rule 3: Credit Score Eligibility

if (creditScore >= 300 && creditScore <= 850)
{
    creditEligible = true;
    Console.WriteLine("Credit Score: Eligible");
}
else
{
    Console.WriteLine("Credit Score: Not Eligible");
}

// Switch Expression: Loan Product and Interest Rate

string loanProduct = creditScore switch
{
    >= 750 and <= 850 => "Premium Loan",
    >= 700 and < 750 => "Standard Loan",
    >= 650 and < 700 => "Basic Loan",
    >= 300 and < 650 => "High Risk Loan",
    _ => "Invalid Score"
};

decimal interestRate = creditScore switch
{
    >= 750 and <= 850 => 8.5m,
    >= 700 and < 750 => 10.0m,
    >= 650 and < 700 => 12.0m,
    >= 300 and < 650 => 15.0m,
    _ => 0m
};

Console.WriteLine($"Loan Product: {loanProduct}");
Console.WriteLine($"Interest Rate: {interestRate}%");

// Rule 4: Employment Eligibility

if (employmentType == "Salaried")
{
    employmentEligible = true;
    Console.WriteLine("Employment: Eligible");
}
else if (employmentType == "Self-employed")
{
    employmentEligible = true;
    Console.WriteLine("Employment: Eligible");
}
else
{
    Console.WriteLine("Employment: Not Eligible");
}

// Rule 5: Existing Loan Eligibility

if (existingLoanCount <= 2 && existingLoanCount >= 0)
{
    loanEligible = true;
    Console.WriteLine("Existing Loans: Eligible");
}
else
{
    Console.WriteLine("Existing Loans: Not Eligible");
}

// Rule 6: Final Loan Decision

if (ageEligible == true)
{
    if (incomeEligible == true)
    {
        if (creditEligible == true)
        {
            if (employmentEligible == true)
            {
                if (loanEligible == true)
                {
                    finalEligible = true;
                }
            }
        }
    }
}

if (finalEligible == true)
{
    Console.WriteLine("\nLoan Status: APPROVED");
}
else
{
    Console.WriteLine("\nLoan Status: REJECTED");
}

// Final Applicant Details

Console.WriteLine("\n----- LOAN DETAILS -----");

Console.WriteLine($"Age: {age}");
Console.WriteLine($"Monthly Income: {monthlyIncome}");
Console.WriteLine($"Credit Score: {creditScore}");
Console.WriteLine($"Employment: {employmentType}");
Console.WriteLine($"Existing Loans: {existingLoanCount}");
Console.WriteLine($"Loan Product: {loanProduct}");
Console.WriteLine($"Interest Rate: {interestRate}%");

//qn 3

int creditScore = 720;
string loanProduct = creditScore switch
{
    >= 750 and <= 850 => "Premium Loan",
    >= 700 and < 750 => "Standard Loan",
    >= 650 and < 700 => "Basic Loan",
    >= 300 and < 650 => "High Risk Loan",
    _ => "Invalid Credit Score"
};
decimal interestRate = creditScore switch
{
    >= 750 and <= 850 => 8.5m,
    >= 700 and < 750 => 10.0m,
    >= 650 and < 700 => 12.0m,
    >= 300 and < 650 => 15.0m,
    _ => 0m
};
Console.WriteLine("Credit Score: " + creditScore);
Console.WriteLine("Loan Product: " + loanProduct);
Console.WriteLine($"Interest Rate: {interestRate}%");

//qn 4

// Applicant Details

int[] ages = { 25, 19, 35, 28, 30, 40, 45, 32, 55, 26 };

decimal[] incomes = { 50000, 40000, 30000, 0, 60000,
                      80000, 70000, 90000, 40000, 55000 };

int[] creditScores = { 780, 750, 650, 800, 720,
                       900, 800, 820, 680, 760 };

int approvedCount = 0;
for (int i = 0; i < 10; i++)
{
    Console.WriteLine($"\nApplicant {i + 1}");
    if (ages[i] < 0 || incomes[i] <= 0 ||
        creditScores[i] < 300 || creditScores[i] > 850)
    {
        Console.WriteLine("Invalid Record");
        continue;
    }
    if (ages[i] >= 21 && ages[i] <= 60 &&
        creditScores[i] >= 700 &&
        incomes[i] >= 30000)
    {
        Console.WriteLine("Loan Approved");
        approvedCount++;
    }
    else
    {
        Console.WriteLine("Loan Rejected");
    }
    if (approvedCount == 3)
    {
        Console.WriteLine("Daily Approval Limit Reached");
        break;
    }
}
Console.WriteLine("\nTotal Applicants: 10");
Console.WriteLine($"Total Approved: {approvedCount}");

//qn 5


// Applicant Details

string[] names = { "Arun", "Bala", "Charan", "Divya", "Ezhil" };

int[] ages = { 25, -5, 35, 28, 40 };

decimal[] incomes = { 50000, 40000, 0, 60000, 45000 };

int[] creditScores = { 780, 750, 900, 720, 650 };

string?[] decisions = new string?[5];
for (int i = 0; i < 5; i++)
{
    if (ages[i] < 0)
    {
        decisions[i] = "Invalid Age";
    }
    else if (incomes[i] <= 0)
    {
        decisions[i] = "Invalid Income";
    }
    else if (creditScores[i] < 300 || creditScores[i] > 850)
    {
        decisions[i] = "Invalid Score";
    }
    else if (ages[i] >= 21 && ages[i] <= 60 &&
             creditScores[i] >= 700)
    {
        decisions[i] = "Approved";
    }
    else
    {
        decisions[i] = "Rejected";
    }
}
Console.WriteLine("\n----- LOAN DECISION TABLE -----");

Console.WriteLine(
    $"{"Name",-10} {"Age",-8} {"Income",-12} {"Score",-8} {"Decision"}");

for (int i = 0; i < 5; i++)
{
    Console.WriteLine(
        $"{names[i],-10} {ages[i],-8} {incomes[i],-12} " +
        $"{creditScores[i],-8} {decisions[i] ?? "Not Processed"}");
}
