using AutoServis.Entity;
using AutoServis.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Menus
{
    public class ManagerMenu
    {
        private readonly VehicleService vehicleService;
        private readonly ReceiptService receiptService;

        public ManagerMenu(VehicleService vehicleService, ReceiptService receiptService)
        {
            this.vehicleService = vehicleService;
            this.receiptService = receiptService;
        }

        public void ShowManagerMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("  * Menadzer meni *   ");
                Console.WriteLine("  1. Dodaj novo vozilo.");
                Console.WriteLine("  2. Prikazi sva vozila");
                Console.WriteLine("  3. Prikazi sve izdate racune.");
                Console.WriteLine("  0. Izlaz.");

                Console.WriteLine("Izaberite opciju: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddNewVehicle();
                        break;
                    case "2":
                        ShowAllVehicles();
                        break;
                    case "3":
                        ShowAllReceipts();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Nepostojeca opcija.");
                        break;

                }
            }

        }

        private void AddNewVehicle()
        {
            try
            {
                Console.WriteLine();

                Console.WriteLine("Unesite registarski broj vazeg vozila: ");
                string registrationNumber = Console.ReadLine();

                Console.WriteLine("Unesite marku vaseg vozila: ");
                string brandName = Console.ReadLine();

                Console.WriteLine("Unesite model vozila: ");
                string modelName = Console.ReadLine();

                Console.WriteLine("Izaberite tip vozila: ");
                Console.WriteLine("1. Car");
                Console.WriteLine("2. Truck");
                Console.WriteLine("3. Motorcycle");

                string typeOfVehicle = Console.ReadLine();

                VehicleType vehicleType;

                if (typeOfVehicle == "1")
                    vehicleType = VehicleType.Car;
                else if (typeOfVehicle == "2")
                    vehicleType = VehicleType.Truck;
                else if (typeOfVehicle == "3")
                    vehicleType = VehicleType.Motorcycle;
                else
                {
                    Console.WriteLine("\nUneli ste nepostojeci tip vozila.");
                    return;
                }

                Console.WriteLine("\nUnesite procenjenu cenu usluge:");
                bool parsed = decimal.TryParse(Console.ReadLine(), out decimal estimatedPrice);

                if (!parsed)
                {
                    Console.WriteLine("\nPogresan unos cene.");
                    return;
                }

                Vehicle vehicle = new Vehicle(Guid.NewGuid(), registrationNumber, brandName, modelName, vehicleType, estimatedPrice, false);

                vehicleService.AddVehicle(vehicle);

                Console.WriteLine("\nNovo vozilo uspesno dodato.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nGreska: {ex.Message}");
            }
        }

        private void ShowAllVehicles()
        {
            Console.WriteLine();

            List<Vehicle> vehicles = vehicleService.GetAllVehicles();

            if (vehicles.Count == 0)
            {
                Console.WriteLine("\nNema ni jednog vozila u listi.");
                return;
            }


            Console.WriteLine("      Lista svih vozila: \n");
            foreach (Vehicle v in vehicles)
            {


                Console.WriteLine("    ************************************* ");

                //Console.WriteLine("   -----------------------------------------");
                Console.WriteLine($"  ID: {v.ID}");
                Console.WriteLine($"  Registracija: {v.LicensePlate}");
                Console.WriteLine($"  Marka: {v.Brand}");
                Console.WriteLine($"  Model: {v.Model}");
                Console.WriteLine($"  Tip: {v.Type}");
                Console.WriteLine($"  Procenjena cena: {v.EstimatedServicePrice}");
                if (v.IsServiced == false)
                {
                    Console.WriteLine("  Serivs: Nije zavrsen!");
                }
                else
                {
                    Console.WriteLine("  Servis: Zavrsen!");
                }
            }
        }

        private void ShowAllReceipts()
        {
            Console.WriteLine();

            List<Receipt> receipts = receiptService.GetAllReceipts();

            if (receipts.Count == 0)
            {
                Console.WriteLine("\nNema izdatih racuna.");
                return;
            }

            Console.WriteLine("      Lista svih racuna: \n");


            foreach (Receipt r in receipts)
            {
                Console.WriteLine();

                Console.WriteLine("    ************************************* ");

                //Console.WriteLine("   -----------------------------------------");
                Console.WriteLine($"  ID of receipt: {r.ID}");
                Console.WriteLine($"  Ime mehanicara koji je izdao racun: {r.MechanicFullName}");
                Console.WriteLine($"  Datum i vreme izdavanja: {r.IssuedAt}");
                Console.WriteLine($"  Ukupan iznos: {r.TotalAmount} din.");
            }
        }
    }
}
