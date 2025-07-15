using HPMSWebAPIBackend.Models;
using HPMSWebAPIBackend.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace HPMSWebAPIBackend.Services
{
    public interface IAdminService
    {
        Task<bool> ValidateAdminCredentialsAsync(string username, string password);
        Task<Admin?> GetAdminByUsernameAsync(string username);
        Task<Admin> CreateAdminAsync(string username, string password, string email, string fullName);
        Task<bool> UpdateLastLoginAsync(string username);
    }

    public class AdminService : IAdminService
    {
        private readonly HospitalDbContext _context;
        private readonly ILogger<AdminService> _logger;

        public AdminService(HospitalDbContext context, ILogger<AdminService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> ValidateAdminCredentialsAsync(string username, string password)
        {
            try
            {
                var admin = await _context.Admins
                    .FirstOrDefaultAsync(a => a.Username == username && a.IsActive);

                if (admin == null)
                {
                    return false;
                }

                var passwordHash = HashPassword(password);
                var isValid = admin.PasswordHash == passwordHash;

                if (isValid)
                {
                    await UpdateLastLoginAsync(username);
                }

                return isValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating admin credentials for username: {Username}", username);
                return false;
            }
        }

        public async Task<Admin?> GetAdminByUsernameAsync(string username)
        {
            try
            {
                return await _context.Admins
                    .FirstOrDefaultAsync(a => a.Username == username && a.IsActive);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting admin by username: {Username}", username);
                return null;
            }
        }

        public async Task<Admin> CreateAdminAsync(string username, string password, string email, string fullName)
        {
            try
            {
                var admin = new Admin
                {
                    Username = username,
                    PasswordHash = HashPassword(password),
                    Email = email,
                    FullName = fullName,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Admins.Add(admin);
                await _context.SaveChangesAsync();

                return admin;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating admin with username: {Username}", username);
                throw;
            }
        }

        public async Task<bool> UpdateLastLoginAsync(string username)
        {
            try
            {
                var admin = await _context.Admins
                    .FirstOrDefaultAsync(a => a.Username == username && a.IsActive);

                if (admin != null)
                {
                    admin.LastLoginAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating last login for username: {Username}", username);
                return false;
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "HPMS_SALT"));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
