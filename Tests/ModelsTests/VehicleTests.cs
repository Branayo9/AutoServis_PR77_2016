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
    public class VehicleTests
    {
        [Test]

        public void JsonConstructor_Should_SetAllPropertiesCorrectly()
        {
            Guid ID = Guid.NewGuid();

            Vehicle vehicle = new Vehicle(ID,"NS-123-QW","Audi","A4",VehicleType.Car,10000,false);

            Assert.That(vehicle.ID, Is.EqualTo(ID));
            Assert.That(vehicle.LicensePlate,Is.EqualTo("NS-123-QW"));
            Assert.That(vehicle.Brand,Is.EqualTo("Audi"));
            Assert.That(vehicle.Model,Is.EqualTo("A4"));
            Assert.That(vehicle.Type,Is.EqualTo(VehicleType.Car));
            Assert.That(vehicle.EstimatedServicePrice, Is.EqualTo(10000));
            Assert.That(vehicle.IsServiced,Is.EqualTo(false));
        }

        [Test]
        public void ClassConstructor_Should_GenerateID_AndSetProperties()
        {
            Vehicle vehicle = new Vehicle("BG-155-RT", "BMW", "X1", VehicleType.Car, 10000);

            Assert.That(vehicle.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(vehicle.LicensePlate, Is.EqualTo("BG-155-RT"));
            Assert.That(vehicle.Brand, Is.EqualTo("BMW"));
            Assert.That(vehicle.Model, Is.EqualTo("X1"));
            Assert.That(vehicle.Type, Is.EqualTo(VehicleType.Car));
            Assert.That(vehicle.EstimatedServicePrice, Is.EqualTo(10000));
            
        }

        [Test]
        public void MarkAsServiced_Should_Set_IsServiced_ToTrue()
        {
            Vehicle vehicle = new Vehicle( "NS-999-AA","Opel", "Corsa", VehicleType.Car, 5000);

            vehicle.MarkAsServiced();

            Assert.That(vehicle.IsServiced, Is.True);
        }
    }
}
