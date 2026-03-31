using System;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1

            //Q1: 
            //    Static Binding(Early Binding): This occurs when the compiler can resolve which method to 
            //         call at compile - time.It happens with methods that cannot be overridden, such as static, private, or final methods.
            //    Dynamic Binding(Late Binding): This occurs when the method to be called is determined at runtime based on 
            //          the actual object type.This is the mechanism behind Polymorphism and method overriding.
            //Q2:
            //    Method Overloading: Happens within the same class. You define multiple methods with the same name 
            //                       but different parameters(different type, number, or order). It is a compile-time concept.
            //    Method Overriding: Happens between a Parent (Base) class and a Child(Derived) class. 
            //                      The child class provides a specific implementation for a method that is already defined in the parent class using the same name and same parameters.It is a runtime concept.
            //Q3:
            // virtual: Used in the parent class to declare that a method is allowed to be overridden in child classes.
            // override : Used in the child class to explicitly state that the method is replacing the parent's version.

            #endregion

            #region Part 2

            //Cinema myCinema = new Cinema();
            //Console.WriteLine("Cinema Opened.");
            //var t1 = new StandardTicket { TicketId = 1, MovieName = "Inception", SeatNumber = 42 };
            //t1.SetPrice(100);

            //var t2 = new VIPTicket { TicketId = 2, MovieName = "Avatar", LoungeAccess = "Gold Lounge", ServiceFee = 50 };
            //t2.SetPrice(100, 2.5m);

            //var t3 = new IMAXTicket { TicketId = 3, MovieName = "Interstellar", Is3D = true };
            //t3.SetPrice(150);

            //myCinema.AddTicket(t1);
            //myCinema.AddTicket(t2);
            //myCinema.AddTicket(t3);

            //myCinema.PrintAllTickets();

            //Cinema.ProcessTicket(t2);

            //Console.WriteLine("\nCinema Closed.");

            #endregion

        }
    }
}
