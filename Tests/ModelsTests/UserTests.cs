using AutoServis.Entity;
using NUnit.Framework;
using System;

namespace Tests.ModelsTests
{
    [TestFixture]

    public class UserTests
    {
        [Test]
        public void JsonConstructor_Should_SetAllPropertiesCorrectly()
        {
            Guid ID = Guid.NewGuid();

            User user = new User(ID, "manager1", "123", "Mirko", "Nikolic", Role.Manager);

            Assert.That(user.ID, Is.EqualTo(ID));
            Assert.That(user.Username, Is.EqualTo("manager1"));
            Assert.That(user.Password, Is.EqualTo("123"));
            Assert.That(user.Name, Is.EqualTo("Mirko"));
            Assert.That(user.Surname, Is.EqualTo("Nikolic"));
            Assert.That(user.Role, Is.EqualTo(Role.Manager));

        }

        [Test]
        public void ClassConstructor_Should_GenerateID_AndSetProperties()
        {
            User user = new User("mechanic2", "145", "Nemanja", "Ostojic", Role.Mechanic);

            Assert.That(user.ID, Is.Not.EqualTo(Guid.Empty));
            Assert.That(user.Username, Is.EqualTo("mechanic2"));
            Assert.That(user.Password, Is.EqualTo("145"));
            Assert.That(user.Name, Is.EqualTo("Nemanja"));
            Assert.That(user.Surname, Is.EqualTo("Ostojic"));
            Assert.That(user.Role, Is.EqualTo(Role.Mechanic));
        }

        [Test]
        public void ClassConstructor_Should_CreateDifferentIDs_ForDifferentUsers()
        {
            User user1 = new User("Nikola123", "asd123", "Nikola", "Obradovic", Role.Manager);
            User user2 = new User("Milan89", "qwe789", "Milan", "Ninkovic", Role.Mechanic);

            Assert.That(user1.ID, Is.Not.EqualTo(user2.ID));
        }

    }
}
