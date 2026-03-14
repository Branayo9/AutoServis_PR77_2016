using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Services
{
    public class MorningServicePricing : IServicePricing
    {
        public decimal CalculatePricing(Vehicle vehicle)
        {
            decimal price = vehicle.EstimatedServicePrice * 0.85m;

            return price;
        }
    }
}
