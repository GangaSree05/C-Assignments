using Support_Ticket_Export_and_Queue.Models;
using System.Text.Json;

namespace Support_Ticket_Export_and_Queue
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string inputFile = "tickets.csv";

            // 1. Read CSV asynchronously
            List<Ticket> tickets = new List<Ticket>();

            using (StreamReader reader = new StreamReader(inputFile))
            {
                await reader.ReadLineAsync(); // Skip header

                string line;

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    string[] data = line.Split(',');

                    Ticket ticket = new Ticket
                    {
                        TicketNumber = int.Parse(data[0]),
                        User = data[1],
                        Summary = data[2],
                        Priority = int.Parse(data[3]),
                        CreatedAt = DateTime.Parse(data[4])
                    };

                    tickets.Add(ticket);
                }
            }

            // 2. Remove duplicates using HashSet
            HashSet<string> uniqueTickets = new HashSet<string>();

            List<Ticket> filteredTickets = tickets
                .OrderBy(t => t.CreatedAt)
                .Where(t => uniqueTickets.Add(t.User + "|" + t.Summary))
                .ToList();

            Console.WriteLine("Tickets after removing duplicates:");

            foreach (var ticket in filteredTickets)
            {
                Console.WriteLine($"{ticket.TicketNumber} - {ticket.User} - {ticket.Summary}");
            }

            // Sort using custom comparer and ThenBy
            TicketComparer comparer = new TicketComparer();

            var sortedTickets = filteredTickets
                .OrderBy(t => t, comparer)
                .ThenBy(t => t.TicketNumber)
                .ToList();

            Console.WriteLine("\nSorted Tickets:");

            foreach (var ticket in sortedTickets)
            {
                Console.WriteLine($"{ticket.TicketNumber} - Priority: {ticket.Priority} - {ticket.CreatedAt}");
            }

            // 3. Create PriorityQueue
            PriorityQueue<Ticket, (int, DateTime, int)> queue =
                new PriorityQueue<Ticket, (int, DateTime, int)>();

            foreach (var ticket in sortedTickets)
            {
                queue.Enqueue(
                    ticket,
                    (-ticket.Priority, ticket.CreatedAt, ticket.TicketNumber)
                );
            }

            // Extract final queue order
            List<Ticket> finalQueue = new List<Ticket>();

            while (queue.Count > 0)
            {
                finalQueue.Add(queue.Dequeue());
            }

            Console.WriteLine("\nFinal Priority Queue:");

            foreach (var ticket in finalQueue)
            {
                Console.WriteLine($"{ticket.TicketNumber} - {ticket.Summary}");
            }

            // 4. Serialize to JSON
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(finalQueue, options);

            await File.WriteAllTextAsync("tickets.json", json);

            Console.WriteLine("\nJSON file created successfully.");

            // Deserialize JSON
            string jsonData = await File.ReadAllTextAsync("tickets.json");

            List<Ticket> restoredTickets =
                JsonSerializer.Deserialize<List<Ticket>>(jsonData, options);

            Console.WriteLine("\nDeserialized Tickets:");

            foreach (var ticket in restoredTickets)
            {
                Console.WriteLine($"{ticket.TicketNumber} - {ticket.User} - {ticket.Summary}");
            }

            // 5. Export to CSV
            using (StreamWriter writer = new StreamWriter("tickets_output.csv"))
            {
                await writer.WriteLineAsync(
                    "TicketNumber,User,Summary,Priority,CreatedAt"
                );

                foreach (var ticket in finalQueue)
                {
                    string row =
                        $"{ticket.TicketNumber}," +
                        $"{EscapeCsv(ticket.User)}," +
                        $"{EscapeCsv(ticket.Summary)}," +
                        $"{ticket.Priority}," +
                        $"{ticket.CreatedAt:yyyy-MM-dd HH:mm:ss}";

                    await writer.WriteLineAsync(row);
                }
            }

            Console.WriteLine("\nCSV file exported successfully.");
        }

        // Handle commas and quotes in CSV fields
        static string EscapeCsv(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
