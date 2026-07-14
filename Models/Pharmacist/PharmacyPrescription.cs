using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    // Represents a prescription / dispensing queue item (kept in root Models namespace so services can use it)
    public class PharmacyRecord
    {
        [Key]
        public string PharmacyRecordId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PatientId { get; set; } = string.Empty;

        // Optional reference to TreatmentPlan
        public string TreatmentPlanId { get; set; } = string.Empty;

        [Required]
        public string MedicineName { get; set; } = string.Empty;

        public int Quantity { get; set; } = 1;

        // Keep status as a string for compatibility with existing services and views
        public string Status { get; set; } = "PENDING";

        // Details recorded when dispensing (partial/notes)
        public string DispensingDetails { get; set; } = string.Empty;

        // Action suggested or taken (e.g., "Dispense", "Hold", "Return")
        public string DispenseAction { get; set; } = string.Empty;

        public DateTime? DispensedDate { get; set; }

        public string PharmacistName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
