using SmartDeliverySystem.Interfaces;
using SmartDeliverySystem.Models;

namespace SmartDeliverySystem.Services
{
    public class DeliveryCenter
    {
        private readonly List<Shipment> _shipments = new();

        public IReadOnlyList<Shipment> Shipments => _shipments;

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException(nameof(shipment));
            _shipments.Add(shipment);
        }

        // Existing behaviour: print every shipment (polymorphic call to the abstract method)
        public void PrintAllShipments()
        {
            string line = new string('-', 42);
            foreach (Shipment shipment in _shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine(line);
            }
        }

        // New in Assignment 04: loops through shipments using the ITrackable interface
        public void PrintTrackingStatuses()
        {
            foreach (Shipment shipment in _shipments)
            {
                if (shipment is ITrackable trackable)
                    Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
    }
}
