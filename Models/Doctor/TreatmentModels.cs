using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models.Doctor
{
    // Represents a treatment plan assigned by a physician
    public class TreatmentPlan
    {
        [Key]
        public string TreatmentPlanId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PatientId { get; set; } = string.Empty;

        public string AdmissionId { get; set; } = string.Empty;

        [Required]
        public string PrescribedByDoctorId { get; set; } = string.Empty;
        public string PrescribedByDoctorName { get; set; } = string.Empty;

        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? EndDate { get; set; }

        // High-level treatment summary
        public string Diagnosis { get; set; } = string.Empty;
        public string Objectives { get; set; } = string.Empty;

        // Medications included in the treatment plan
        public List<PrescriptionItem> Medications { get; set; } = new();

        // Procedures or therapies (e.g., physiotherapy sessions)
        public string Procedures { get; set; } = string.Empty;

        // Monitoring instructions and follow up
        public string MonitoringPlan { get; set; } = string.Empty;
        public DateTime? NextReviewDate { get; set; }

        public string Status { get; set; } = "ACTIVE"; // ACTIVE, COMPLETED, SUSPENDED

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    // Optional: summary of active prescriptions for display
    public class ActivePrescriptionSummary
    {
        public string PrescriptionId { get; set; } = string.Empty;
        public string MedicineName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public int RemainingDays { get; set; }
    }
}
