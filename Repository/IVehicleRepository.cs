using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Repository
{
    public interface IVehicleRepository
    {
        void AddVehicle(Vehicle vehicle);

        List<Vehicle> GetAllVehicles();

        void UpdateVehicle(Vehicle vechicle); //mozda da bi upedjotvali onaj za koji je servis odradjen? 
    }
}
