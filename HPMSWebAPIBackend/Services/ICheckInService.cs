using HPMSWebAPIBackend.Models;

namespace HPMSWebAPIBackend.Services
{
    public interface ICheckInService
    {
        Task<IEnumerable<CheckIn>> GetAllCheckInsAsync();
        Task<CheckIn?> GetCheckInByIdAsync(int id);
        Task<IEnumerable<CheckIn>> GetCheckInsByPatientIdAsync(int patientId);
        Task<IEnumerable<CheckIn>> GetTodaysCheckInsAsync();
        Task<CheckIn> CreateCheckInAsync(CheckIn checkIn);
        Task<CheckIn?> UpdateCheckInAsync(int id, CheckIn checkIn);
        Task<bool> CancelCheckInAsync(int id);
        Task<bool> VerifyPatientForCheckInAsync(int patientId, string email);
        Task<string> GenerateQueueNumberAsync();
        Task<int> CalculateEstimatedWaitTimeAsync();
        Task<IEnumerable<CheckIn>> GetActiveCheckInsAsync();
    }
}
