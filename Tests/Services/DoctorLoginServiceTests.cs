using DoctorLogin.Application.Services;
using DoctorLogin.Domain.Entities;
using DoctorLogin.Domain.Interfaces;
using Moq;
using System.Numerics;
using Xunit;

namespace DoctorLogin.Tests.Application
{
    public class DoctorLoginServiceTests
    {
        private readonly Mock<IDoctorRepository> _doctorRepoMock;
        private readonly Mock<IPasswordHasher> _passwordHasherMock;
        private readonly DoctorLoginService _service;

        public DoctorLoginServiceTests()
        {
            _doctorRepoMock = new Mock<IDoctorRepository>();
            _passwordHasherMock = new Mock<IPasswordHasher>();
            _service = new DoctorLoginService(_doctorRepoMock.Object, _passwordHasherMock.Object);
        }

        [Fact]
        public void Login_ReturnsTrue_WhenEmailAndPasswordAreCorrect()
        {
            // Arrange
            var doctor = new Doctor(1,"nnn","doc@example.com", "hashed123");
            _doctorRepoMock.Setup(r => r.GetByEmail("doc@example.com")).Returns(doctor);
            _passwordHasherMock.Setup(h => h.Verify("hashed123", "password")).Returns(true);

            // Act
            var result = _service.Login("doc@example.com", "password");

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void Login_ReturnsFalse_WhenDoctorNotFound()
        {
            // Arrange
            _doctorRepoMock.Setup(r => r.GetByEmail("unknown@example.com")).Returns((Doctor)null);

            // Act
            var result = _service.Login("unknown@example.com", "password");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Login_ReturnsFalse_WhenPasswordIncorrect()
        {
            // Arrange
            var doctor = new Doctor(1,"testName","doc@example.com", "hashed123");
            _doctorRepoMock.Setup(r => r.GetByEmail("doc@example.com")).Returns(doctor);
            _passwordHasherMock.Setup(h => h.Verify("hashed123", "wrongpassword")).Returns(false);

            // Act
            var result = _service.Login("doc@example.com", "wrongpassword");

            // Assert
            Assert.False(result);
        }
    }
}
