using System;
using System.Collections.Generic;
using System.Text;

namespace Support_Ticket_Export_and_Queue.Models
{
    internal class TicketComparer : IComparer<Ticket>
    {
        public int Compare(Ticket x, Ticket y)
        {
            int result = y.Priority.CompareTo(x.Priority);

            if (result == 0)
                result = x.CreatedAt.CompareTo(y.CreatedAt);

            if (result == 0)
                result = x.TicketNumber.CompareTo(y.TicketNumber);

            return result;
        }
    

    }
}
