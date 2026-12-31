using NUnit.Framework;
using LoanEligibilityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Loan_Rules_Test_Suite.Tests;

[TestFixture]
public class Loan_Rules_Test_Suite.Tests
{
    private LoanEligibilityService _service = null!;

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        TestContext.WriteLine(
            "Starting Loan Eligibility Test Suite");
    }

    [SetUp]
    public void Setup()
    {
        _service = new LoanEligibilityService();
    }

    [TearDown]
    public void TearDown()
    {
        TestContext.WriteLine("Test completed.");
    }

    // 1. AGE TESTS

    [Test]
    [Category("Smoke")]
    public void CheckAge_ValidAge_ReturnsTrue()
    {
        Assert.That(_service.CheckAge(30), Is.True);
    }

    [TestCase(20, false)]
    [TestCase(21, true)]
    [TestCase(60, true)]
    [TestCase(61, false)]
    [Category("Regression")]
    public void CheckAge_BoundaryValues(
        int age, bool expected)
    {
        Assert.That(
            _service.CheckAge(age),
            Is.EqualTo(expected));
    }

    // 2. INCOME TESTS

    [TestCase(50000, true)]
    [TestCase(1, true)]
    [TestCase(0, false)]
    [TestCase(-1000, false)]
    [Category("Regression")]
    public void CheckIncome_ValidatesIncome(
        decimal income, bool expected)
    {
        Assert.That(
            _service.CheckIncome(income),
            Is.EqualTo(expected));
    }

    // 3. EMI TESTS

    [TestCase(50000, 20000, true)]
    [TestCase(50000, 15000, true)]
    [TestCase(50000, 25000, false)]
    [TestCase(50000, -1000, false)]
    [TestCase(0, 1000, false)]
    [Category("Regression")]
    public void CheckEMI_ValidatesEMIRatio(
        decimal income,
        decimal emi,
        bool expected)
    {
        Assert.That(
            _service.CheckEMI(income, emi),
            Is.EqualTo(expected));
    }

    // 4. CREDIT SCORE TESTS

    public static IEnumerable<TestCaseData>
        CreditScoreTestData()
    {
        yield return new TestCaseData(750, "Premium");
        yield return new TestCaseData(850, "Premium");
        yield return new TestCaseData(700, "Standard");
        yield return new TestCaseData(650, "Basic");
        yield return new TestCaseData(300, "High Risk");
        yield return new TestCaseData(649, "High Risk");
        yield return new TestCaseData(299, "Not Eligible");
        yield return new TestCaseData(851, "Not Eligible");
    }

    [TestCaseSource(nameof(CreditScoreTestData))]
    [Category("Regression")]
    public void GetCreditCategory_ReturnsCorrectCategory(
        int score, string expected)
    {
        Assert.That(
            _service.GetCreditCategory(score),
            Is.EqualTo(expected));
    }

    // 5. INTEREST RATE TESTS

    [TestCase(750, 8.5)]
    [TestCase(700, 10)]
    [TestCase(650, 12)]
    [TestCase(300, 15)]
    [TestCase(299, 0)]
    public void GetInterestRate_ReturnsCorrectRate(
        int score, decimal expected)
    {
        Assert.That(
            _service.GetInterestRate(score),
            Is.EqualTo(expected));
    }

    // 6. EMPLOYMENT TESTS

    [TestCase("Salaried", true)]
    [TestCase("Self-Employed", true)]
    [TestCase("Unemployed", false)]
    [TestCase("", false)]
    [Category("Regression")]
    public void CheckEmployment_ValidatesStatus(
        string status, bool expected)
    {
        Assert.That(
            _service.CheckEmployment(status),
            Is.EqualTo(expected));
    }

    // 7. EXISTING LOAN TESTS

    [TestCase(0, true)]
    [TestCase(1, true)]
    [TestCase(2, true)]
    [TestCase(3, false)]
    [TestCase(-1, false)]
    public void CheckExistingLoans_ValidatesLoanCount(
        int count, bool expected)
    {
        Assert.That(
            _service.CheckExistingLoans(count),
            Is.EqualTo(expected));
    }

    // 8. COMPLETE LOAN ELIGIBILITY TEST

    [Test]
    [Category("Smoke")]
    public void IsEligible_AllRulesSatisfied_ReturnsTrue()
    {
        Applicant applicant = new Applicant
        {
            Age = 30,
            MonthlyIncome = 50000,
            MonthlyEMI = 15000,
            CreditScore = 780,
            EmploymentStatus = "Salaried",
            ExistingLoanCount = 1
        };

        Assert.That(
            _service.IsEligible(applicant),
            Is.True);
    }

    [Test]
    [Category("Regression")]
    public void IsEligible_InvalidApplicant_ReturnsFalse()
    {
        Applicant applicant = new Applicant
        {
            Age = 20,
            MonthlyIncome = 50000,
            MonthlyEMI = 10000,
            CreditScore = 780,
            EmploymentStatus = "Salaried",
            ExistingLoanCount = 1
        };

        Assert.That(
            _service.IsEligible(applicant),
            Is.False);
    }

    // 9. MULTIPLE ASSERTIONS

    [Test]
    public void LoanRules_CheckMultipleConditions()
    {
        Assert.Multiple(() =>
        {
            Assert.That(_service.CheckAge(30), Is.True);

            Assert.That(
                _service.CheckIncome(50000), Is.True);

            Assert.That(
                _service.CheckEMI(50000, 20000), Is.True);

            Assert.That(
                _service.GetCreditCategory(780),
                Is.EqualTo("Premium"));

            Assert.That(
                _service.CheckEmployment("Salaried"),
                Is.True);

            Assert.That(
                _service.CheckExistingLoans(2),
                Is.True);
        });
    }

    // 10. ASYNC TEST

    [Test]
    public async Task IsEligible_AsyncTest_ReturnsTrue()
    {
        Applicant applicant = new Applicant
        {
            Age = 25,
            MonthlyIncome = 40000,
            MonthlyEMI = 10000,
            CreditScore = 760,
            EmploymentStatus = "Salaried",
            ExistingLoanCount = 0
        };

        bool result = await Task.Run(
            () => _service.IsEligible(applicant));

        Assert.That(result, Is.True);
    }

    // 11. EDGE TEST

    [Test]
    public void CheckEMI_ZeroEMI_ReturnsTrue()
    {
        Assert.That(
            _service.CheckEMI(50000, 0),
            Is.True);
    }

    // 12. EXPLICIT TEST

    [Test]
    [Explicit("Run manually for an extended invalid-score check.")]
    public void CreditScore_ExtremeInvalidValue_ReturnsNotEligible()
    {
        Assert.That(
            _service.GetCreditCategory(1000),
            Is.EqualTo("Not Eligible"));
    }
}
