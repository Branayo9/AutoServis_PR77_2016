using AutoServis.Entity;
using AutoServis.Logging;
using AutoServis.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository vehicleRepository;
        private readonly ILoggerSerivce loggerSerivce;

        public VehicleService(IVehicleRepository vehicleRepository,ILoggerSerivce loggerSerivce)
        {
            this.vehicleRepository = vehicleRepository;
            this.loggerSerivce = loggerSerivce;
        }
        public void AddVehicle(Vehicle vehicle)
        {
            List<Vehicle> vehicles  = vehicleRepository.GetAllVehicles();

            if(vehicles.Count >= 10 )
            {
                loggerSerivce.Log(LogType.WARNING,$"Vozilo '{vehicle.LicensePlate}' nije dodato jer nema mesta.");
                throw new InvalidOperationException("Maksimalan broj vozila na servisu je 10.");
            }

            vehicleRepository.AddVehicle(vehicle);
            loggerSerivce.Log(LogType.INFO,$"Vozilo {vehicle.LicensePlate} je uspesno dodato.");
        }

        public void FinishService(Guid vehicleID)
        {
            List<Vehicle> vehicles = vehicleRepository.GetAllVehicles();
            Vehicle vehicle = vehicles.FirstOrDefault(v => v.ID == vehicleID);

            if(vehicle == null)
            {
                loggerSerivce.Log(LogType.ERROR, $"Vozilo sa ID '{vehicleID}' nije pronadjeno");
                throw new InvalidOperationException("Vozilo nije pronadjeno");
            }

            vehicle.MarkAsServiced();
            vehicleRepository.UpdateVehicle(vehicle);

            loggerSerivce.Log(LogType.INFO,$"Servis za vozilo '{vehicleID}' je uspesno zavrseno.");

        }

        public List<Vehicle> GetAllVehicles()
        {
            return vehicleRepository.GetAllVehicles();
        }

        public List<Vehicle> GetUnservicedVehicles()
        {
            return vehicleRepository.GetAllVehicles().Where(v => !v.IsServiced).ToList();
        }

        public Vehicle GetVehicleByID(Guid ID)
        {

            List<Vehicle> vehicles = vehicleRepository.GetAllVehicles();
            Vehicle vehicle = vehicles.FirstOrDefault(v => v.ID == ID);


            if (vehicle == null)
            {
                loggerSerivce.Log(LogType.ERROR, $"Vozilo sa ID '{ID}' nije pronadjeno");
                throw new InvalidOperationException("Vozilo nije pronadjeno");

            }

            loggerSerivce.Log(LogType.INFO, $"Vozilo sa ID '{ID}' je pronadjeno");

            return vehicle;
        }
    }
}
