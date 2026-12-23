using System;

namespace SmartDelivery
{
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            if (City == null && Street == null)
                return "Not specified";

            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    // Composition: each Shipment holds its own DeliveryAddress (Destination).
    // It is a struct, so the value lives and dies with its shipment.
    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public abstract class Shipment
    {
        private string trackingCode = "UNKNOWN";
        private string description = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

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
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public abstract decimal EstimatedCost { get; }

        // Shared part of the formula, used by the child classes
        protected decimal BaseCost => DeliveryFee + Weight * 5;

        public virtual string ShipmentType => "Shipment";

        protected Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
        }

        protected Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        // Method overloading: same name, different parameters
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        public abstract void PrintShipment();

        protected void PrintBaseDetails()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
            Console.WriteLine($"Destination    : {Destination.GetFullAddress()}");
        }

        protected void PrintEstimatedCost()
        {
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
    }

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode) : base(trackingCode)
        {
        }

        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string ShipmentType => "Standard Shipment";

        public override decimal EstimatedCost => BaseCost;

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";

        public decimal CalculateInsurance() => EstimatedCost * 0.05m;

        public override void PrintShipment()
        {
            PrintBaseDetails();
            PrintEstimatedCost();
        }
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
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

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => BaseCost + ExtraFee;

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";

        public decimal CalculateInsurance() => EstimatedCost * 0.08m;

        public override string ShipmentType => "Express Shipment";

        public override void PrintShipment()
        {
            PrintBaseDetails();
            Console.WriteLine($"Extra Fee      : {ExtraFee} EGP");
            PrintEstimatedCost();
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry = "Unknown";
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

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost => BaseCost + CustomsFee;

        public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

        public decimal CalculateInsurance() => EstimatedCost * 0.12m;

        public override string ShipmentType => "International Shipment";

        public override void PrintShipment()
        {
            PrintBaseDetails();
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee    : {CustomsFee} EGP");
            PrintEstimatedCost();
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report: {TrackingCode} to {DestinationCountry}, fee {CustomsFee} EGP");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public override string ShipmentType => "Priority International Shipment";

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine("Priority       : Yes");
        }

        // Sealed method: classes that inherit from this one cannot override it
        public sealed override void GenerateCustomsReport()
        {
            Console.Write("[PRIORITY] ");
            base.GenerateCustomsReport();
        }
    }

    // Sealed class: no class can inherit from it
    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string ShipmentType => "Completed Shipment";

        public override decimal EstimatedCost => BaseCost;

        public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

        public decimal CalculateInsurance() => EstimatedCost * 0.05m;

        public override void PrintShipment()
        {
            PrintBaseDetails();
            PrintEstimatedCost();
            Console.WriteLine("Status         : Completed");
        }
    }

    // Aggregation: a Driver is created outside the center and can exist without it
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

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment(); // dynamic binding
        }
    }

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string name = shipment is Shipment s ? s.ShipmentType : "Shipment";
            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():0.00} EGP");
        }
    }

    public class DeliveryCenter
    {
        private readonly Shipment?[] shipments = new Shipment?[20];
        private string centerName = "Unknown";

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }

        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    return default;

                return shipments[index];
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                int index = FindIndex(trackingCode);
                return index == -1 ? default : shipments[index];
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            int index = FindIndex(trackingCode);

            if (index == -1)
                return false;

            shipments[index] = null;
            return true;
        }

        public void PrintAllShipments()
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("------------------------------------------");
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment is ITrackable trackable)
                    Console.WriteLine(trackable.GetTrackingStatus());
            }
        }

        private int FindIndex(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.Equals(shipments[i]?.TrackingCode, trackingCode,
                                  StringComparison.OrdinalIgnoreCase)
                    && shipments[i] != null)
                    return i;
            }

            return -1;
        }
    }

    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Driver Data");
            Driver driver = new Driver(ReadBuildingNumber("Driver Id: "),
                ReadText("Full Name: "), ReadText("Phone Number: "));

            DeliveryCenter center = new DeliveryCenter(ReadText("\nEnter Delivery Center Name: "));
            center.Driver = driver;

            Console.WriteLine("\nStandard Shipment Data");
            var data = ReadShipmentData();
            Shipment standard = new StandardShipment(data.Code, data.Description,
                data.Weight, data.Fee, data.Address);

            Console.WriteLine("\nExpress Shipment Data");
            data = ReadShipmentData();
            Shipment express = new ExpressShipment(data.Code, data.Description,
                data.Weight, data.Fee, data.Address,
                ReadDecimal("Extra Fee: ", true));

            Console.WriteLine("\nInternational Shipment Data");
            data = ReadShipmentData();
            string country = ReadText("Destination Country: ");
            decimal customsFee = ReadDecimal("Customs Fee: ", true);
            Shipment international = new InternationalShipment(data.Code, data.Description,
                data.Weight, data.Fee, data.Address, country, customsFee);

            Console.WriteLine();
            foreach (Shipment shipment in new[] { standard, express, international })
            {
                Console.WriteLine(center.AddShipment(shipment)
                    ? "Shipment Added Successfully."
                    : "Delivery center is full.");
            }

            PrintTitle($"Delivery Center : {center.CenterName}");
            Console.WriteLine($"Driver : {center.Driver.FullName}");
            Console.WriteLine("------------------------------------------");
            center.PrintAllShipments();

            PrintTitle("Tracking Status");
            center.PrintTrackingStatuses();

            PrintTitle("Insurance");
            IInsurable[] insurables =
            {
                (IInsurable)standard, (IInsurable)express, (IInsurable)international
            };
            foreach (IInsurable item in insurables)
                DeliveryReport.PrintInsurance(item);

            PrintTitle("Tracking Status Using ITrackable[]");
            ITrackable[] trackables =
            {
                (ITrackable)standard, (ITrackable)express, (ITrackable)international
            };
            foreach (ITrackable item in trackables)
                DeliveryReport.PrintShipment(item);

            PrintTitle("Insurance Using IInsurable[]");
            foreach (IInsurable item in insurables)
                Console.WriteLine($"{item.CalculateInsurance():0.00} EGP");

            PrintTitle("Interface Polymorphism Demonstrated Successfully.");

            PrintTitle("Printing Using DeliveryHelper...");
            foreach (Shipment shipment in new[] { standard, express, international })
            {
                DeliveryHelper.PrintShipmentDetails(shipment);
                Console.WriteLine($"{shipment.ShipmentType} Printed Successfully.\n");
            }

            PrintTitle("Updating Weight...");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            PrintTitle("Printing Using Shipment[]...");
            Shipment[] mixed = { standard, express, international };
            foreach (Shipment shipment in mixed)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }

            PrintTitle("Sealed Class and Sealed Method");
            DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            // class X : CompletedShipment { }  // Error: cannot derive from a sealed type
            Shipment completed = new CompletedShipment("SH004", "Books", 1, 50, address);
            completed.PrintShipment();
            Console.WriteLine();

            // A child of PriorityInternationalShipment cannot override GenerateCustomsReport()
            InternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Documents", 1, 150, address, "France", 40);
            priority.GenerateCustomsReport();

            Shipment? found = center[ReadText("\nEnter Tracking Code to Search: ")];

            if (found != null)
            {
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}\n");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            string codeToRemove = ReadText("\nEnter Tracking Code to Remove: ");
            Console.WriteLine(center.RemoveShipment(codeToRemove)
                ? "Shipment Removed Successfully."
                : "Shipment not found.");

            PrintTitle("Remaining Shipments");
            center.PrintAllShipments();

            Console.WriteLine("\n--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
        }

        static void PrintTitle(string title)
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine(title);
            Console.WriteLine("==========================================");
        }

        static (string Code, string Description, decimal Weight, decimal Fee,
                DeliveryAddress Address) ReadShipmentData()
        {
            string code = ReadText("Tracking Code: ");
            string description = ReadText("Description: ");
            decimal weight = ReadDecimal("Weight: ", false);
            decimal fee = ReadDecimal("Delivery Fee: ", false);
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            int building = ReadBuildingNumber("Building Number: ");

            return (code, description, weight, fee, new DeliveryAddress(city, street, building));
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Value cannot be empty.");
            }
        }

        static decimal ReadDecimal(string prompt, bool allowZero)
        {
            while (true)
            {
                Console.Write(prompt);

                if (decimal.TryParse(Console.ReadLine(), out decimal value)
                    && (value > 0 || (allowZero && value == 0))
                    && value <= 1_000_000)
                    return value;

                Console.WriteLine(allowZero
                    ? "Enter a number from 0 to 1000000."
                    : "Enter a number greater than 0 and up to 1000000.");
            }
        }

        static int ReadBuildingNumber(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                    return value;

                Console.WriteLine("Enter a whole number greater than 0.");
            }
        }
    }
}
