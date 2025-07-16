using HPMSWebAPIBackend.Models;

namespace HPMSWebAPIBackend.Services
{
    public interface IAdminService
    {
        Task<bool> ValidateAdminCredentialsAsync(string username, string password);
        Task<Admin?> GetAdminByUsernameAsync(string username);
        Task<Admin> CreateAdminAsync(string username, string password, string email, string fullName);
        Task<bool> UpdateLastLoginAsync(string username);
    }
}
