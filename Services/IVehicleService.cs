using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Services
{
    public interface IVehicleService
    {
        void AddVehicle(Vehicle vehicle);
        List<Vehicle> GetAllVehicles();
        List<Vehicle> GetUnservicedVehicles();

        void FinishService(Guid vehicleID);

        Vehicle GetVehicleByID(Guid ID);
    }
}
