using AutoServis.Entity;
using AutoServis.Logging;
using AutoServis.Repository;
using AutoServis.Services;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;

namespace AutoServis.Tests.ServicesTests
{
    [TestFixture]
    public class ReceiptServiceTests
    {
        private ReceiptService receiptService;
        private Mock<IReceiptRepository> receiptRepository;
        private Mock<IServicePricing> servicePricing;
        private Mock<ILoggerSerivce> loggerService;

        public ReceiptServiceTests()
        {
            receiptRepository = new Mock<IReceiptRepository>();
            servicePricing = new Mock<IServicePricing>();
            loggerService = new Mock<ILoggerSerivce>();

            receiptService = new ReceiptService(receiptRepository.Object,servicePricing.Object,loggerService.Object);
        }

        [SetUp]
        public void Setup()
        {
            receiptRepository = new Mock<IReceiptRepository>();
            servicePricing = new Mock<IServicePricing>();
            loggerService = new Mock<ILoggerSerivce>();

            receiptService = new ReceiptService(receiptRepository.Object,servicePricing.Object,loggerService.Object);
        }

        [Test]
        [TestCase("zoki1968", "123","Zoran", "Vukotic","NS-111-AA", "BMW", "X5",VehicleType.Car, 20000, 17000)]
        public void IssueReceipt_ShouldCreateAndReturnReceipt(string username,string password, string firstName,string lastName,string licensePlate, string brand,string model, VehicleType type,decimal estimatedServicePrice,decimal totalAmount)
        {
            User mechanic = new User(username,password,firstName,lastName,Role.Mechanic);

            Vehicle vehicle = new Vehicle(licensePlate,brand,model, type,estimatedServicePrice);

            vehicle.MarkAsServiced();

            servicePricing.Setup(s => s.CalculatePricing(vehicle)).Returns(totalAmount);

            Receipt result = receiptService.IssueReceipt(mechanic, vehicle);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.TotalAmount, Is.EqualTo(totalAmount));
            Assert.That(result.MechanicFullName, Is.EqualTo($"{firstName} {lastName}"));

            receiptRepository.Verify(r => r.AddReceipt(It.IsAny<Receipt>()), Times.Once);
            loggerService.Verify(l => l.Log(LogType.INFO, It.IsAny<string>()), Times.Once);
        }

        [Test]
        [TestCase("mimi", "123","Nikolina", "Mirkovic","BG-202-BB", "Audi", "A4", VehicleType.Car, 15000, 12000)]
        public void GetAllReceipts_ShouldReturnAllReceipts(string username,string password, string firstName,string lastName,string licensePlate, string brand,string model,VehicleType type,decimal estimatedServicePrice, decimal totalAmount)
         {
            User mechanic = new User(username,password,firstName,lastName,Role.Mechanic);

            Vehicle vehicle = new Vehicle(licensePlate,brand,model,type,estimatedServicePrice);

            vehicle.MarkAsServiced();

            Receipt receipt = new Receipt(mechanic, vehicle, totalAmount);

            List<Receipt> receipts = new List<Receipt> { receipt };

            receiptRepository.Setup(r => r.GetReceiptList()).Returns(receipts);

            List<Receipt> result = receiptService.GetAllReceipts();

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].TotalAmount, Is.EqualTo(totalAmount));
            Assert.That(result[0].MechanicFullName, Is.EqualTo($"{firstName} {lastName}"));
        }
    }
}