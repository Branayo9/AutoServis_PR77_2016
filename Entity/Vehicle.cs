using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AutoServis.Entity
{
    public class Vehicle
    {
        public Guid ID { get; private set; }
        public string LicensePlate { get; private set; }
        public string Brand { get; private set; }
        public string Model { get; private set; }
        public VehicleType Type { get; private set; }
        public decimal EstimatedServicePrice { get; private set; }
        public bool IsServiced { get; private set; }

        [JsonConstructor]

        public Vehicle(Guid id, string licensePlate, string brand, string model, VehicleType type, decimal estimatedServicePrice, bool isServiced)
        {
            ID = id;
            LicensePlate = licensePlate;
            Brand = brand;
            Model = model;
            Type = type;
            EstimatedServicePrice = estimatedServicePrice;
            IsServiced = isServiced;
        }

        public Vehicle(string licensePlate, string brand, string model, VehicleType type, decimal estimatedServicePrice)
        {
            ID = Guid.NewGuid();
            LicensePlate = licensePlate;
            Brand = brand;
            Model = model;
            Type = type;
            EstimatedServicePrice = estimatedServicePrice;
            IsServiced = false;
        }

        public void MarkAsServiced()
        {
            IsServiced = true;
        }


    }
}
