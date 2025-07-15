using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using HPMSWebAPIBackend.Services;

namespace HPMSWebAPIBackend.Attributes
{
    public class AdminAuthAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var adminService = context.HttpContext.RequestServices.GetRequiredService<IAdminService>();
            
            // Get credentials from headers
            var adminUsername = context.HttpContext.Request.Headers["Admin-Username"].FirstOrDefault();
            var adminPassword = context.HttpContext.Request.Headers["Admin-Password"].FirstOrDefault();

            if (string.IsNullOrEmpty(adminUsername) || string.IsNullOrEmpty(adminPassword))
            {
                context.Result = new UnauthorizedObjectResult("Admin credentials required in headers: Admin-Username, Admin-Password");
                return;
            }

            var isValid = await adminService.ValidateAdminCredentialsAsync(adminUsername, adminPassword);
            if (!isValid)
            {
                context.Result = new UnauthorizedObjectResult("Invalid admin credentials");
                return;
            }

            // Store admin username in context for use in controllers
            context.HttpContext.Items["AdminUsername"] = adminUsername;

            await next();
        }
    }
}
