using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Services
{
    public interface IServicePricing
    {
         decimal CalculatePricing(Vehicle vehicle);
    }
}
