using AutoServis.Entity;
using AutoServis.Logging;
using AutoServis.Repository;
using AutoServis.Services;
using Moq;
using NUnit.Framework;

namespace AutoServis.Tests.ServicesTests
{
    [TestFixture]
    public class AuthentificationServiceTests
    {
        private AuthenticationService authentificationService;
        private Mock<IUserRepository> userRepository;
        private Mock<ILoggerSerivce> loggerService;

        public AuthentificationServiceTests()
        {
            userRepository = new Mock<IUserRepository>();
            loggerService = new Mock<ILoggerSerivce>();
            authentificationService = new AuthenticationService(userRepository.Object, loggerService.Object);
        }

        [SetUp]
        public void Setup()
        {
            userRepository = new Mock<IUserRepository>();
            loggerService = new Mock<ILoggerSerivce>();
            authentificationService = new AuthenticationService(userRepository.Object, loggerService.Object);
        }

        [Test]
        [TestCase("Milicica", "aasfdfs123", "Milica", "Pajcin", Role.Manager)]
        [TestCase("Brana97", "bra89654", "Brana", "Vukotic", Role.Mechanic)]

        public void Login_ShouldReturnCurrentUser_WhenCredentialsAreCorrect(string username, string password, string firstName, string lastName, Role role)
        {
            User user = new User(username, password, firstName, lastName, role);

            userRepository.Setup(r => r.GetByUsername(username)).Returns(user);

            User result = authentificationService.Login(username, password);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Username, Is.EqualTo(username));
            Assert.That(result.Name, Is.EqualTo(firstName));
            Assert.That(result.Surname, Is.EqualTo(lastName));
            Assert.That(result.Role, Is.EqualTo(role));

            loggerService.Verify(l => l.Log(LogType.INFO, It.IsAny<string>()), Times.Once);
        }

        [Test]
        [TestCase("VukasinBre", "123", "Vukasin", "Pajcin", Role.Manager)]
        [TestCase("mile78", "nsdjkf123", "Mile", "Vuletic", Role.Mechanic)]

        public void Logout_ShouldClearCurrentUser_WhenUserIsLoggedIn(string username, string password, string firstName, string lastName, Role role)
        {
            User user = new User(username, password, firstName, lastName, role);

            userRepository.Setup(r => r.GetByUsername(username)).Returns(user);

            authentificationService.Login(username, password);
            authentificationService.Logout();

            User result = authentificationService.GetCurrentUser();

            Assert.That(result, Is.Null);

            loggerService.Verify(l => l.Log(LogType.INFO, It.IsAny<string>()), Times.Exactly(2));
        }

        [Test]
        [TestCase("RuzaPajc", "ert456", "Ruza", "Vukotic", Role.Mechanic)]
        public void GetCurrentUser_ShouldReturnCurrentUser_WhenUserIsLoggedIn(string username, string password, string firstName, string lastName, Role role)
        {
            User user = new User(username, password, firstName, lastName, role);

            userRepository.Setup(r => r.GetByUsername(username)).Returns(user);

            authentificationService.Login(username, password);

            User result = authentificationService.GetCurrentUser();

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Username, Is.EqualTo(username));
            Assert.That(result.Name, Is.EqualTo(firstName));
            Assert.That(result.Surname, Is.EqualTo(lastName));
            Assert.That(result.Role, Is.EqualTo(role));
        }
    }
}