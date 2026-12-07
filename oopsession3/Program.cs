using System;

public class DeliveryAddress
{
    public string Street { get; }
    public string City { get; }

    public DeliveryAddress(string street, string city)
    {
        Street = street;
        City = city;
    }

    public override string ToString() => $"{Street}, {City}";
}

public class Driver
{
    public int DriverId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }

    public Driver(int driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}

public class Shipment
{
    public string TrackingCode { get; }
    public string Description { get; }
    public double Weight { get; private set; }
    public double DeliveryFee { get; }
    public DeliveryAddress Address { get; }

    public Shipment(string trackingCode, string description, double weight,
                    double deliveryFee, string street, string city)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Address = new DeliveryAddress(street, city);
    }

    public virtual string ShipmentType => "Shipment";

    public virtual double EstimatedCost => DeliveryFee + (Weight * 5);

    public void UpdateWeight(double newWeight)
    {
        if (newWeight <= 0)
            throw new ArgumentException("Weight must be greater than zero", nameof(newWeight));
        Weight = newWeight;
    }

    public void UpdateWeight(double newWeight, double extraPackingWeight)
    {
        if (newWeight <= 0 || extraPackingWeight < 0)
            throw new ArgumentException("Invalid weight values.");
        Weight = newWeight + extraPackingWeight;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        PrintCommonFields(14);
        PrintField("Estimated Cost", $"{EstimatedCost} EGP", 14);
    }

    protected void PrintCommonFields(int pad)
    {
        PrintField("Tracking Code", TrackingCode, pad);
        PrintField("Description", Description, pad);
        PrintField("Weight", $"{Weight} KG", pad);
        PrintField("Delivery Fee", $"{DeliveryFee} EGP", pad);
    }

    protected static void PrintField(string label, object value, int pad)
    {
        Console.WriteLine($"{label.PadRight(pad)}: {value}");
    }
}

public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, double weight,
                            double deliveryFee, string street, string city)
        : base(trackingCode, description, weight, deliveryFee, street, city)
    {
    }

    public override string ShipmentType => "Standard Shipment";

    public override void PrintShipment()
    {
        base.PrintShipment();
    }
}

public class ExpressShipment : Shipment
{
    public double ExtraFee { get; }

    public ExpressShipment(string trackingCode, string description, double weight,
                           double deliveryFee, double extraFee, string street, string city)
        : base(trackingCode, description, weight, deliveryFee, street, city)
    {
        ExtraFee = extraFee;
    }

    public override string ShipmentType => "Express Shipment";

    public override double EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        PrintCommonFields(14);
        PrintField("Extra Fee", $"{ExtraFee} EGP", 14);
        PrintField("Estimated Cost", $"{EstimatedCost} EGP", 14);
    }
}

public class InternationalShipment : Shipment
{
    public string DestinationCountry { get; }
    public double CustomsFee { get; }

    public InternationalShipment(string trackingCode, string description, double weight,
                                 double deliveryFee, string destinationCountry, double customsFee,
                                 string street, string city)
        : base(trackingCode, description, weight, deliveryFee, street, city)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override string ShipmentType => "International Shipment";

    public override double EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

    public override void PrintShipment()
    {
        Console.WriteLine(ShipmentType);
        Console.WriteLine();
        PrintCommonFields(20);
        PrintField("Destination Country", DestinationCountry, 20);
        PrintField("Customs Fee", $"{CustomsFee} EGP", 20);
        PrintField("Estimated Cost", $"{EstimatedCost} EGP", 20);
    }

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine($"[Customs Report] {TrackingCode} -> {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
    }
}

public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(string trackingCode, string description, double weight,
                                         double deliveryFee, string destinationCountry, double customsFee,
                                         string street, string city)
        : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, street, city)
    {
    }

    public override string ShipmentType => "Priority International Shipment";

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine($"[Priority Customs Report] {TrackingCode}  {DestinationCountry} (fast tracked)");
    }
}

public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(string trackingCode, string description, double weight,
                             double deliveryFee, string street, string city)
        : base(trackingCode, description, weight, deliveryFee, street, city)
    {
    }

    public override string ShipmentType => "Completed Shipment";

    public override void PrintShipment()
    {
        base.PrintShipment();
    }
}

public class DeliveryCenter
{
    private readonly Shipment?[] shipments;
    private int count;

    public Driver? Driver { get; set; }

    public int Count => count;

    public DeliveryCenter(int capacity = 10)
    {
        shipments = new Shipment?[capacity];
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null) throw new ArgumentNullException(nameof(shipment));
        if (count == shipments.Length) return false;

        shipments[count++] = shipment;
        return true;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i]!.TrackingCode == trackingCode)
            {
                for (int j = i; j < count - 1; j++)
                    shipments[j] = shipments[j + 1];

                shipments[--count] = null;
                return true;
            }
        }
        return false;
    }

    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Invalid shipment index.");
            return shipments[index]!;
        }
    }

    public Shipment? this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < count; i++)
                if (shipments[i]!.TrackingCode == trackingCode)
                    return shipments[i];
            return null;
        }
    }

    public void PrintAllShipments()
    {
        Console.WriteLine(new string('=', 42));
        Console.WriteLine("Delivery Center");
        Console.WriteLine(new string('=', 42));
        Console.WriteLine($"Driver : {Driver?.FullName ?? "Not assigned"}");

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine(new string('-', 42));
            shipments[i]!.PrintShipment();
        }

        Console.WriteLine(new string('=', 42));
    }
}

public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
        Console.WriteLine($"{shipment.ShipmentType} Printed Successfully.");
    }
}

public class Program
{
    public static void Main()
    {
        Driver driver = new Driver(1, "Ammar", "01042787875");
        DeliveryCenter center = new DeliveryCenter();
        center.Driver = driver;

        StandardShipment standard = new StandardShipment("S1", "Laptop", 3, 80, "12 Nile St", "Cairo");
        ExpressShipment express = new ExpressShipment("S2", "Mobile Phone", 2, 60, 30, "5 Tahrir Sq", "Cairo");
        InternationalShipment international = new InternationalShipment(
            "S3", "Television", 8, 120, "Germany", 100, "Hauptstrasse 1", "Berlin");

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);
        center.PrintAllShipments();
        Console.WriteLine("Printing Using DeliveryHelper");
        DeliveryHelper.PrintShipmentDetails(standard);
        DeliveryHelper.PrintShipmentDetails(express);
        DeliveryHelper.PrintShipmentDetails(international);
        Console.WriteLine(new string('=', 42));
        Console.WriteLine("Updating Weight");
        Console.WriteLine($"Original Weight : {standard.Weight} KG");
        standard.UpdateWeight(5);
        Console.WriteLine($"Updated Weight : {standard.Weight} KG");
        standard.UpdateWeight(5, 0.5); 
        Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
        Console.WriteLine(new string('=', 42));
        Console.WriteLine("Printing Using Shipment[]");
        Shipment[] mixed = { standard, express, international };
        foreach (Shipment s in mixed)
        {
            s.PrintShipment();
        }
        Console.WriteLine(new string('=', 42));
        Console.WriteLine("Sealed Class");

        CompletedShipment completed = new CompletedShipment("S4", "Books", 2, 40, "9 Zamalek St", "Cairo");
        completed.PrintShipment();
      

        PriorityInternationalShipment priority = new PriorityInternationalShipment(
            "S5", "Medical Supplies", 4, 150, "France", 80, "1 Rue de Rivoli", "Paris");
        priority.GenerateCustomsReport();
        Console.WriteLine(new string('=', 42));
    }
}
