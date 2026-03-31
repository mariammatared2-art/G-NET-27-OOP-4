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


        }
    }
}
