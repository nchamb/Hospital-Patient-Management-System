using Microsoft.EntityFrameworkCore;
using HPMSWebAPIBackend.Data;
using HPMSWebAPIBackend.Models;

namespace HPMSWebAPIBackend.Services
{
    public class CheckInService : ICheckInService
    {
        private readonly HospitalDbContext _context;

        public CheckInService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CheckIn>> GetAllCheckInsAsync()
        {
            return await _context.CheckIns
                .Include(c => c.Patient)
                .OrderBy(c => c.CheckInTime)
                .ToListAsync();
        }

        public async Task<CheckIn?> GetCheckInByIdAsync(int id)
        {
            return await _context.CheckIns
                .Include(c => c.Patient)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<CheckIn>> GetCheckInsByPatientIdAsync(int patientId)
        {
            return await _context.CheckIns
                .Include(c => c.Patient)
                .Where(c => c.PatientId == patientId)
                .OrderByDescending(c => c.CheckInTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<CheckIn>> GetTodaysCheckInsAsync()
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            return await _context.CheckIns
                .Include(c => c.Patient)
                .Where(c => c.CheckInTime >= today && c.CheckInTime < tomorrow)
                .OrderBy(c => c.CheckInTime)
                .ToListAsync();
        }

        public async Task<CheckIn> CreateCheckInAsync(CheckIn checkIn)
        {
            // Set default values
            checkIn.CheckInTime = DateTime.UtcNow;
            checkIn.Status = "Checked In";
            checkIn.Id = 0; // Ensure new entity

            // Generate queue number
            checkIn.QueueNumber = await GenerateQueueNumberAsync();

            // Calculate estimated wait time
            checkIn.EstimatedWaitTime = await CalculateEstimatedWaitTimeAsync();

            _context.CheckIns.Add(checkIn);
            await _context.SaveChangesAsync();

            // Return with patient information
            return await GetCheckInByIdAsync(checkIn.Id) ?? checkIn;
        }

        public async Task<CheckIn?> UpdateCheckInAsync(int id, CheckIn checkIn)
        {
            var existingCheckIn = await _context.CheckIns.FindAsync(id);
            if (existingCheckIn == null)
            {
                return null;
            }

            // Update properties
            existingCheckIn.ReasonForVisit = checkIn.ReasonForVisit;
            existingCheckIn.Symptoms = checkIn.Symptoms;
            existingCheckIn.PainLevel = checkIn.PainLevel;
            existingCheckIn.PreferredDoctor = checkIn.PreferredDoctor;
            existingCheckIn.IsEmergency = checkIn.IsEmergency;
            existingCheckIn.HasInsurance = checkIn.HasInsurance;
            existingCheckIn.InsuranceProvider = checkIn.InsuranceProvider;
            existingCheckIn.InsurancePolicyNumber = checkIn.InsurancePolicyNumber;
            existingCheckIn.Status = checkIn.Status;
            existingCheckIn.AppointmentTime = checkIn.AppointmentTime;
            existingCheckIn.Notes = checkIn.Notes;

            // Set completion time if status is completed
            if (checkIn.Status == "Completed" && existingCheckIn.CompletedTime == null)
            {
                existingCheckIn.CompletedTime = DateTime.UtcNow;
            }

            try
            {
                await _context.SaveChangesAsync();
                return await GetCheckInByIdAsync(id);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await CheckInExistsAsync(id))
                {
                    return null;
                }
                throw;
            }
        }

        public async Task<bool> CancelCheckInAsync(int id)
        {
            var checkIn = await _context.CheckIns.FindAsync(id);
            if (checkIn == null)
            {
                return false;
            }

            checkIn.Status = "Cancelled";
            checkIn.CompletedTime = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> VerifyPatientForCheckInAsync(int patientId, string email)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.Id == patientId && p.Email == email && p.IsActive);
            
            return patient != null;
        }

        public async Task<string> GenerateQueueNumberAsync()
        {
            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            // Count today's check-ins to generate next queue number
            var todaysCheckInsCount = await _context.CheckIns
                .CountAsync(c => c.CheckInTime >= today && c.CheckInTime < tomorrow);

            var queueNumber = (todaysCheckInsCount + 1).ToString("D3"); // 001, 002, etc.
            var datePrefix = today.ToString("yyyyMMdd");
            
            return $"Q{datePrefix}-{queueNumber}";
        }

        public async Task<int> CalculateEstimatedWaitTimeAsync()
        {
            // Get active check-ins (not completed or cancelled)
            var activeCheckIns = await _context.CheckIns
                .Where(c => c.Status != "Completed" && c.Status != "Cancelled")
                .CountAsync();

            // Estimate 15 minutes per patient
            return activeCheckIns * 15;
        }

        public async Task<IEnumerable<CheckIn>> GetActiveCheckInsAsync()
        {
            return await _context.CheckIns
                .Include(c => c.Patient)
                .Where(c => c.Status != "Completed" && c.Status != "Cancelled")
                .OrderBy(c => c.CheckInTime)
                .ToListAsync();
        }

        private async Task<bool> CheckInExistsAsync(int id)
        {
            return await _context.CheckIns.AnyAsync(c => c.Id == id);
        }
    }
}
