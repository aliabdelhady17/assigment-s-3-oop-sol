using System;
using System.Collections.Generic;
using System.Text;

namespace assigment_s_3_oop
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("DestinationCountry cannot be null, empty, or whitespace.");
                }
                destinationCountry = value;
            }
        }
        private decimal customsFee;
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0) { customsFee = value; }
            }
        }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) + CustomsFee; } }

        public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal customsFee, string destinationCountry) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} KG");
            Console.WriteLine($"Delivery Fee       : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report -> TrackingCode: {TrackingCode}, Country: {DestinationCountry}, CustomsFee: {CustomsFee}");
        }
    }
}
