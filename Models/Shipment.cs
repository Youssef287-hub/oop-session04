namespace SmartDeliverySystem.Models
{
    // Step 1: Shipment is now abstract - it cannot be instantiated directly.
    public abstract class Shipment
    {
        private string _trackingCode = string.Empty;
        private string _description = string.Empty;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination = null!;

        // ---------- Existing members (validation kept from Assignment 03) ----------
        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than zero.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get => _destination;
            set => _destination = value ?? throw new ArgumentNullException(nameof(Destination), "Destination cannot be null.");
        }

        // Status shared by all shipment types (used by ITrackable implementations)
        public ShipmentStatus Status { get; set; } = ShipmentStatus.Ready;

        protected Shipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // ---------- Step 2: Abstract members ----------
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        // Shared helper so every type words the tracking status the same way
        protected string BuildTrackingStatus()
        {
            return Status switch
            {
                ShipmentStatus.Ready => $"Shipment {TrackingCode} is Ready.",
                ShipmentStatus.OutForDelivery => $"Shipment {TrackingCode} is Out for Delivery.",
                ShipmentStatus.Delivered => $"Shipment {TrackingCode} has been Delivered.",
                _ => $"Shipment {TrackingCode} has an unknown status."
            };
        }
    }
}
