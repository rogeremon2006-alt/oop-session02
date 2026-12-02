//Q1
//a)class is refrence type and struct is value type
//b)They support inheritance, so code can be reused instead of duplicated.
//Q2
//a) Shipment is the parent (base) class.
//b) ExpressShipment is the child (derived) class, because it is declared as ExpressShipment : Shipment.
//c) ExpressShipment inherits the TrackingCode property from Shipment. It also has its own ExtraFee property, which is not inherited.
//d) Inheritance is better than duplicating code because the shared code is written once and reused by every child class. A change or bug fix is made in one place only,
//the code is shorter and easier to maintain, and new shipment types can be added easily.
using System;
struct DeliveryAddress
{
    public string Street, City, Country;
    public DeliveryAddress(string street, string city, string country)
    {
        Street = street;
        City = city;
        Country = country;
    }
    public override string ToString() => Street + ", " + City + ", " + Country;
}
class Shipment
{
    string trackingCode, description;
    decimal weight, deliveryFee;

    public string TrackingCode
    {
        get { return trackingCode; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("Tracking code is required");
            trackingCode = value;
        }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("Description is required");
            description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value <= 0) throw new Exception("Weight must be > 0");
            weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        set
        {
            if (value < 0) throw new Exception("Fee must be >= 0");
            deliveryFee = value;
        }
    }
    public string Type { get; set; }
    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5; }
    }
    public Shipment(string code, string desc, decimal weight, decimal fee, DeliveryAddress dest)
        : this(code, desc, weight, "Standard", fee, dest) { }

    public Shipment(string code, string desc, decimal weight, string type, decimal fee, DeliveryAddress dest)
    {
        TrackingCode = code;
        Description = desc;
        Weight = weight;
        Type = type;
        DeliveryFee = fee;
        Destination = dest;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }
    public virtual void PrintShipment()
    {
        Console.WriteLine("Code: " + TrackingCode + " | " + Description + " | Type: " + Type);
        Console.WriteLine("Weight: " + Weight + " | Fee: " + DeliveryFee + " | To: " + Destination);
        Console.WriteLine("Estimated Cost: " + EstimatedCost);
    }
}
class StandardShipment : Shipment
{
    public StandardShipment(string code, string desc, decimal weight, decimal fee, DeliveryAddress dest)
        : base(code, desc, weight, "Standard", fee, dest) { }
}

class ExpressShipment : Shipment
{
    decimal extraFee;

    public decimal ExtraFee
    {
        get { return extraFee; }
        set
        {
            if (value < 0) throw new Exception("Extra fee must be >= 0");
            extraFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5 + ExtraFee; }
    }
    public ExpressShipment(string code, string desc, decimal weight, decimal fee, DeliveryAddress dest, decimal extraFee)
        : base(code, desc, weight, "Express", fee, dest)
    {
        ExtraFee = extraFee;
    }
}
class InternationalShipment : Shipment
{
    string destinationCountry;
    decimal customsFee;

    public string DestinationCountry
    {
        get { return destinationCountry; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("Country is required");
            destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return customsFee; }
        set
        {
            if (value < 0) throw new Exception("Customs fee must be >= 0");
            customsFee = value;
        }
    }

    public override decimal EstimatedCost
    {
        get { return DeliveryFee + Weight * 5 + CustomsFee; }
    }
    public InternationalShipment(string code, string desc, decimal weight, decimal fee, DeliveryAddress dest,
                                 string country, decimal customsFee)
        : base(code, desc, weight, "International", fee, dest)
    {
        DestinationCountry = country;
        CustomsFee = customsFee;
    }
}
class DeliveryCenter
{
    Shipment[] shipments = new Shipment[20];
    int count = 0;

    public string CenterName { get; set; }

    public DeliveryCenter(string name)
    {
        CenterName = name;
    }
    public Shipment this[int index]
    {
        get { return shipments[index]; }
    }
    public Shipment this[string code]
    {
        get
        {
            for (int i = 0; i < count; i++)
                if (shipments[i].TrackingCode == code)
                    return shipments[i];
            return null;
        }
    }
    public bool AddShipment(Shipment s)
    {
        if (count == 20) return false;
        shipments[count] = s;
        count++;
        return true;
    }
    public bool RemoveShipment(string code)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == code)
            {
                for (int j = i; j < count - 1; j++)
                    shipments[j] = shipments[j + 1];

                shipments[count - 1] = null;
                count--;
                return true;
            }
        }
        return false;
    }
    public void PrintAllShipments()
    {
        for (int i = 0; i < count; i++)
        {
            shipments[i].PrintShipment();
            Console.WriteLine();
        }
    }
}
class Program
{
    static string Ask(string text)
    {
        Console.Write(text);
        return Console.ReadLine();
    }

    static decimal AskNumber(string text)
    {
        Console.Write(text);
        return decimal.Parse(Console.ReadLine());
    }

    static DeliveryAddress AskAddress()
    {
        return new DeliveryAddress(Ask("Street: "), Ask("City: "), Ask("Country: "));
    }
    static void Main()
    {
        DeliveryCenter center = new DeliveryCenter(Ask("Center name: "));

        Console.WriteLine("\n-- Standard Shipment --");
        StandardShipment standard = new StandardShipment(
            Ask("Code: "), Ask("Description: "), AskNumber("Weight: "),
            AskNumber("Fee: "), AskAddress());

        Console.WriteLine("\n-- Express Shipment --");
        ExpressShipment express = new ExpressShipment(
            Ask("Code: "), Ask("Description: "), AskNumber("Weight: "),
            AskNumber("Fee: "), AskAddress(), AskNumber("Extra fee: "));

        Console.WriteLine("\n-- International Shipment --");
        InternationalShipment intl = new InternationalShipment(
            Ask("Code: "), Ask("Description: "), AskNumber("Weight: "),
            AskNumber("Fee: "), AskAddress(), Ask("Destination country: "), AskNumber("Customs fee: "));

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(intl);

        Console.WriteLine("\n=== All Shipments ===");
        center.PrintAllShipments();

        Shipment found = center[Ask("Search tracking code: ")];
        if (found != null) found.PrintShipment();
        else Console.WriteLine("Not found");

        if (center.RemoveShipment(Ask("\nRemove tracking code: ")))
            Console.WriteLine("Removed");
        else
            Console.WriteLine("Not found");

        Console.WriteLine("\n=== Remaining Shipments ===");
        center.PrintAllShipments();
    }
}
