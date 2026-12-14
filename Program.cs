using SmartDeliverySystem.Interfaces;
using SmartDeliverySystem.Models;
using SmartDeliverySystem.Services;

const string Separator = "==========================================";

// a, b, c. Create one shipment of each type
var standard = new StandardShipment(
    "SH001", "Laptop", 3m, 35m,
    new DeliveryAddress("12 El Gomhoria St", "Mansoura", "Egypt"))
{
    Status = ShipmentStatus.Ready
};

var express = new ExpressShipment(
    "SH002", "Documents", 1m, 70m,
    new DeliveryAddress("5 Tahrir Sq", "Cairo", "Egypt"),
    extraFee: 30m)
{
    Status = ShipmentStatus.OutForDelivery
};

var international = new InternationalShipment(
    "SH003", "Camera", 2m, 200m,
    new DeliveryAddress("Hauptstrasse 10", "Berlin", "Germany"),
    customsFee: 60m)
{
    Status = ShipmentStatus.Delivered
};

// d. Add all shipments to the DeliveryCenter
var center = new DeliveryCenter();
center.AddShipment(standard);
center.AddShipment(express);
center.AddShipment(international);

// e. Print all shipment details
Console.WriteLine(Separator);
Console.WriteLine("Delivery Center");
Console.WriteLine(Separator);
Console.WriteLine();
center.PrintAllShipments();

var report = new DeliveryReport();

// f. Print the tracking status of every shipment
Console.WriteLine(Separator);
Console.WriteLine("Tracking Status");
center.PrintTrackingStatuses();

// g. Print the insurance cost of every shipment
Console.WriteLine(Separator);
Console.WriteLine("Insurance");
report.PrintInsurance(standard);
report.PrintInsurance(express);
report.PrintInsurance(international);

// h. ITrackable[] array
Console.WriteLine(Separator);
Console.WriteLine("ITrackable[] Array");
ITrackable[] trackables = { standard, express, international };
foreach (ITrackable t in trackables)
    report.PrintShipment(t);

// i. IInsurable[] array
Console.WriteLine(Separator);
Console.WriteLine("IInsurable[] Array");
IInsurable[] insurables = { standard, express, international };
foreach (IInsurable i in insurables)
    report.PrintInsurance(i);

Console.WriteLine(Separator);
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
