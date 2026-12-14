using SmartDeliverySystem.Interfaces;
using SmartDeliverySystem.Models;

namespace SmartDeliverySystem.Services
{
    public class DeliveryReport
    {
        // Works with ANY object that implements ITrackable
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        // Works with ANY object that implements IInsurable
        public void PrintInsurance(IInsurable shipment)
        {
            string label = shipment switch
            {
                StandardShipment => "Standard Shipment Insurance",
                ExpressShipment => "Express Shipment Insurance",
                InternationalShipment => "International Shipment Insurance",
                _ => "Shipment Insurance"
            };

            Console.WriteLine($"{label} : {shipment.CalculateInsurance():F2} EGP");
        }
    }
}
