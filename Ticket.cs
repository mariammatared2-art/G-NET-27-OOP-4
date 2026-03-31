using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop4
{
       public class Ticket
    {
            public int TicketId { get; set; }
            public string MovieName { get; set; }
            public decimal Price { get; set; }
            public const decimal TaxRate = 0.14m; 

            public decimal PriceAfterTax => Price + (Price * TaxRate);
            public virtual void PrintTicket()
            {
                Console.WriteLine($"ID: {TicketId}, Movie: {MovieName}, Price: {Price:C}, Total: {PriceAfterTax:C}");
            }
            public void SetPrice(decimal directPrice)
            {
                this.Price = directPrice;
            }
            public void SetPrice(decimal basePrice, decimal multiplier)
            {
                this.Price = basePrice * multiplier;
            }
        

    }
}
