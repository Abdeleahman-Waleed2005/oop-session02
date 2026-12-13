//1.

//* a) DeliveryAddress is a struct (value type). When copied, a new independent copy is created.Modifying the copy does not affect the original.
//* b) Customer is a class (reference type). When copied, both variables refer to the same object. Modifying the object through one variable affects the other.


//2.
//- a)
//* All fields are public and can be accessed directly.
//* No validation is applied to the data.
//* Invalid values can be assigned.
//* Data is not protected from unwanted modifications.
//- b) Using private fields and public properties provides encapsulation, controls access to data, and allows validation before assigning values.




using System;

// Q1 - Create DeliveryAddress struct
public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    // Constructor
    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    // GetFullAddress Method
    public string GetFullAddress()
    {
        return BuildingNumber + ", " + Street + ", " + City;
    }
}


// Q2 - Create Shipment Class
public class Shipment
{
    private string description;
    private decimal weight;
    private decimal deliveryFee;

    public string TrackingCode { get; private set; }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    // EstimatedCost Property
    public virtual decimal EstimatedCost
    {
        get { return DeliveryFee + (Weight * 5); }
    }

    // Constructor Overloading
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50,
              new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Smart Delivery System");
        }
    }
    public Shipment(string trackingCode, string description,
        decimal weight, decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (!string.IsNullOrWhiteSpace(trackingCode))
            TrackingCode = trackingCode;

        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    // UpdateDeliveryFee Method
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    // PrintShipment Method
    public virtual void PrintShipment()
    {
        Console.WriteLine("Tracking Code : " + TrackingCode);
        Console.WriteLine("Description   : " + Description);
        Console.WriteLine("Weight        : " + Weight + " KG");
        Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
        Console.WriteLine("Destination   : " + Destination.GetFullAddress());
        Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
    }
}

// Q3 - Create StandardShipment Class
public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode,
        string description, decimal weight,
        decimal deliveryFee, DeliveryAddress destination)

        : base(trackingCode, description, weight,
              deliveryFee, destination)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nStandard Shipment");
        base.PrintShipment();
    }
}



// Q4 - Create ExpressShipment Class
public class ExpressShipment : Shipment
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get { return extraFee; }
        set
        {
            if (value >= 0)
                extraFee = value;
        }
    }

    // Override EstimatedCost
    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + ExtraFee; }
    }

    // Constructor
    public ExpressShipment(string trackingCode,
        string description, decimal weight,
        decimal deliveryFee, DeliveryAddress destination,
        decimal extraFee)

        : base(trackingCode, description, weight,
              deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nExpress Shipment");
        base.PrintShipment();
        Console.WriteLine("Extra Fee     : " + ExtraFee + " EGP");
    }
}


// Q5 - Create InternationalShipment Class
public class InternationalShipment : Shipment
{
    private string destinationCountry;
    private decimal customsFee;

    public string DestinationCountry
    {
        get { return destinationCountry; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get { return customsFee; }
        set
        {
            if (value >= 0)
                customsFee = value;
        }
    }

    // Override EstimatedCost
    public override decimal EstimatedCost
    {
        get { return base.EstimatedCost + CustomsFee; }
    }

    // Constructor
    public InternationalShipment(string trackingCode,
        string description, decimal weight,
        decimal deliveryFee, DeliveryAddress destination,
        string destinationCountry, decimal customsFee)

        : base(trackingCode, description, weight,
              deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\nInternational Shipment");
        base.PrintShipment();
        Console.WriteLine("Destination Country: " + DestinationCountry);
        Console.WriteLine("Customs Fee        : " + CustomsFee + " EGP");
    }
}


// Q6 - Create DeliveryCenter Class
public class DeliveryCenter
{
    public string CenterName { get; set; }

    private Shipment[] shipments = new Shipment[20];
    private int count = 0;

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    // Integer Indexer
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < count)
                return shipments[index];

            return default;
        }

        set
        {
            if (index >= 0 && index < count)
                shipments[index] = value;
        }
    }

    // String Indexer
    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                    return shipments[i];
            }

            return default;
        }
    }

    // AddShipment Method
    public bool AddShipment(Shipment shipment)
    {
        if (count >= 20 || shipment == null)
            return false;

        shipments[count] = shipment;
        count++;

        return true;
    }

    // RemoveShipment Method
    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < count; i++)
        {
            if (shipments[i].TrackingCode == trackingCode)
            {
                for (int j = i; j < count - 1; j++)
                {
                    shipments[j] = shipments[j + 1];
                }

                shipments[count - 1] = null;
                count--;

                return true;
            }
        }

        return false;
    }

    // PrintAllShipments Method
    public void PrintAllShipments()
    {
        Console.WriteLine("\n================================");
        Console.WriteLine("Delivery Center: " + CenterName);
        Console.WriteLine("================================");

        for (int i = 0; i < count; i++)
        {
            shipments[i].PrintShipment();
            Console.WriteLine("--------------------------------");
        }
    }
}


