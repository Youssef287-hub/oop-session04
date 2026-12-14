using SmartDeliverySystem.Interfaces;

namespace SmartDeliverySystem.Models
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private const decimal InsuranceRate = 0.08m; // 8%
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative.");
                _extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        // Fee + express surcharge  (70 + 30 = 100)
        public override decimal EstimatedCost => DeliveryFee + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
            Console.WriteLine();
        }

        public string GetTrackingStatus() => BuildTrackingStatus();

        public decimal CalculateInsurance() => EstimatedCost * InsuranceRate;
    }
}
