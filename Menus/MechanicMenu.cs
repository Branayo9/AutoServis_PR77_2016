using AutoServis.Entity;
using AutoServis.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Menus
{
    public class MechanicMenu
    {
        private readonly VehicleService vehicleService;
        private readonly ReceiptService receiptService;
        private readonly User loggedUser;

        public MechanicMenu(VehicleService vehicleService, ReceiptService receiptService, User loggedUser)
        {
            this.vehicleService = vehicleService;
            this.receiptService = receiptService;
            this.loggedUser = loggedUser;
        }

        public void ShowMechanicMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("  * Mehanicar meni *   ");
                Console.WriteLine("  1. Prikaz neservisiranih vozila.");
                Console.WriteLine("  2. Zavrsi servis i izdaj racun.");
                Console.WriteLine("  0. Izlaz");

                Console.WriteLine("Izaberite opciju: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowAllUnservicedVehicles();
                        break;
                    case "2":
                        FinishServiceAndIssueReceipt();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Nepostojeca opcija.");
                        break;
                }
            }
        }





        private void ShowAllUnservicedVehicles()
        {
            List<Vehicle> unservicedVehicles = vehicleService.GetUnservicedVehicles();

            if(unservicedVehicles.Count == 0)
            {
                Console.WriteLine("\nNema vozila koji cekaju servis");
                return;
            }

            Console.WriteLine("      Lista svih nerservisiranih vozila ");


            foreach(Vehicle v in unservicedVehicles)
            {
                Console.WriteLine("    ************************************* ");

                //Console.WriteLine("   -----------------------------------------");
                Console.WriteLine($"  ID: {v.ID}");
                Console.WriteLine($"  Registracija: {v.LicensePlate}");
                Console.WriteLine($"  Marka: {v.Brand}");
                Console.WriteLine($"  Model: {v.Model}");
                Console.WriteLine($"  Tip: {v.Type}");
                Console.WriteLine($"  Procenjena cena: {v.EstimatedServicePrice}");
            }

        }

        private void FinishServiceAndIssueReceipt()
        {
            try
            {
                List<Vehicle> vehicles = vehicleService.GetUnservicedVehicles();

                if (vehicles.Count == 0)
                {
                    Console.WriteLine("\nNema vozila za servisiranje.");
                    return;
                }

                Console.WriteLine("    Vozila koja cekaju servis: ");

                foreach (Vehicle v in vehicles)
                {
                    Console.WriteLine("    ************************************* ");
                    Console.WriteLine($"  ID: {v.ID}");
                    Console.WriteLine($"  Registracija: {v.LicensePlate}");
                    Console.WriteLine($"  Marka: {v.Brand}");
                    Console.WriteLine($"  Model: {v.Model}");
                    Console.WriteLine($"  Tip: {v.Type}");
                }

                Console.WriteLine("Unesite ID vozila ciji servis je zavrsen: ");
                bool parsed = Guid.TryParse(Console.ReadLine(), out Guid vehicleID);

                if (!parsed)
                {
                    Console.WriteLine("Niste dobro uneli ID.");
                    return;
                }

                vehicleService.FinishService(vehicleID);
                Vehicle vehicle = vehicleService.GetVehicleByID(vehicleID);
                Receipt newReceipt = receiptService.IssueReceipt(loggedUser, vehicle);

                Console.WriteLine("   Servis je zavrsen i racun je izdat.");
                Console.WriteLine("   -----------------------------------------");
                Console.WriteLine($"  Ime mehanicara koji je izdao racun: {newReceipt.MechanicFullName}");
                Console.WriteLine($"  Datum i vreme izdavanja: {newReceipt.IssuedAt}");
                Console.WriteLine($"  Ukupan iznos: {newReceipt.TotalAmount} din.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Greska: {ex.Message}");
            }


        }


    }

    }

