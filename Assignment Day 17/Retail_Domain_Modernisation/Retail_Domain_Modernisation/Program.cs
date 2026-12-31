
using Retail_Domain_Modernisation.Models;
using RetailModernisation.Models;
using RetailModernisation.Services;

var service = new OrderService();

// Display existing orders
Console.WriteLine("RETAIL ORDER PROCESSING SYSTEM");
Console.WriteLine("==============================");

service.DisplayOrders();

// Add a new order
var newOrder = new Order
{
    OrderId = 103,
    ProductName = "Keyboard",
    Quantity = 2,
    UnitPrice = 1200
};

service.AddOrder(newOrder);

Console.WriteLine("\nAfter Adding New Order:");
service.DisplayOrders();

// Update customer address
var customer = new Customer
{
    Name = "Ganga",
    Email = "GANGA@GMAIL.COM"
};

var address = new Address
{
    City = "Coimbatore",
    State = "Tamil Nadu",
    Pincode = "641001"
};

service.UpdateCustomerAddress(customer, address);

Console.WriteLine("\nCustomer Details:");
Console.WriteLine($"Name: {customer.Name}");
Console.WriteLine($"Email: {customer.Email}");
Console.WriteLine($"City: {customer.Address?.City}");

// Lambda parameter modifier
QuantityUpdater updater =
    (ref int quantity) => quantity += 2;

int quantity = 5;
updater(ref quantity);

Console.WriteLine($"\nUpdated Quantity: {quantity}");

Console.WriteLine("\nProgram completed successfully.");

delegate void QuantityUpdater(ref int quantity);
