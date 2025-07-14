using System.ComponentModel.DataAnnotations;

namespace HPMSWebAPIBackend.Models
{
    public class CheckIn
    {
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        [StringLength(500)]
        public string ReasonForVisit { get; set; } = string.Empty;

        [StringLength(200)]
        public string Symptoms { get; set; } = string.Empty;

        [Range(1, 10)]
        public int? PainLevel { get; set; } // 1-10 pain scale

        [StringLength(100)]
        public string PreferredDoctor { get; set; } = string.Empty;

        public bool IsEmergency { get; set; } = false;

        public bool HasInsurance { get; set; } = false;

        [StringLength(100)]
        public string InsuranceProvider { get; set; } = string.Empty;

        [StringLength(50)]
        public string InsurancePolicyNumber { get; set; } = string.Empty;

        public DateTime CheckInTime { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string Status { get; set; } = "Checked In"; // Checked In, Waiting, In Progress, Completed, Cancelled

        public DateTime? AppointmentTime { get; set; }

        [StringLength(20)]
        public string QueueNumber { get; set; } = string.Empty;

        public int EstimatedWaitTime { get; set; } = 0; // in minutes

        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;

        public DateTime? CompletedTime { get; set; }

        // Navigation property
        public virtual Patient? Patient { get; set; }
    }

    public enum CheckInStatus
    {
        CheckedIn,
        Waiting,
        InProgress,
        Completed,
        Cancelled
    }
}
