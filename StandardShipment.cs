
namespace SmartDeliverySystem;
public class StandardShipment : Shipment
{
    public override string ShipmentType
    {
        get { return "Standard Shipment"; }
    }

    // Constructor chaining to the first base constructor
    public StandardShipment(string trackingCode)
        : base(trackingCode)
    {
    }

    // Constructor chaining to the second base constructor (all inherited members)
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}
