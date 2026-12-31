
using CustomerDeduplication.Models;
using CustomerDeduplication.Extensions;
using CustomerDeduplication.Exceptions;

// CUSTOMER RECORDS
var customers = new List<Customer>
{
    new(101, "Arun", " ARUN@gmail.com ",
        "9876543210", 25, new[] { "Music", "Sports" }),

    new(102, "Priya", "priya@yahoo.com",
        "9876543211", 23, new[] { "Reading" }),

    new(101, "Arun", " ARUN@gmail.com ",
        "9876543210", 25, new[] { "Music", "Sports" }),

    new(103, "Kumar", "kumar@gmail.com",
        "9876543212", 65, new[] { "Travel" }),

    new(104, "Ravi", "ravi@gmail.com",
        "9876543213", 17, new[] { "Music" })
};

// 1. RECORDS AND DUPLICATE REMOVAL
Console.WriteLine("===== CUSTOMER DE-DUPLICATION =====");

Console.WriteLine("Original Customers: " + customers.Count);

var uniqueCustomers = customers
    .DistinctBy(c => c.CustomerId)
    .ToHashSet();

Console.WriteLine("Unique Customers: " + uniqueCustomers.Count);

foreach (var customer in uniqueCustomers)
{
    Console.WriteLine(
        $"{customer.CustomerId} - {customer.Name}");
}

// WITH EXPRESSION
Console.WriteLine("\n===== WITH EXPRESSION =====");

var original = customers[0];

var updated = original with { Age = 26 };

Console.WriteLine("Original Age: " + original.Age);
Console.WriteLine("Updated Age: " + updated.Age);

// 2. PATTERN MATCHING
Console.WriteLine("\n===== CUSTOMER CLASSIFICATION =====");

foreach (var customer in uniqueCustomers)
{
    Console.WriteLine(
        customer.Name + " -> " + ClassifyCustomer(customer));
}

// 3. EXTENSION METHODS
Console.WriteLine("\n===== EXTENSION METHODS =====");

string email = " ARUN@GMAIL.COM ";
string phone = "9876543210";

Console.WriteLine("Normalized Email: " +
                  email.NormalizeEmail());

Console.WriteLine("Masked Phone: " +
                  phone.MaskPhone());

// C# 14 EXTENSION MEMBERS
Console.WriteLine("\n===== C# 14 EXTENSION MEMBERS =====");

var firstCustomer = customers[0];

Console.WriteLine(
    "Normalized Email: " + firstCustomer.NormalizedEmail);

Console.WriteLine(
    "Masked Phone: " + firstCustomer.MaskedPhone);

// 4. CUSTOM EXCEPTIONS AND GUARD CLAUSES
Console.WriteLine("\n===== EXCEPTION HANDLING =====");

try
{
    ValidateCustomer(null!);
}
catch (ArgumentNullException ex)
{
    Console.WriteLine("Null Error: " + ex.Message);
}

var invalidCustomer = new Customer(
    105,
    "",
    "test@gmail.com",
    "9876543210",
    15,
    new[] { "Music" }
);

ProcessCustomer(invalidCustomer);

// DUPLICATE CUSTOMER EXCEPTION
Console.WriteLine("\n===== DUPLICATE VALIDATION =====");

try
{
    CheckDuplicate(customers, 101);
}
catch (DuplicateCustomerException ex)
{
    Console.WriteLine("Duplicate Error: " + ex.Message);
}

// 5. THROW VS THROW EX
Console.WriteLine("\n===== STACK TRACE DEMONSTRATION =====");

try
{
    ThrowDemo();
}
catch (Exception ex)
{
    Console.WriteLine("Exception caught successfully.");
    Console.WriteLine(ex.StackTrace);
}

Console.WriteLine("\n===== PROGRAM COMPLETED =====");


// METHODS

static string ClassifyCustomer(object customer)
{
    return customer switch
    {
        Customer { Age: < 18 } =>
            "Minor Queue",

        Customer { Age: >= 60 } =>
            "Senior Customer Queue",

        Customer { Email: var email }
            when email.EndsWith(
                "@gmail.com",
                StringComparison.OrdinalIgnoreCase) =>
            "Gmail Customer Queue",

        Customer { Interests: ["Music", ..] } =>
            "Music Customer Queue",

        Customer =>
            "General Customer Queue",

        _ => "Invalid Customer Queue"
    };
}


static void ValidateCustomer(Customer customer)
{
    ArgumentNullException.ThrowIfNull(customer);

    if (string.IsNullOrWhiteSpace(customer.Name))
    {
        throw new InvalidCustomerException(
            "Customer name cannot be empty.");
    }

    if (customer.Age < 18)
    {
        throw new InvalidCustomerException(
            "Customer must be at least 18 years old.");
    }
}


static void ProcessCustomer(Customer customer)
{
    try
    {
        ValidateCustomer(customer);

        Console.WriteLine("Customer validated successfully.");
    }
    catch (InvalidCustomerException ex)
        when (ex.Message.Contains("18 years"))
    {
        Console.WriteLine("Age Error: " + ex.Message);
    }
    catch (CrmException ex)
    {
        Console.WriteLine("CRM Error: " + ex.Message);
    }
}


static void CheckDuplicate(
    List<Customer> customers,
    int customerId)
{
    if (customers.Count(c => c.CustomerId == customerId) > 1)
    {
        throw new DuplicateCustomerException(
            "Customer ID " + customerId + " already exists.");
    }
}


static void ThrowDemo()
{
    try
    {
        int number = 10;
        int result = number / 0;
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error caught: " + ex.Message);

        // Correct rethrow: preserves original stack trace
        throw;
    }
}
