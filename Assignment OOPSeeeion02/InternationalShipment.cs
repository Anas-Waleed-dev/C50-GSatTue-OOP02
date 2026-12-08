using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOPSeeeion02
{
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;
        public string DestinationCountry {
            get { return _destinationCountry; }
            set {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;

                }
            }
            }
        public decimal CustomsFee {
            get { return _customsFee;}
            set { if (value >= 0) { _customsFee = value; } }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        public InternationalShipment(string TrackingCode , string Description,
                                     decimal Weight, decimal DeliveryFee , DeliveryAddress Destination,
                                     string DestinationCountry,decimal CustomsFee)
                                    :base(TrackingCode, Description, Weight, DeliveryFee, Destination)    
        {
           this._destinationCountry=DestinationCountry;
           this._customsFee = CustomsFee;
        }
    }
}
