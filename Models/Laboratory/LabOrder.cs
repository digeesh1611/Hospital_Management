using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    // Laboratory order model (moved to Laboratory folder for organization)
    public class LabOrder
    {
        [Key]
        public string LabOrderId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PatientId { get; set; } = string.Empty;

        public string TestName { get; set; } = string.Empty; // e.g., CBC Test, X-Ray

        // Status as string to match existing code usage ("ORDERED", "IN_PROGRESS", "COMPLETED")
        public string Status { get; set; } = "ORDERED";

        // Result text
        public string Result { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public string DoctorName { get; set; } = string.Empty;
        public string TechnicianName { get; set; } = string.Empty;
    }
}
