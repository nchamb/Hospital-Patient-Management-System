using HPMSWebAPIBackend.Tests.Helpers;

namespace HPMSWebAPIBackend.Tests.Helpers
{
    public class TestDataHelperTests
    {
        [Fact]
        public void CreateSamplePatient_Valid()
        {
            // Act
            var patient = TestDataHelper.CreateSamplePatient();

            // Assert
            Assert.NotNull(patient);
            Assert.Equal("TestFName", patient.FirstName);
            Assert.Equal("TestLName", patient.LastName);
            Assert.Equal("test@test.com", patient.Email);
            Assert.True(patient.IsActive);
        }

        [Fact]
        public void CreateSampleCheckIn_Valid()
        {
            // Act
            var checkIn = TestDataHelper.CreateSampleCheckIn();

            // Assert
            Assert.NotNull(checkIn);
            Assert.Equal(1, checkIn.PatientId);
            Assert.Equal("Test Checkup Reason", checkIn.ReasonForVisit);
            Assert.Equal("Waiting", checkIn.Status);
            Assert.False(checkIn.IsEmergency);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        [InlineData(5)]
        public void CreateMultiplePatients_Valid(int count)
        {
            // Act
            var patients = TestDataHelper.CreateMultiplePatients(count);

            // Assert
            Assert.NotNull(patients);
            Assert.Equal(count, patients.Count);
            
            for (int i = 0; i < count; i++)
            {
                Assert.Equal(i + 1, patients[i].Id);
                Assert.Equal($"FirstName{i + 1}", patients[i].FirstName);
                Assert.Equal($"test{i + 1}@example.com", patients[i].Email);
            }
        }
    }
}
