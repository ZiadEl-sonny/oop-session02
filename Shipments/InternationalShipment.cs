using oop_session02.Delivery;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02.Shipments
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        public InternationalShipment(
             string trackingCode,
             string description,
             decimal weight,
             decimal deliveryFee,
             DeliveryAddress destination,
             string destinationCountry,
             decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
            {
                if (string.IsNullOrWhiteSpace(destinationCountry))
                    throw new ArgumentException("Destination Country is required.");

                if (customsFee < 0)
                    throw new ArgumentException("Customs Fee cannot be negative.");

                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

    }
}
