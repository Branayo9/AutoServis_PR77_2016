using AutoServis.Entity;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests.ModelsTests
{
    [TestFixture]
    public class ReceiptTests
    {
        [Test]
        public void JsonConstructor_Should_SetAllPropertiesCorrectly()
        {
            Guid ID = Guid.NewGuid();

            DateTime issuedAt = new DateTime(2026,3,14,10,30,0);

            Receipt receipt = new Receipt(ID,"Ostoja Nemanjic",issuedAt,15420);

            Assert.That(receipt.ID, Is.EqualTo(ID));
            Assert.That(receipt.MechanicFullName, Is.EqualTo("Ostoja Nemanjic"));
            Assert.That(receipt.IssuedAt,Is.EqualTo(issuedAt));
            Assert.That(receipt.TotalAmount,Is.EqualTo(15420));
        }

        [Test]
        public void ClassConstructor_Should_GenerateID_AndSetProperties_WhenVehicleIsServiced()
        {

            User mechanic = new User("Miljan45","qwe789","Miljan","Nikolic",Role.Mechanic);
            Vehicle vehicle = new Vehicle("BG-175-RT", "BMW", "X3", VehicleType.Car, 10000);

            vehicle.MarkAsServiced();

            Receipt receipt = new Receipt(mechanic,vehicle,8500);

            Assert.That(receipt.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(receipt.MechanicFullName, Is.EqualTo("Miljan Nikolic"));
            Assert.That(receipt.TotalAmount, Is.EqualTo(8500));


        }

        [Test]
        public void Constructor_Should_SetIssuedAt_CloseToNow_WhenVehicleIsServiced()
        {
            User mechanic = new User( "mechanic2", "123", "Marko", "Markovic", Role.Mechanic);

            Vehicle vehicle = new Vehicle( "BG-555-BB", "BMW", "X5", VehicleType.Car, 20000);

            vehicle.MarkAsServiced();

            DateTime before = DateTime.Now;
            Receipt receipt = new Receipt(mechanic, vehicle, 17000);
            DateTime after = DateTime.Now;

            Assert.That(receipt.IssuedAt, Is.InRange(before, after));
        }


        [Test]
        public void Constructor_Should_ThrowException_WhenVehicleIsNotServiced()
        {
            User mechanic = new User("Nidza","123","Nikola","Petkovic",Role.Mechanic);

            Vehicle vehicle = new Vehicle("PA-111-CC","Opel","Corsa",VehicleType.Car,7000);

            Assert.Throws<InvalidOperationException>(() => new Receipt(mechanic, vehicle, 7000));
        }
    }
}
