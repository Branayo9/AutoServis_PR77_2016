using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AutoServis.Repository
{
    public class JsonVehicleRepository: IVehicleRepository
    {
        //private const string FilePath = "Data/vehicles.json";
        private readonly string FilePath = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "Data", "vehicles.json");

        public void AddVehicle(Vehicle vehicle)
        {
            List<Vehicle> vehicles = GetAllVehicles();

            vehicles.Add(vehicle);

            var options = new JsonSerializerOptions { WriteIndented = true };

            string jsonOutput = JsonSerializer.Serialize( vehicles,options);

            File.WriteAllText(FilePath, jsonOutput);
        }

        public List<Vehicle> GetAllVehicles()
        {
            if(!File.Exists(FilePath))
            {
                return new List<Vehicle>();

            }


            string fileContent = File.ReadAllText(FilePath);

            List<Vehicle> vehicles = JsonSerializer.Deserialize <List<Vehicle>>(fileContent);

            if (vehicles == null)
            {
                vehicles = new List<Vehicle>();
            }

            return vehicles;
        }

        public void UpdateVehicle(Vehicle vehicle)
        {
            List<Vehicle> vehicles = GetAllVehicles();

            for (int i = 0; i < vehicles.Count; i++)
            {
                if (vehicles[i].ID == vehicle.ID)
                {
                    vehicles[i] = vehicle;
                    break;
                }
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonOutput = JsonSerializer.Serialize(vehicles,options);

            File.WriteAllText(FilePath, jsonOutput);
        }

    }
}
