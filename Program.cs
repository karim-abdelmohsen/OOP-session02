namespace SmartDeliverySystem;

internal class Program
{
    static void Main(string[] args)
    {

        #region Question(1)
        /* Part 01 - Question 1
           Answer the following questions:
           a) What is the difference between a class and a struct?
           b) Why are classes more suitable than structs for large applications?
        */

        //a) Class vs Struct:
        //    - class  = REFERENCE type(stored on the heap, the variable holds a reference).
        //      struct = VALUE type(the variable holds the data itself).
        //    - Copying a class copies the reference(both variables share the same object);
        //        copying a struct copies the data(independent copies).
        //    - A class supports inheritance(base/derived classes, virtual/override);
        //      a struct cannot inherit from another struct/class (it can only implement interfaces).
        //    - A class can be null; a struct can't (unless Nullable<T>) and always has a default value.
        //    - A class is garbage collected; structs are best for small, short-lived values.

        // b) Classes are more suitable for large applications because:
        //    1- They support inheritance and polymorphism, so code can be reused and extended
        //       (e.g.Shipment -> StandardShipment / ExpressShipment / InternationalShipment).
        //    2- Big objects are passed by reference, so they are not copied again and again(better performance).
        //    3- Objects keep their identity and shared state(e.g.one DeliveryCenter used everywhere).
        //    4- They are easier to maintain and model real-world entities with complex behavior.
        //    5- Structs should stay small and immutable; large structs are expensive to copy.
        #endregion
        #region Question(2)
        /* Part 02 - Question 2
           Consider the following code:
           public class Shipment { public string TrackingCode { get; set; } }
           public class ExpressShipment : Shipment { public decimal ExtraFee { get; set; } }

           a) Which class is the parent class?
           b) Which class is the child class?
           c) What members are inherited by ExpressShipment?
           d) Why is inheritance better than duplicating the same code in multiple classes?
        */

        //a) Shipment is the parent class (base class).

        // b) ExpressShipment is the child class (derived class).

        // c) ExpressShipment inherits the accessible members of Shipment, which here is the
        //    TrackingCode property(public). So an ExpressShipment object has both
        //    TrackingCode(inherited) and ExtraFee(its own). Constructors are NOT inherited,
        //    and private members are not accessible in the child class.

        // d) Because inheritance:
        //    1- Avoids duplicating code(write the common members once in the parent).
        //    2- Makes maintenance easier(a fix/change in the parent applies to all children).
        //    3- Keeps the classes consistent and reduces bugs.
        //    4- Enables polymorphism(treat any child as its parent: Shipment s = new ExpressShipment(...)).
        //    5- Makes the code easier to extend(add a new type without rewriting the old ones).
        #endregion
        DeliveryAddress sampleAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
        #region Question(3)
        /* Part 02 - Practical - 1. Shipment Class
           Reuse your Shipment class from Assignment 01 (as a class) with the properties
           TrackingCode, Description, Weight (decimal), DeliveryFee (decimal), Destination.
           Keep all validation rules, constructor overloading, the EstimatedCost property,
           UpdateDeliveryFee() and PrintShipment().
        */
        //Console.WriteLine("--- Question 3: Shipment Class ---");
        //Shipment q3Default = new Shipment("SH-100");                                   // default values
        //Shipment q3Full = new Shipment("SH-101", "Laptop", 3, 100, sampleAddress);     // all values

        //q3Full.Weight = -5;               // invalid -> ignored
        //q3Full.Description = "   ";       // invalid -> ignored
        //q3Full.UpdateDeliveryFee(-10);    // invalid -> ignored
        //q3Full.UpdateDeliveryFee(120);    // valid

        //q3Default.PrintShipment();
        //Console.WriteLine();
        //q3Full.PrintShipment();
        #endregion
        #region Question(4)
        /* Part 02 - Practical - 2. StandardShipment
           Create a class named StandardShipment that inherits from Shipment.
           It does not contain any additional properties.
           Create a constructor that initializes all inherited members using constructor chaining.
        */
        //Console.WriteLine("\n--- Question 4: StandardShipment ---");
        //StandardShipment q4Standard = new StandardShipment("STD-1", "Book", 1, 30, sampleAddress);
        //q4Standard.PrintShipment();
        #endregion
        #region Question(5)
        ///* Part 02 - Practical - 2. ExpressShipment
        //   Create a class named ExpressShipment that inherits from Shipment.
        //   Add the property ExtraFee (decimal): must be greater than or equal to 0.
        //   Override the EstimatedCost property to include the extra fee.
        //   Formula: DeliveryFee + (Weight x 5) + ExtraFee
        //   Create a constructor that initializes all inherited members and ExtraFee.
        //*/
        //Console.WriteLine("\n--- Question 5: ExpressShipment ---");
        //ExpressShipment q5Express = new ExpressShipment("EXP-1", "Mobile Phone", 2, 60, sampleAddress, 30);
        //q5Express.ExtraFee = -5;          // invalid -> ignored (stays 30)
        //q5Express.PrintShipment();        // 60 + (2 x 5) + 30 = 100
        #endregion
        #region Question(6)
        ///* Part 02 - Practical - 2. InternationalShipment
        //   Create a class named InternationalShipment that inherits from Shipment.
        //   Add the properties DestinationCountry (string) and CustomsFee (decimal):
        //     - DestinationCountry cannot be null, empty, or whitespace.
        //     - CustomsFee must be greater than or equal to 0.
        //   Override the EstimatedCost property to include the customs fee.
        //   Formula: DeliveryFee + (Weight x 5) + CustomsFee
        //   Create a constructor that initializes all inherited members and the new properties
        //   using constructor chaining.
        //*/
        //Console.WriteLine("\n--- Question 6: InternationalShipment ---");
        //InternationalShipment q6Intl = new InternationalShipment("INT-1", "Television", 8, 120, sampleAddress, "Germany", 100);
        //q6Intl.DestinationCountry = "   ";   // invalid -> ignored (stays Germany)
        //q6Intl.CustomsFee = -1;             // invalid -> ignored (stays 100)
        //q6Intl.PrintShipment();             // 120 + (8 x 5) + 100 = 260
        #endregion
        StandardShipment q4Standard = new StandardShipment("STD-1", "Book", 1, 30, sampleAddress);
        ExpressShipment q5Express = new ExpressShipment("EXP-1", "Mobile Phone", 2, 60, sampleAddress, 30);
        InternationalShipment q6Intl = new InternationalShipment("INT-1", "Television", 8, 120, sampleAddress, "Germany", 100);
        #region Question(7)
        ///* Part 02 - Practical - 3. DeliveryCenter Class
        //   Extend your DeliveryCenter class with CenterName (string) and a private Shipment[]
        //   (up to 20 shipments). Keep the indexers and AddShipment() from Assignment 01.
        //   Add: RemoveShipment (search by tracking code, remove it and return true,
        //   otherwise return false) and void PrintAllShipments() (prints all stored shipments).
        //*/
        //Console.WriteLine("\n--- Question 7: DeliveryCenter ---");
        //DeliveryCenter q7Center = new DeliveryCenter("Demo Center");
        //Console.WriteLine("Add STD-1: " + q7Center.AddShipment(q4Standard));
        //Console.WriteLine("Add EXP-1: " + q7Center.AddShipment(q5Express));
        //Console.WriteLine("Add INT-1: " + q7Center.AddShipment(q6Intl));
        //Console.WriteLine("Index 0 => " + q7Center[0]?.TrackingCode);
        //Console.WriteLine("Index 99 (invalid) => " + (q7Center[99]?.TrackingCode ?? "null"));
        //Console.WriteLine("Search 'EXP-1' => " + q7Center["EXP-1"]?.Description);
        //Console.WriteLine("Remove 'EXP-1': " + q7Center.RemoveShipment("EXP-1"));
        //Console.WriteLine("Remove 'XXX': " + q7Center.RemoveShipment("XXX"));
        //Console.WriteLine();
        //q7Center.PrintAllShipments();
        #endregion
        #region Question(8)
        ///* Part 02 - Practical - 4. Demonstrate Class Relationships
        //   Your project must demonstrate the following relationship (Inheritance):
        //   Shipment
        //   |-- StandardShipment
        //   |-- ExpressShipment
        //   |-- InternationalShipment
        //*/
        //Console.WriteLine("\n--- Question 8: Inheritance ---");
        //// A Shipment variable can hold any of its child types (polymorphism)
        //Shipment[] allTypes = { q4Standard, q5Express, q6Intl };
        //foreach (Shipment item in allTypes)
        //{
        //    Console.WriteLine($"{item.GetType().Name} is a Shipment: {item is Shipment} | Estimated Cost: {item.EstimatedCost} EGP");
        //}
        #endregion
        #region Question(9)
        /* Part 02 - Practical - 5. In Main
           Build a Console Application that performs the following:
           1. Create a DeliveryCenter.
           2. Read the center name from the user.
           3. Create one StandardShipment.
           4. Create one ExpressShipment.
           5. Create one InternationalShipment.
           6. Read all shipment data from the user.
           7. Add the shipments to the delivery center.
           8. Print all shipments.
           9. Search for a shipment using the existing tracking code indexer.
           10. Remove one shipment using its tracking code.
           11. Print the remaining shipments.
        */
        Console.WriteLine("\n================ Smart Delivery Management System ================");

        // 1 + 2) Create the center and read its name
        DeliveryCenter center = new DeliveryCenter();
        center.CenterName = ReadText("Enter Delivery Center Name: ");

        // 3 + 6) StandardShipment
        Console.WriteLine("\n--- Standard Shipment Data ---");
        string stdCode = ReadText("Tracking Code: ");
        string stdDesc = ReadText("Description: ");
        decimal stdWeight = ReadDecimal("Weight: ");
        decimal stdFee = ReadDecimal("Delivery Fee: ");
        DeliveryAddress stdAddress = ReadAddress();
        StandardShipment standard = new StandardShipment(stdCode, stdDesc, stdWeight, stdFee, stdAddress);

        // 4 + 6) ExpressShipment
        Console.WriteLine("\n--- Express Shipment Data ---");
        string expCode = ReadText("Tracking Code: ");
        string expDesc = ReadText("Description: ");
        decimal expWeight = ReadDecimal("Weight: ");
        decimal expFee = ReadDecimal("Delivery Fee: ");
        decimal expExtra = ReadDecimal("Extra Fee: ");
        DeliveryAddress expAddress = ReadAddress();
        ExpressShipment express = new ExpressShipment(expCode, expDesc, expWeight, expFee, expAddress, expExtra);

        // 5 + 6) InternationalShipment
        Console.WriteLine("\n--- International Shipment Data ---");
        string intCode = ReadText("Tracking Code: ");
        string intDesc = ReadText("Description: ");
        decimal intWeight = ReadDecimal("Weight: ");
        decimal intFee = ReadDecimal("Delivery Fee: ");
        string intCountry = ReadText("Destination Country: ");
        decimal intCustoms = ReadDecimal("Customs Fee: ");
        DeliveryAddress intAddress = ReadAddress();
        InternationalShipment international = new InternationalShipment(intCode, intDesc, intWeight, intFee, intAddress, intCountry, intCustoms);

        // 7) Add the shipments to the center
        Console.WriteLine();
        Shipment[] toAdd = { standard, express, international };
        foreach (Shipment shipment in toAdd)
        {
            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery center is full.");
        }

        // 8) Print all shipments
        Console.WriteLine();
        Console.WriteLine(new string('=', 40));
        Console.WriteLine("Delivery Center : " + center.CenterName);
        Console.WriteLine(new string('=', 40));
        center.PrintAllShipments();

        // 9) Search using the tracking code indexer
        string searchCode = ReadText("Enter Tracking Code to Search: ");
        Shipment? found = center[searchCode];
        if (found != null)
            Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
        else
            Console.WriteLine("Shipment not found.");

        // 10) Remove one shipment
        Console.WriteLine();
        string removeCode = ReadText("Enter Tracking Code to Remove: ");
        if (center.RemoveShipment(removeCode))
            Console.WriteLine("\nShipment Removed Successfully.");
        else
            Console.WriteLine("\nShipment not found.");

        // 11) Print the remaining shipments
        Console.WriteLine();
        Console.WriteLine(new string('=', 40));
        Console.WriteLine("Remaining Shipments");
        Console.WriteLine(new string('=', 40));
        center.PrintAllShipments();
        #endregion


    }

    #region Question(9) - Helper methods for reading input
    static string ReadText(string label)
    {
        Console.Write(label);
        return Console.ReadLine() ?? "";
    }

    static decimal ReadDecimal(string label)
    {
        Console.Write(label);
        decimal.TryParse(Console.ReadLine(), out decimal value);
        return value;  
    }

    static DeliveryAddress ReadAddress()
    {
        string city = ReadText("City: ");
        string street = ReadText("Street: ");
        Console.Write("Building Number: ");
        int.TryParse(Console.ReadLine(), out int building);
        return new DeliveryAddress(city, street, building);
    }
        #endregion
}     
        