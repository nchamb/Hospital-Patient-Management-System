using HPMSWebAPIBackend.Models;

namespace HPMSWebAPIBackend.Tests.Models
{
    public class PatientTests
    {
        [Fact]
        public void Patient_Creation_ShouldSetPropertiesCorrectly()
        {
            // Arrange & Act
            var patient = new Patient
            {
                Id = 1,
                FirstName = "TestFName",
                LastName = "TestLName",
                Email = "test@test.com",
                PhoneNumber = "1234567890",
                DateOfBirth = new DateTime(1990, 1, 1),
                Gender = "Male",
                Address = "1 Test St",
                City = "Test City",
                PostalCode = "12345",
                Country = "Test Country",
                IsActive = true
            };

            // Assert
            Assert.Equal(1, patient.Id);
            Assert.Equal("TestFName", patient.FirstName);
            Assert.Equal("TestLName", patient.LastName);
            Assert.Equal("test@test.com", patient.Email);
            Assert.Equal("1234567890", patient.PhoneNumber);
            Assert.Equal(new DateTime(1990, 1, 1), patient.DateOfBirth);
            Assert.Equal("Male", patient.Gender);
            Assert.Equal("1 Test St", patient.Address);
            Assert.Equal("Test City", patient.City);
            Assert.Equal("12345", patient.PostalCode);
            Assert.Equal("Test Country", patient.Country);
            Assert.True(patient.IsActive);
        }

        [Fact]
        public void Patient_DefaultValues_ShouldBeEmpty()
        {
            // Arrange & Act
            var patient = new Patient();

            // Assert
            Assert.Equal(0, patient.Id);
            Assert.Equal(string.Empty, patient.FirstName);
            Assert.Equal(string.Empty, patient.LastName);
            Assert.Equal(string.Empty, patient.Email);
            Assert.Equal(string.Empty, patient.PhoneNumber);
            Assert.Equal(string.Empty, patient.Gender);
            Assert.Equal(string.Empty, patient.Address);
            Assert.Equal(string.Empty, patient.City);
            Assert.Equal(string.Empty, patient.PostalCode);
            Assert.Equal(string.Empty, patient.Country);
            Assert.True(patient.IsActive); // IsActive defaults to true
        }

        [Fact]
        public void Patient_FullName_ShouldCombineFirstAndLastName()
        {
            // Arrange
            var patient = new Patient
            {
                FirstName = "TestFName",
                LastName = "TestLName"
            };

            // Act
            var fullName = patient.FullName;

            // Assert
            Assert.Equal("TestFName TestLName", fullName);
        }
    }
}
