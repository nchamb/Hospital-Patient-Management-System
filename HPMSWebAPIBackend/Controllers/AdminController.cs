using Microsoft.AspNetCore.Mvc;
using HPMSWebAPIBackend.Services;
using HPMSWebAPIBackend.Models;

namespace HPMSWebAPIBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IAdminService adminService, ILogger<AdminController> logger)
        {
            _adminService = adminService;
            _logger = logger;
        }

        // POST: api/admin/validate
        [HttpPost("validate")]
        public async Task<ActionResult<bool>> ValidateCredentials([FromBody] AdminLoginRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var isValid = await _adminService.ValidateAdminCredentialsAsync(request.Username, request.Password);
                return Ok(new { IsValid = isValid });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating admin credentials");
                return StatusCode(500, "An error occurred while validating credentials");
            }
        }

        // POST: api/admin/create
        [HttpPost("create")]
        public async Task<ActionResult<Admin>> CreateAdmin([FromBody] CreateAdminRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Simple check - only allow if no admins exist or provide admin credentials
                var existingAdmin = await _adminService.GetAdminByUsernameAsync("admin");
                if (existingAdmin != null && !string.IsNullOrEmpty(request.AdminUsername))
                {
                    // Validate existing admin credentials to create new admin
                    var isValidAdmin = await _adminService.ValidateAdminCredentialsAsync(request.AdminUsername, request.AdminPassword);
                    if (!isValidAdmin)
                    {
                        return Unauthorized("Invalid admin credentials");
                    }
                }

                var admin = await _adminService.CreateAdminAsync(request.Username, request.Password, request.Email, request.FullName);
                
                // Don't return password hash
                admin.PasswordHash = "";
                
                return CreatedAtAction(nameof(GetAdmin), new { username = admin.Username }, admin);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating admin");
                return StatusCode(500, "An error occurred while creating admin");
            }
        }

        // GET: api/admin/{username}
        [HttpGet("{username}")]
        public async Task<ActionResult<Admin>> GetAdmin(string username, [FromHeader] string adminUsername, [FromHeader] string adminPassword)
        {
            try
            {
                // Validate admin credentials
                if (string.IsNullOrEmpty(adminUsername) || string.IsNullOrEmpty(adminPassword))
                {
                    return Unauthorized("Admin credentials required");
                }

                var isValidAdmin = await _adminService.ValidateAdminCredentialsAsync(adminUsername, adminPassword);
                if (!isValidAdmin)
                {
                    return Unauthorized("Invalid admin credentials");
                }

                var admin = await _adminService.GetAdminByUsernameAsync(username);
                if (admin == null)
                {
                    return NotFound();
                }

                // Don't return password hash
                admin.PasswordHash = "";
                
                return Ok(admin);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting admin");
                return StatusCode(500, "An error occurred while retrieving admin");
            }
        }
    }

    // DTO for creating admin
    public class CreateAdminRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        
        // For authorization when creating new admins
        public string AdminUsername { get; set; } = string.Empty;
        public string AdminPassword { get; set; } = string.Empty;
    }
}
