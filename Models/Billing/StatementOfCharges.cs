using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public class StatementOfCharges
    {
        [Key]
        public string StatementId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PatientId { get; set; } = string.Empty;

        [Required]
        public string AdmissionId { get; set; } = string.Empty;

        // Optional patient details for quick reference
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;

        // Clinical status (free-text or coded)
        public string ClinicalStatus { get; set; } = string.Empty;

        public decimal ConsultationFee { get; set; } = 0m;
        public decimal DiagnosticLabCharges { get; set; } = 0m;
        public decimal PharmacyMedicineCharges { get; set; } = 0m;
        public decimal RoomWardCharges { get; set; } = 0m;

        // Computed total
        public decimal TotalCharges { get; set; } = 0m;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
