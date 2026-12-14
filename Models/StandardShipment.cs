using SmartDeliverySystem.Interfaces;

namespace SmartDeliverySystem.Models
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        private const decimal RatePerKg = 20m;
        private const decimal InsuranceRate = 0.05m; // 5%

        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        // Fee + weight-based charge  (35 + 3 * 20 = 95)
        public override decimal EstimatedCost => DeliveryFee + (Weight * RatePerKg);

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
            Console.WriteLine();
        }

        public string GetTrackingStatus() => BuildTrackingStatus();

        public decimal CalculateInsurance() => EstimatedCost * InsuranceRate;
    }
}
