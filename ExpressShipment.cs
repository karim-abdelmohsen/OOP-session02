
using System;

namespace SmartDeliverySystem;

public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    // ExtraFee must be >= 0 (invalid value -> keep the previous valid value)
    public decimal ExtraFee
    {
        get { return _extraFee; }
        set
        {
            if (value >= 0)
                _extraFee = value;
        }
    }

    public override string ShipmentType
    {
        get { return "Express Shipment"; }
    }

    // Override EstimatedCost to include the extra fee
    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + ExtraFee; }
    }

    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    protected override void PrintExtraDetails()
    {
        Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
    }
}