// Q7 - Main Method
class Program
{
    static string ReadText(string message)
    {
        string value;

        do
        {
            Console.Write(message);
            value = Console.ReadLine();
        }
        while (string.IsNullOrWhiteSpace(value));

        return value;
    }

    static decimal ReadPositiveDecimal(string message)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out value) && value > 0)
                return value;

            Console.WriteLine("Enter a valid positive number.");
        }
    }

    static decimal ReadNonNegativeDecimal(string message)
    {
        decimal value;

        while (true)
        {
            Console.Write(message);

            if (decimal.TryParse(Console.ReadLine(), out value) && value >= 0)
                return value;

            Console.WriteLine("Enter a valid number (0 or greater).");
        }
    }

    static DeliveryAddress ReadAddress()
    {
        string city = ReadText("Enter City: ");
        string street = ReadText("Enter Street: ");

        int buildingNumber;

        Console.Write("Enter Building Number: ");
        while (!int.TryParse(Console.ReadLine(), out buildingNumber))
        {
            Console.Write("Enter a valid building number: ");
        }

        return new DeliveryAddress(city, street, buildingNumber);
    }

    static void Main(string[] args)
    {
        // Create DeliveryCenter
        string centerName = ReadText("Enter Delivery Center Name: ");

        DeliveryCenter center = new DeliveryCenter(centerName);

        Console.WriteLine("\nEnter Standard Shipment Data");

        string code1 = ReadText("Tracking Code: ");
        string desc1 = ReadText("Description: ");
        decimal weight1 = ReadPositiveDecimal("Weight: ");
        decimal fee1 = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address1 = ReadAddress();

        // Create StandardShipment
        StandardShipment standard = new StandardShipment(
            code1, desc1, weight1, fee1, address1);

        Console.WriteLine("\nEnter Express Shipment Data");

        string code2 = ReadText("Tracking Code: ");
        string desc2 = ReadText("Description: ");
        decimal weight2 = ReadPositiveDecimal("Weight: ");
        decimal fee2 = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address2 = ReadAddress();
        decimal extraFee = ReadNonNegativeDecimal("Extra Fee: ");

        // Create ExpressShipment
        ExpressShipment express = new ExpressShipment(
            code2, desc2, weight2, fee2, address2, extraFee);

        Console.WriteLine("\nEnter International Shipment Data");

        string code3 = ReadText("Tracking Code: ");
        string desc3 = ReadText("Description: ");
        decimal weight3 = ReadPositiveDecimal("Weight: ");
        decimal fee3 = ReadPositiveDecimal("Delivery Fee: ");
        DeliveryAddress address3 = ReadAddress();
        string country = ReadText("Destination Country: ");
        decimal customsFee = ReadNonNegativeDecimal("Customs Fee: ");

        // Create InternationalShipment
        InternationalShipment international = new InternationalShipment(
            code3, desc3, weight3, fee3, address3, country, customsFee);

        // Add Shipments
        Console.WriteLine("\nAdding Shipments...");

        Console.WriteLine(center.AddShipment(standard)
            ? "Shipment Added Successfully."
            : "Failed to Add Shipment.");

        Console.WriteLine(center.AddShipment(express)
            ? "Shipment Added Successfully."
            : "Failed to Add Shipment.");

        Console.WriteLine(center.AddShipment(international)
            ? "Shipment Added Successfully."
            : "Failed to Add Shipment.");

        // Print All Shipments
        center.PrintAllShipments();

        // Search Shipment using String Indexer
        string searchCode = ReadText("\nEnter Tracking Code to Search: ");

        Shipment found = center[searchCode];

        if (found != null)
        {
            Console.WriteLine("Shipment Found:");
            found.PrintShipment();
        }
        else
        {
            Console.WriteLine("Shipment Not Found.");
        }

        // Remove Shipment
        string removeCode = ReadText("\nEnter Tracking Code to Remove: ");

        if (center.RemoveShipment(removeCode))
            Console.WriteLine("Shipment Removed Successfully.");
        else
            Console.WriteLine("Shipment Not Found.");

        // Print Remaining Shipments
        Console.WriteLine("\nRemaining Shipments:");
        center.PrintAllShipments();
    }
}

