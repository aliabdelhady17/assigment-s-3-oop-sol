using System;
using System.Collections.Generic;
using System.Text;

namespace assigment_s_3_oop
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
            : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
        }
    }
}
