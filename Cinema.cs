using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop4
{
    internal class Cinema
    {
            private List<Ticket> tickets = new List<Ticket>();

            public void AddTicket(Ticket t) => tickets.Add(t);

            public void PrintAllTickets()
            {
                Console.WriteLine("\n--- All Cinema Tickets ---");
                foreach (var ticket in tickets)
                {
                    ticket.PrintTicket();
                }
            }
            public static void ProcessTicket(Ticket t)
            {
                Console.WriteLine("\n--- Processing Single Ticket ---");
                t.PrintTicket();
            }
        

    }
}
