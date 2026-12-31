using System;
using System.Collections.Generic;
using System.Text;

namespace Support_Ticket_Export_and_Queue.Models
{
    internal class Ticket
    {
        public int TicketNumber { get; set; }
        public string User { get; set; }
        public string Summary { get; set; }
        public int Priority { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
