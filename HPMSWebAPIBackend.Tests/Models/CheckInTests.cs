using HPMSWebAPIBackend.Models;

namespace HPMSWebAPIBackend.Tests.Models
{
    public class CheckInTests
    {
        [Fact]
        public void CheckIn_Creation_Valid()
        {
            // Arrange & Act
            var checkIn = new CheckIn
            {
                Id = 1,
                PatientId = 100,
                ReasonForVisit = "Test Checkup Reason",
                Symptoms = "None",
                PainLevel = 2,
                PreferredDoctor = "Dr. Test",
                IsEmergency = false,
                HasInsurance = true,
                InsuranceProvider = "Test Insurance",
                InsurancePolicyNumber = "TestPolicy123",
                CheckInTime = new DateTime(2025, 1, 1, 10, 30, 0),
                Status = "Waiting",
                QueueNumber = "Q001",
                EstimatedWaitTime = 30,
                Notes = "Test notes"
            };

            // Assert
            Assert.Equal(1, checkIn.Id);
            Assert.Equal(100, checkIn.PatientId);
            Assert.Equal("Test Checkup Reason", checkIn.ReasonForVisit);
            Assert.Equal("None", checkIn.Symptoms);
            Assert.Equal(2, checkIn.PainLevel);
            Assert.Equal("Dr. Test", checkIn.PreferredDoctor);
            Assert.False(checkIn.IsEmergency);
            Assert.True(checkIn.HasInsurance);
            Assert.Equal("Test Insurance", checkIn.InsuranceProvider);
            Assert.Equal("TestPolicy123", checkIn.InsurancePolicyNumber);
            Assert.Equal(new DateTime(2025, 1, 1, 10, 30, 0), checkIn.CheckInTime);
            Assert.Equal("Waiting", checkIn.Status);
            Assert.Equal("Q001", checkIn.QueueNumber);
            Assert.Equal(30, checkIn.EstimatedWaitTime);
            Assert.Equal("Test notes", checkIn.Notes);
        }

        [Fact]
        public void CheckIn_DefaultValues_Valid()
        {
            // Arrange & Act
            var checkIn = new CheckIn();

            // Assert
            Assert.Equal(0, checkIn.Id);
            Assert.Equal(0, checkIn.PatientId);
            Assert.Equal(string.Empty, checkIn.ReasonForVisit);
            Assert.Equal(string.Empty, checkIn.Symptoms);
            Assert.Null(checkIn.PainLevel);
            Assert.Equal(string.Empty, checkIn.PreferredDoctor);
            Assert.False(checkIn.IsEmergency);
            Assert.False(checkIn.HasInsurance);
            Assert.Equal(string.Empty, checkIn.InsuranceProvider);
            Assert.Equal(string.Empty, checkIn.InsurancePolicyNumber);
            Assert.Equal("Checked In", checkIn.Status); // Status defaults to "Checked In"
            Assert.Equal(string.Empty, checkIn.QueueNumber);
            Assert.Equal(0, checkIn.EstimatedWaitTime);
            Assert.Equal(string.Empty, checkIn.Notes);
        }

        [Fact]
        public void CheckIn_EmergencyFlag_InValid()
        {
            // Arrange & Act
            var checkIn = new CheckIn();

            // Assert
            Assert.False(checkIn.IsEmergency);
        }

        [Fact]
        public void CheckIn_InsuranceFlag_InValid()
        {
            // Arrange & Act
            var checkIn = new CheckIn();

            // Assert
            Assert.False(checkIn.HasInsurance);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(10)]
        public void CheckIn_PainLevel_Valid(int painLevel)
        {
            // Arrange & Act
            var checkIn = new CheckIn
            {
                PainLevel = painLevel
            };

            // Assert
            Assert.Equal(painLevel, checkIn.PainLevel);
        }

        [Fact]
        public void CheckIn_PainLevel_Null()
        {
            // Arrange & Act
            var checkIn = new CheckIn
            {
                PainLevel = null
            };

            // Assert
            Assert.Null(checkIn.PainLevel);
        }
    }
}
