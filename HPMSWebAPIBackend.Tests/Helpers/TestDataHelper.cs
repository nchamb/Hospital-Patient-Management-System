using HPMSWebAPIBackend.Models;

namespace HPMSWebAPIBackend.Tests.Helpers
{
    public static class TestDataHelper
    {
        public static Patient CreateSamplePatient()
        {
            return new Patient
            {
                Id = 1,
                FirstName = "TestFName",
                LastName = "TestLName",
                Email = "test@test.com",
                PhoneNumber = "1234567890",
                DateOfBirth = new DateTime(2000, 1, 1),
                Gender = "Male",
                Address = "1 Test St",
                City = "Test City",
                PostalCode = "12345",
                Country = "Test Country",
                EmergencyContactName = "Test Emergency C Name",
                EmergencyContactPhone = "0987654321",
                IsActive = true
            };
        }

        public static List<Patient> CreateMultiplePatients(int count)
        {
            var patients = new List<Patient>();
            for (int i = 1; i <= count; i++)
            {
                patients.Add(new Patient
                {
                    Id = i,
                    FirstName = $"FirstName{i}",
                    LastName = $"LastName{i}",
                    Email = $"test{i}@example.com",
                    PhoneNumber = $"555000{i:D4}",
                    DateOfBirth = new DateTime(1980 + i, 1, 1),
                    Gender = i % 2 == 0 ? "Male" : "Female",
                    IsActive = true
                });
            }
            return patients;
        }
    }
}