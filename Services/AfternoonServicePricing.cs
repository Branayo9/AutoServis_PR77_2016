using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Services
{
    public class AfternoonServicePricing : IServicePricing
    {
        public decimal CalculatePricing(Vehicle vehicle)
        {
            decimal price = vehicle.EstimatedServicePrice * 1.10m;

            return price;
        }
    }
}
