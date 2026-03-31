using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop4
{
    internal class StandardTicket : Ticket
    {
        public int SeatNumber { get; set; }
        public override void PrintTicket()
        {
            base.PrintTicket(); 
            Console.WriteLine($"Seat: {SeatNumber}");
        }
    }

    public class VIPTicket : Ticket
    {
        public string LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; }
        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Lounge: {LoungeAccess}, Service Fee: {ServiceFee:C}");
        }
    }

    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }
        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"Format: {(Is3D ? "3D" : "2D")}");
        }
    }
}

