using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOPSeeeion02
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;
        public decimal ExtraFee
        {
            get
            {
                return _extraFee;
            }
            set
            {
                if (_extraFee >= 0)
                {
                    _extraFee = value;
                }
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }
        public ExpressShipment(string TrackingCode, string Description,
                               decimal Weight, decimal DeliveryFee,
                               DeliveryAddress Destination, decimal ExtraFee)
                              : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            this._extraFee = ExtraFee;


        }
    }
}
