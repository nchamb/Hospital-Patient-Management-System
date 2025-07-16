using Microsoft.AspNetCore.Mvc;
using HPMSWebAPIBackend.Services;
using HPMSWebAPIBackend.Models;
using HPMSWebAPIBackend.Attributes;

namespace HPMSWebAPIBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService, ILogger<PatientsController> logger)
        {
            _patientService = patientService;

        }

        // Get all active patients for admin only
        [HttpGet]
        [AdminAuth]
        public async Task<ActionResult<IEnumerable<Patient>>> GetPatients()
        {
            try
            {
                var patients = await _patientService.GetAllPatientsAsync();
                return Ok(patients);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "An error occurred while retrieving patients");
            }
        }

        // Get a patient by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Patient>> GetPatient(int id)
        {
            try
            {
                var patient = await _patientService.GetPatientByIdAsync(id);
                if (patient == null)
                {
                    return NotFound($"Patient with ID {id} not found");
                }
                return Ok(patient);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "An error occurred while retrieving the patient");
            }
        }

        // Create a new patient
        [HttpPost]
        public async Task<ActionResult<Patient>> CreatePatient(Patient patient)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdPatient = await _patientService.CreatePatientAsync(patient);
                return CreatedAtAction(nameof(GetPatient), new { id = createdPatient.Id }, createdPatient);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while creating the patient");
            }
        }

        // Update an existing patient
        [HttpPut("{id}")]
        public async Task<ActionResult<Patient>> UpdatePatient(int id, Patient patient)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != patient.Id)
                {
                    return BadRequest("Patient ID mismatch");
                }

                var updatedPatient = await _patientService.UpdatePatientAsync(id, patient);
                if (updatedPatient == null)
                {
                    return NotFound($"Patient with ID {id} not found");
                }

                return Ok(updatedPatient);
            }
            catch (Exception ex)
            {

                return StatusCode(500, "An error occurred while updating the patient");
            }
        }

        // Delete a patient for admin only
        [HttpDelete("{id}")]
        [AdminAuth]
        public async Task<IActionResult> DeletePatient(int id)
        {
            try
            {
                var result = await _patientService.DeletePatientAsync(id);
                if (!result)
                {
                    return NotFound($"Patient with ID {id} not found");
                }

                return NoContent();
            }
            catch (Exception ex)
            {

                return StatusCode(500, "An error occurred while deleting the patient");
            }
        }

        // Search patients by name, email, or phone number
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Patient>>> SearchPatients([FromQuery] string searchTerm)
        {
            try
            {
                var patients = await _patientService.SearchPatientsAsync(searchTerm);
                return Ok(patients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while searching patients");
            }
        }

        // // Check if a patient exists
        // [HttpHead("{id}")]
        // public async Task<IActionResult> PatientExists(int id)
        // {
        //     try
        //     {
        //         var exists = await _patientService.PatientExistsAsync(id);
        //         return exists ? Ok() : NotFound();
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Error checking existence of patient with ID {PatientId}", id);
        //         return StatusCode(500, "An error occurred while checking patient existence");
        //     }
        // }
    }
}
