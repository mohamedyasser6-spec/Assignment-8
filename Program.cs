using System;

namespace Assignment_OOP_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 Theoretical Questions

            /*
            Q1 Overloading, Overriding, and Binding:

            a) What is the difference between Method Overloading and Method Overriding?
            - Method Overloading: Having multiple methods in the same class with the same name but different parameter lists (number, type, or order of parameters). Return type alone cannot distinguish overloaded methods. It is resolved at compile time (Static Binding).
            - Method Overriding: A derived class provides a new implementation for a method already defined as virtual or abstract in its base class, using the exact same method signature (name, return type, and parameters) and access modifier with the override keyword. It is resolved at run time (Dynamic Binding).

            b) What is the difference between Static Binding and Dynamic Binding?
            - Static Binding (Early Binding):
              1. Resolved at compile time by the compiler.
              2. Decided by the reference (variable) type, not the actual object in memory.
              3. Faster because the target method address is fixed before the program runs.
              4. Occurs with Method Overloading, Method Hiding (new), non-virtual methods, and static methods.
            - Dynamic Binding (Late Binding):
              1. Resolved at run time by the CLR.
              2. Decided by the actual object type in memory.
              3. Slightly slower because a lookup happens at runtime, enabling polymorphism.
              4. Occurs with Method Overriding (virtual + override), abstract methods, and interface methods.


            Q2 Sealed Classes and Methods:

            a) What is the purpose of the sealed keyword when applied to a class?
            - A sealed class cannot be inherited; it stops the inheritance chain completely. It is used to protect class logic from unsafe overrides, clearly state design intent that the class should not be extended, and improve runtime performance by skipping virtual lookups.

            b) What is the difference between a sealed class and a sealed method?
            - Sealed Class: Prevents the entire class from being inherited by any other class.
            - Sealed Method: Used together with override inside a derived class on a virtual/abstract base method. The class itself can still be inherited, and subclasses can still call that method, but no further derived class can override that specific method again.

            c) Can a sealed method be overridden? Why?
            - No, a sealed method cannot be overridden (attempting to override it produces compile-time error CS0239). Because the sealed keyword explicitly locks the method's polymorphic implementation at that level in the inheritance chain so subclasses below cannot replace it with override (though they can still hide it using the new keyword).
            */

            #endregion

            #region Part 02 Practical

            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            center.Driver = driver;

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3, 80, address1);

            DeliveryAddress address2 = new DeliveryAddress("Giza", "Dokki Street", 22);
            ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address2, 30);

            DeliveryAddress address3 = new DeliveryAddress("Alexandria", "Corniche Road", 10);
            InternationalShipment s3 = new InternationalShipment("SH003", "Television", 8, 120, address3, "Germany", 100);

            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);

            center.PrintAllShipments();

            Console.WriteLine("Printing Using DeliveryHelper:");
            DeliveryHelper.PrintShipmentDetails(s1);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(s2);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(s3);
            Console.WriteLine();

            Console.WriteLine("Updating Weight:");
            Console.WriteLine($"Original Weight: {s1.Weight} KG");
            s1.UpdateWeight(5);
            Console.WriteLine($"Updated Weight: {s1.Weight} KG");
            s1.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {s1.Weight} KG");
            Console.WriteLine();

            Console.WriteLine("Printing Using Shipment[]:");
            Shipment[] mixedShipments = new Shipment[] { s1, s2, s3 };
            foreach (Shipment shipment in mixedShipments)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }

            CompletedShipment completed = new CompletedShipment("SH004", "Books", 2, 50, address1);
            completed.PrintShipment();

            Console.WriteLine();
            PriorityInternationalShipment priorityIntl = new PriorityInternationalShipment("SH005", "Medical Equipment", 5, 150, address3, "France", 120);
            priorityIntl.GenerateCustomsReport();

            #endregion
        }
    }
}