using AutoServis.Entity;
using AutoServis.Services;
using NUnit.Framework;

namespace AutoServis.Tests.ServicesTests
{
    [TestFixture]
    public class AfternoonServicePricingTests
    {
        private AfternoonServicePricing pricing;

        [SetUp]
        public void Setup()
        {
            pricing = new AfternoonServicePricing();
        }

        [Test]
        [TestCase("NS-198-IL", "BMW", "X5", VehicleType.Car, 20000, 22000)]
        public void CalculatePricing_ShouldIncreasePriceBy10Percent(string licensePlate, string brand, string model, VehicleType type, decimal estimatedPrice, decimal expectedPrice)
        {
            Vehicle vehicle = new Vehicle(licensePlate, brand, model, type, estimatedPrice);

            decimal result = pricing.CalculatePricing(vehicle);

            Assert.That(result, Is.EqualTo(expectedPrice));
        }
    }
}