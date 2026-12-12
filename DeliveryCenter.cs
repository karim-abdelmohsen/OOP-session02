using System;
namespace SmartDeliverySystem;
public class DeliveryCenter
{
    private const int Capacity = 20;

    // The shipments array must be private (an empty slot = null)
    private Shipment?[] _shipments = new Shipment?[Capacity];
    private string _centerName = "Unnamed Center";

    // CenterName: read/write (empty names are ignored)
    public string CenterName
    {
        get { return _centerName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _centerName = value;
        }
    }

    // Constructor chaining: the parameterless one uses the default name
    public DeliveryCenter() : this("Unnamed Center")
    {
    }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    // Integer indexer: invalid index -> getter returns null (default), setter does nothing
    public Shipment? this[int index]
    {
        get
        {
            if (index >= 0 && index < _shipments.Length)
                return _shipments[index];
            return null;
        }
        set
        {
            if (index >= 0 && index < _shipments.Length)
                _shipments[index] = value;
        }
    }

    // String indexer: first shipment with the matching tracking code, or null
    public Shipment? this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
                    return _shipments[i];
            }
            return null;
        }
    }

    // Adds the shipment to the first available position
    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
            return false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false; // the center is full
    }

    // Removes the shipment with the given tracking code
    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] != null && _shipments[i]!.TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }

    // Prints all stored shipments
    public void PrintAllShipments()
    {
        bool any = false;

        for (int i = 0; i < _shipments.Length; i++)
        {
            Shipment? shipment = _shipments[i];
            if (shipment == null)
                continue;

            any = true;
            shipment.PrintShipment();   // polymorphism: each type prints its own details
            Console.WriteLine();
            Console.WriteLine(new string('-', 40));
            Console.WriteLine();
        }

        if (!any)
            Console.WriteLine("No shipments.");
    }
}
