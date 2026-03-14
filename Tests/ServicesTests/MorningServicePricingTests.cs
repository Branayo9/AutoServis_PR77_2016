using AutoServis.Entity;
using AutoServis.Services;
using NUnit.Framework;

namespace AutoServis.Tests.ServicesTests
{
    [TestFixture]
    public class MorningServicePricingTests
    {
        private MorningServicePricing pricing;

        [SetUp]
        public void Setup()
        {
            pricing = new MorningServicePricing();
        }

        [Test]
        [TestCase("NS-222-BB", "Audi", "A4", VehicleType.Car, 20000, 17000)]
        public void CalculatePricing_ShouldDecreasePriceBy15Percent(string licensePlate, string brand, string model, VehicleType type, decimal estimatedPrice, decimal expectedPrice)
        {
            Vehicle vehicle = new Vehicle(licensePlate, brand, model, type, estimatedPrice);

            decimal result = pricing.CalculatePricing(vehicle);

            Assert.That(result, Is.EqualTo(expectedPrice));
        }
    }
}