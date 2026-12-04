using System;
using System.Collections.Generic;
using System.Text;

namespace assigment_s_3_oop
{
    internal class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)
            {
                shipment.PrintShipment();
            }
        }
    }
}
