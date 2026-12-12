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

        a) Class vs Struct:
            - class  = REFERENCE type(stored on the heap, the variable holds a reference).
              struct = VALUE type(the variable holds the data itself).
            - Copying a class copies the reference(both variables share the same object);
                copying a struct copies the data(independent copies).
            - A class supports inheritance(base/derived classes, virtual/override);
              a struct cannot inherit from another struct/class (it can only implement interfaces).
            - A class can be null; a struct can't (unless Nullable<T>) and always has a default value.
            - A class is garbage collected; structs are best for small, short-lived values.

         b) Classes are more suitable for large applications because:
            1- They support inheritance and polymorphism, so code can be reused and extended
               (e.g.Shipment -> StandardShipment / ExpressShipment / InternationalShipment).
            2- Big objects are passed by reference, so they are not copied again and again(better performance).
            3- Objects keep their identity and shared state(e.g.one DeliveryCenter used everywhere).
            4- They are easier to maintain and model real-world entities with complex behavior.
            5- Structs should stay small and immutable; large structs are expensive to copy.
        #endregion

    }
}
