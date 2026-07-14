using System;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models
{
    public class TreatmentPlan
    {
        [Key]
        public string TreatmentPlanId { get; set; } = Guid.NewGuid().ToString();
        public string PatientId { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string TreatmentDescription { get; set; } = string.Empty;
        public string Medication { get; set; } = string.Empty; // e.g., "Paracetamol 500mg"
        public string Duration { get; set; } = string.Empty; // e.g., "5 Days"
        public string Instructions { get; set; } = string.Empty;
        public DateTime PrescribedDate { get; set; } = DateTime.Now;
        public string DoctorName { get; set; } = string.Empty;
        public string? OrderTest { get; set; }
    }
}
