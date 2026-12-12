using System;
namespace SmartDeliverySystem;
public class Shipment
{
    // Private fields (start with valid default values)
    private string _trackingCode = "UNKNOWN";
    private string _description = "Unknown";
    private decimal _weight = 1;
    private decimal _deliveryFee = 50;

    // TrackingCode: read-only from outside the class
    public string TrackingCode
    {
        get { return _trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _trackingCode = value;
        }
    }

    // Description: read/write with validation
    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    // Weight: read/write with validation (must be > 0)
    public decimal Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    // DeliveryFee: public getter, private setter (must be > 0)
    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    // Destination: public read/write
    public DeliveryAddress Destination { get; set; }

    // EstimatedCost: calculated when requested (virtual so child classes can override it)
    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    // Used by PrintShipment() as the title of each shipment type
    public virtual string ShipmentType
    {
        get { return "Shipment"; }
    }

    // ---------------- Constructor overloading ----------------

    // First constructor: only trackingCode (constructor chaining to the second one)
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    // Second constructor: all values
    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    // ---------------- Methods ----------------

    // Updates the fee only when newFee > 0
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    // Prints all shipment information (child classes add their own details
    // by overriding ShipmentType and PrintExtraDetails)
    public void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
        PrintExtraDetails();
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }

    // Child classes override this to print their extra properties
    protected virtual void PrintExtraDetails()
    {
    }
}
