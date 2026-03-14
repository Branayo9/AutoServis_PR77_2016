using AutoServis.Entity;
using AutoServis.Logging;
using AutoServis.Repository;
using AutoServis.Services;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace AutoServis.Tests.ServicesTests
{
    [TestFixture]
    public class VehicleServiceTests
    {
        private VehicleService vehicleService;
        private Mock<IVehicleRepository> vehicleRepository;
        private Mock<ILoggerSerivce> loggerService;

        public VehicleServiceTests()
        {
            vehicleRepository = new Mock<IVehicleRepository>();
            loggerService = new Mock<ILoggerSerivce>();
            vehicleService = new VehicleService(vehicleRepository.Object, loggerService.Object);
        }

        [SetUp]
        public void Setup()
        {
            vehicleRepository = new Mock<IVehicleRepository>();
            loggerService = new Mock<ILoggerSerivce>();

            loggerService.Setup(l => l.Log(It.IsAny<LogType>(), It.IsAny<string>()));

            vehicleService = new VehicleService(vehicleRepository.Object, loggerService.Object);
        }

        [Test]
        [TestCase("NS-111-AA", "BMW", "X5", VehicleType.Car, 20000)]
        public void  AddVehicle_ShouldAddVehicle_WhenThereIsSpace(string licensePlate,string brand,string model,VehicleType type,decimal estimatedServicePrice)
        {
            vehicleRepository.Setup(r => r.GetAllVehicles()).Returns(new List<Vehicle>());

            Vehicle vehicle = new Vehicle(licensePlate,brand,model,type,estimatedServicePrice);

            vehicleService.AddVehicle(vehicle);

            vehicleRepository.Verify(r => r.AddVehicle(vehicle), Times.Once);
            loggerService.Verify(l => l.Log(LogType.INFO, It.IsAny<string>()), Times.Once);
        }

        [Test]
        [TestCase("BG-222-BB", "Audi", "A4", VehicleType.Car, 15000)]
        public void FinishService_ShouldMarkVehicleAsServiced_WhenVehicleExists(string licensePlate,string brand,string model,VehicleType type, decimal estimatedServicePrice)
        {
            Vehicle vehicle = new Vehicle(licensePlate,brand,model,type,estimatedServicePrice);

            vehicleRepository.Setup(r => r.GetAllVehicles()).Returns(new List<Vehicle> { vehicle });

            vehicleService.FinishService(vehicle.ID);

            Assert.That(vehicle.IsServiced, Is.True);
            vehicleRepository.Verify(r => r.UpdateVehicle(vehicle), Times.Once);
            loggerService.Verify(l => l.Log(LogType.INFO, It.IsAny<string>()), Times.Once);
        }

        [Test]
        [TestCase("KG-333-CC", "Volkswagen", "Golf", VehicleType.Car, 12000)]
        public void GetAllVehicles_ShouldReturnAllVehicles(string licensePlate,string brand,string model,VehicleType type,decimal estimatedServicePrice)
        {
            Vehicle vehicle = new Vehicle(licensePlate,brand,model,type,estimatedServicePrice);

            List<Vehicle> vehicles = new List<Vehicle> { vehicle };

            vehicleRepository.Setup(r => r.GetAllVehicles()).Returns(vehicles);

            List<Vehicle> result = vehicleService.GetAllVehicles();

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].LicensePlate, Is.EqualTo(licensePlate));
            Assert.That(result[0].Brand, Is.EqualTo(brand));
            Assert.That(result[0].Model, Is.EqualTo(model));
            Assert.That(result[0].Type, Is.EqualTo(type));
            Assert.That(result[0].EstimatedServicePrice, Is.EqualTo(estimatedServicePrice));
        }

        [Test]
        [TestCase("PA-444-DD", "Opel", "Astra", VehicleType.Car, 17000)]
        public void GetUnservicedVehicles_ShouldReturnOnlyUnservicedVehicles(string licensePlate,string brand,string model,VehicleType type, decimal estimatedServicePrice)
        {
            Vehicle unservicedVehicle = new Vehicle(licensePlate,brand,model,type,estimatedServicePrice);

            Vehicle servicedVehicle = new Vehicle( "NS-555-EE", "Audi","A6", VehicleType.Car, 25000);

            servicedVehicle.MarkAsServiced();

            vehicleRepository.Setup(r => r.GetAllVehicles()).Returns(new List<Vehicle> { unservicedVehicle, servicedVehicle });

            List<Vehicle> result = vehicleService.GetUnservicedVehicles();

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].LicensePlate, Is.EqualTo(licensePlate));
            Assert.That(result[0].IsServiced, Is.False);
        }

        [Test]
        [TestCase("SU-666-FF", "Mercedes", "C200", VehicleType.Car, 30000)]
        public void GetVehicleByID_ShouldReturnVehicle_WhenVehicleExists(string licensePlate,string brand,string model,VehicleType type,decimal estimatedServicePrice)
        {
            Vehicle vehicle = new Vehicle(licensePlate,brand,model,type,estimatedServicePrice);

            vehicleRepository.Setup(r => r.GetAllVehicles()).Returns(new List<Vehicle> { vehicle });

            Vehicle result = vehicleService.GetVehicleByID(vehicle.ID);

            Assert.That(result.LicensePlate, Is.EqualTo(licensePlate));
            Assert.That(result.Brand, Is.EqualTo(brand));
            Assert.That(result.Model, Is.EqualTo(model));
            Assert.That(result.Type, Is.EqualTo(type));
            Assert.That(result.EstimatedServicePrice, Is.EqualTo(estimatedServicePrice));
        }
    }
}