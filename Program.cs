using AutoServis.Entity;
using AutoServis.Logging;
using AutoServis.Menus;
using AutoServis.Repository;
using AutoServis.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis
{
    internal class Program
    {
        static void Main(string[] args)
        {
    
             IUserRepository userRepository = new JsonUserRepository();
             IVehicleRepository vehicleRepository = new JsonVehicleRepository();
             IReceiptRepository receiptRepository = new JsonReceiptRepository();
             ILoggerSerivce loggerService = new LoggerService();

             IServicePricing servicePricing;

             int hour = DateTime.Now.Hour;

             if (hour >= 8 && hour < 12)
                {
                    servicePricing = new MorningServicePricing();
                }
                else if (hour >= 12 && hour < 16)
                {
                    servicePricing = new AfternoonServicePricing();
                }
                else
                {
                Console.WriteLine("Autoservis trenutno ne radi.");
                Console.WriteLine("Pritisnite bilo koji taster za izlaz...");
                Console.ReadKey();
                return;

                

            }


            AuthenticationService authenticationService = new AuthenticationService(userRepository, loggerService);

            VehicleService vehicleService = new VehicleService(vehicleRepository, loggerService);

            ReceiptService receiptService = new ReceiptService(receiptRepository, servicePricing, loggerService);

            while (true)
            {
              
                Console.WriteLine("Dobrodosli u autoservis. Ulogujte se.");
                Console.WriteLine("Unesite korisnicko ime: ");

                string username = Console.ReadLine();

                Console.WriteLine("Unesite lozinku: ");
                string password = Console.ReadLine();


                try
                {

                    User loggedUser = authenticationService.Login(username, password);


                    if (loggedUser.Role == Role.Manager)
                    {
                        ManagerMenu managerMenu = new ManagerMenu(vehicleService, receiptService);
                        managerMenu.ShowManagerMenu();
                    }
                    else if (loggedUser.Role == Role.Mechanic)
                    {
                        MechanicMenu mechanicMenu = new MechanicMenu(vehicleService, receiptService, loggedUser);
                        mechanicMenu.ShowMechanicMenu();
                    }

                    authenticationService.Logout();

                }
                catch (UnauthorizedAccessException e)
                {
                    Console.WriteLine($"Greska: {e.Message}");
                    continue;
                }

                Console.WriteLine("\nDa li zelite da se ponovo ulogujete? (da/ne)");
                string answer = Console.ReadLine();

                if (answer.ToLower() != "da")
                {
                    break;
                }
                    
            }

            


        }
    }

 }

