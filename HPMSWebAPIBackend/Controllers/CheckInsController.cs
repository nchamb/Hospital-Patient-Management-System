using Microsoft.AspNetCore.Mvc;
using HPMSWebAPIBackend.Services;
using HPMSWebAPIBackend.Models;

namespace HPMSWebAPIBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CheckInsController : ControllerBase
    {
        private readonly ICheckInService _checkInService;


        public CheckInsController(ICheckInService checkInService, ILogger<CheckInsController> logger)
        {
            _checkInService = checkInService;
        }

        // Get all check-ins
        [HttpGet]
        [AdminAuth]
        public async Task<ActionResult<IEnumerable<CheckIn>>> GetCheckIns()
        {
            try
            {
                var checkIns = await _checkInService.GetAllCheckInsAsync();
                return Ok(checkIns);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving check-ins");
            }
        }

        // Get a check-in by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<CheckIn>> GetCheckIn(int id)
        {
            try
            {
                var checkIn = await _checkInService.GetCheckInByIdAsync(id);
                if (checkIn == null)
                {
                    return NotFound($"Check-in with ID {id} not found");
                }
                return Ok(checkIn);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving the check-in");
            }
        }

        // Create a new check-in
        [HttpPost]
        public async Task<ActionResult<CheckIn>> CreateCheckIn(CheckIn checkIn)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdCheckIn = await _checkInService.CreateCheckInAsync(checkIn);
                return CreatedAtAction(nameof(GetCheckIn), new { id = createdCheckIn.Id }, createdCheckIn);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while creating the check-in");
            }
        }

        // Update an existing check-in
        [HttpPut("{id}")]
        public async Task<ActionResult<CheckIn>> UpdateCheckIn(int id, CheckIn checkIn)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != checkIn.Id)
                {
                    return BadRequest("Check-in ID mismatch");
                }

                var updatedCheckIn = await _checkInService.UpdateCheckInAsync(id, checkIn);
                if (updatedCheckIn == null)
                {
                    return NotFound($"Check-in with ID {id} not found");
                }

                return Ok(updatedCheckIn);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while updating the check-in");
            }
        }

        // Cancel a check-in (soft delete) - Admin only
        [HttpDelete("{id}")]
        [AdminAuth]
        public async Task<IActionResult> CancelCheckIn(int id)
        {
            try
            {
                var result = await _checkInService.CancelCheckInAsync(id);
                if (!result)
                {
                    return NotFound($"Check-in with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while cancelling the check-in");
            }
        }

        // Get check-ins by patient ID
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<CheckIn>>> GetCheckInsByPatientId(int patientId)
        {
            try
            {
                var checkIns = await _checkInService.GetCheckInsByPatientIdAsync(patientId);
                return Ok(checkIns);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving check-ins for the patient");
            }
        }

        // Get today's check-ins
        [HttpGet("today")]
        public async Task<ActionResult<IEnumerable<CheckIn>>> GetTodaysCheckIns()
        {
            try
            {
                var checkIns = await _checkInService.GetTodaysCheckInsAsync();
                return Ok(checkIns);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving today's check-ins");
            }
        }

        // Get active check-ins (not completed or cancelled)
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<CheckIn>>> GetActiveCheckIns()
        {
            try
            {
                var checkIns = await _checkInService.GetActiveCheckInsAsync();
                return Ok(checkIns);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while retrieving active check-ins");
            }
        }

        // Verify patient for check-in
        [HttpPost("verify")]
        public async Task<ActionResult<bool>> VerifyPatientForCheckIn([FromBody] VerifyPatientRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var isVerified = await _checkInService.VerifyPatientForCheckInAsync(request.PatientId, request.Email);
                return Ok(new { IsVerified = isVerified });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while verifying the patient");
            }
        }

        // Generate queue number
        [HttpGet("queue/next")]
        public async Task<ActionResult<string>> GenerateQueueNumber()
        {
            try
            {
                var queueNumber = await _checkInService.GenerateQueueNumberAsync();
                return Ok(new { QueueNumber = queueNumber });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while generating queue number");
            }
        }

        // Get estimated wait time
        [HttpGet("wait-time")]
        public async Task<ActionResult<int>> GetEstimatedWaitTime()
        {
            try
            {
                var waitTime = await _checkInService.CalculateEstimatedWaitTimeAsync();
                return Ok(new { EstimatedWaitTimeMinutes = waitTime });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while calculating wait time");
            }
        }
    }

    // DTO for patient verification request
    public class VerifyPatientRequest
    {
        public int PatientId { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}