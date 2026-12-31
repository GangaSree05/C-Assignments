using Order_Validation_and_Notification.Models;

namespace Order_Validation_and_Notification
{
    internal class Program
    {
    // TASK 1: VALIDATION RULES

    static Predicate<Order> AmountValid =
        o => o.Amount > 0;

    static Predicate<Order> PincodeValid =
        o => o.Pincode.Length == 6 &&
             o.Pincode.All(char.IsDigit);

    static Predicate<Order> StockValid =
        o => o.StockAvailable;

    static Predicate<Order> CouponValid =
        o => o.CouponExpiry >= DateTime.Today;

    static Predicate<Order> PaymentValid =
        o => o.PaymentMode == "UPI" ||
             o.PaymentMode == "Card" ||
             o.PaymentMode == "Cash";

    // Helper method to combine two predicates
    static Predicate<Order> And(
        Predicate<Order> first,
        Predicate<Order> second)
    {
        return o => first(o) && second(o);
    }

    static Predicate<Order> CombineRules()
    {
        return And(
            And(And(And(
                AmountValid,
                PincodeValid),
                StockValid),
                CouponValid),
                PaymentValid);
    }

    // TASK 2: MULTICAST DELEGATE

    delegate void OrderNotification(Order order);

    static void LogOrder(Order order)
    {
        Console.WriteLine(
            $"Logging: Order {order.OrderId} confirmed.");
    }

    static void SendEmail(Order order)
    {
        Console.WriteLine(
            $"Email sent for Order {order.OrderId}.");
    }

    static void SendSMS(Order order)
    {
        Console.WriteLine(
            $"SMS sent for Order {order.OrderId}.");
    }

    // TASK 3: EVENT SUBSCRIBERS

    static void EmailSubscriber(
        object sender, OrderEventArgs e)
    {
        Console.WriteLine(
            $"Event Subscriber 1: Email for Order {e.OrderId}");
    }

    static void SMSSubscriber(
        object sender, OrderEventArgs e)
    {
        Console.WriteLine(
            $"Event Subscriber 2: SMS for Order {e.OrderId}");
    }

    // TASK 5: DISCOUNT PIPELINE

    static decimal ApplyDiscount(
        decimal amount,
        Func<decimal, decimal> discount)
    {
        return discount(amount);
    }

    static void DisplayDiscount(decimal amount)
    {
        Console.WriteLine(
            $"Final amount after discount: ₹{amount}");
    }

        static void Main(string[] args)
        {

            // Create an order
            Order order = new Order(
                101,
                2000,
                "641001",
                true,
                DateTime.Today.AddDays(5),
                "UPI"
            );

            // TASK 1: VALIDATE ORDER

            Console.WriteLine("TASK 1: ORDER VALIDATION");

            Predicate<Order> validate = CombineRules();

            if (validate(order))
                Console.WriteLine("All validation rules passed.");
            else
                Console.WriteLine("Order validation failed.");

            // TASK 2: MULTICAST DELEGATE

            Console.WriteLine("\nTASK 2: MULTICAST DELEGATE");

            OrderNotification notify = LogOrder;
            notify += SendEmail;
            notify += SendSMS;

            notify(order);

            // TASK 3: EVENTS

            Console.WriteLine("\nTASK 3: ORDER CONFIRMED EVENT");

            OrderService service = new OrderService();

            // Subscribe
            service.OrderConfirmed += EmailSubscriber;
            service.OrderConfirmed += SMSSubscriber;

            service.ConfirmOrder(order);

            // Unsubscribe
            service.OrderConfirmed -= EmailSubscriber;
            service.OrderConfirmed -= SMSSubscriber;

            // TASK 4: CLOSURE CAPTURE PROBLEM

            Console.WriteLine("\nTASK 4: CLOSURES");

            List<Action> actions = new List<Action>();

            // Incorrect closure capture
            for (int i = 0; i < 3; i++)
            {
                actions.Add(() =>
                    Console.WriteLine($"Wrong: {i}"));
            }

            foreach (var action in actions)
                action();

            // Correct closure capture
            List<Action> correctActions = new List<Action>();

            for (int i = 0; i < 3; i++)
            {
                int copy = i;

                correctActions.Add(() =>
                    Console.WriteLine($"Correct: {copy}"));
            }

            foreach (var action in correctActions)
                action();

            // TASK 5: FUNC AND ACTION DISCOUNT PIPELINE

            Console.WriteLine("\nTASK 5: DISCOUNT PIPELINE");

            decimal originalAmount = order.Amount;

            // 10% discount
            Func<decimal, decimal> tenPercent =
                amount => amount * 0.90m;

            // Additional ₹100 discount
            Func<decimal, decimal> flatDiscount =
                amount => amount - 100;

            decimal result = ApplyDiscount(
                originalAmount,
                tenPercent);

            result = ApplyDiscount(
                result,
                flatDiscount);

            Action<decimal> display = DisplayDiscount;

            display(result);

            // Additional LINQ demonstration
            Console.WriteLine("\nLINQ DEMONSTRATION");

            List<Order> orders = new List<Order>
        {
            order,
            new Order(102, 3000, "641002", true,
                DateTime.Today.AddDays(2), "Card"),
            new Order(103, 1500, "641003", false,
                DateTime.Today.AddDays(3), "UPI")
        };

            var validOrders = orders
                .Where(o => CombineRules()(o))
                .ToList();

            Console.WriteLine(
                $"Number of valid orders: {validOrders.Count}");

            var groupedOrders = orders
                .GroupBy(o => o.PaymentMode);

            foreach (var group in groupedOrders)
            {
                Console.WriteLine(
                    $"{group.Key}: {group.Count()} orders, " +
                    $"Total = ₹{group.Sum(o => o.Amount)}");
            }
        }
    }
}
