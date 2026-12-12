using System;
namespace SmartDeliverySystem;
public class InternationalShipment : Shipment
{
    private string _destinationCountry = "Unknown";
    private decimal _customsFee;

    // DestinationCountry cannot be null, empty, or whitespace
    public string DestinationCountry
    {
        get { return _destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _destinationCountry = value;
        }
    }

    // CustomsFee must be >= 0
    public decimal CustomsFee
    {
        get { return _customsFee; }
        set
        {
            if (value >= 0)
                _customsFee = value;
        }
    }

    public override string ShipmentType
    {
        get { return "International Shipment"; }
    }

    // Override EstimatedCost to include the customs fee
    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + CustomsFee; }
    }

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    protected override void PrintExtraDetails()
    {
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
    }
}
