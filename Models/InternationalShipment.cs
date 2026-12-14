using SmartDeliverySystem.Interfaces;

namespace SmartDeliverySystem.Models
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private const decimal InsuranceRate = 0.12m; // 12%
        private decimal _customsFee;

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative.");
                _customsFee = value;
            }
        }

        public string DestinationCountry => Destination.Country;

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
        }

        // Fee + customs  (200 + 60 = 260)
        public override decimal EstimatedCost => DeliveryFee + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
            Console.WriteLine();
        }

        public string GetTrackingStatus() => BuildTrackingStatus();

        public decimal CalculateInsurance() => EstimatedCost * InsuranceRate;
    }
}
