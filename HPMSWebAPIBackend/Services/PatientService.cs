using Microsoft.EntityFrameworkCore;
using HPMSWebAPIBackend.Data;
using HPMSWebAPIBackend.Models;

namespace HPMSWebAPIBackend.Services
{
    public class PatientService : IPatientService
    {
        private readonly HospitalDbContext _context;

        public PatientService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Patient>> GetAllPatientsAsync()
        {
            return await _context.Patients
                .Where(p => p.IsActive)
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();
        }

        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            return await _context.Patients
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        }

        public async Task<Patient> CreatePatientAsync(Patient patient)
        {
            patient.CreatedDate = DateTime.UtcNow;
            patient.IsActive = true;
            patient.Id = 0; // Ensure new entity

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return patient;
        }

        public async Task<Patient?> UpdatePatientAsync(int id, Patient patient)
        {
            var existingPatient = await _context.Patients.FindAsync(id);
            if (existingPatient == null || !existingPatient.IsActive)
            {
                return null;
            }

            // Update properties
            existingPatient.FirstName = patient.FirstName;
            existingPatient.LastName = patient.LastName;
            existingPatient.Email = patient.Email;
            existingPatient.PhoneNumber = patient.PhoneNumber;
            existingPatient.DateOfBirth = patient.DateOfBirth;
            existingPatient.Gender = patient.Gender;
            existingPatient.Address = patient.Address;
            existingPatient.City = patient.City;
            existingPatient.PostalCode = patient.PostalCode;
            existingPatient.Country = patient.Country;
            existingPatient.EmergencyContactName = patient.EmergencyContactName;
            existingPatient.EmergencyContactPhone = patient.EmergencyContactPhone;
            existingPatient.MedicalHistory = patient.MedicalHistory;
            existingPatient.Allergies = patient.Allergies;
            existingPatient.CurrentMedications = patient.CurrentMedications;
            existingPatient.IsActive = patient.IsActive;
            existingPatient.LastUpdatedDate = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
                return existingPatient;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await PatientExistsAsync(id))
                {
                    return null;
                }
                throw;
            }
        }

        public async Task<bool> DeletePatientAsync(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return false;
            }

            // Soft delete - just mark as inactive
            patient.IsActive = false;
            patient.LastUpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PatientExistsAsync(int id)
        {
            return await _context.Patients.AnyAsync(p => p.Id == id && p.IsActive);
        }

        public async Task<IEnumerable<Patient>> SearchPatientsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllPatientsAsync();
            }

            return await _context.Patients
                .Where(p => p.IsActive && 
                    (p.FirstName.Contains(searchTerm) ||
                     p.LastName.Contains(searchTerm) ||
                     p.Email.Contains(searchTerm) ||
                     p.PhoneNumber.Contains(searchTerm)))
                .OrderBy(p => p.LastName)
                .ThenBy(p => p.FirstName)
                .ToListAsync();
        }
    }
}
