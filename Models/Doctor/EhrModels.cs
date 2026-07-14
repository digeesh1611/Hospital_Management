using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CogMediHospitalManagementSystem.Models.Doctor
{
    // Electronic Health Record (EHR) model capturing clinical encounter details
    public class ElectronicHealthRecord
    {
        [Key]
        public string EhrId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string PatientId { get; set; } = string.Empty;

        // Encounter / Admission reference if any
        public string AdmissionId { get; set; } = string.Empty;

        // Administrative
        public DateTime EncounterDate { get; set; } = DateTime.Now;
        public string SeenByDoctorId { get; set; } = string.Empty;
        public string SeenByDoctorName { get; set; } = string.Empty;

        // Presenting complaint(s)
        public string PresentingComplaints { get; set; } = string.Empty;

        // History of present illness
        public string HistoryOfPresentIllness { get; set; } = string.Empty;

        // Past medical, surgical, drug, allergy history
        public string PastMedicalHistory { get; set; } = string.Empty;
        public string SurgicalHistory { get; set; } = string.Empty;
        public string DrugHistory { get; set; } = string.Empty;
        public string AllergyHistory { get; set; } = string.Empty;

        // Vitals and examination
        public decimal TemperatureC { get; set; }
        public int PulseRate { get; set; }
        public int RespiratoryRate { get; set; }
        public int SystolicBP { get; set; }
        public int DiastolicBP { get; set; }
        public string GeneralExamination { get; set; } = string.Empty;
        public string SystemicExamination { get; set; } = string.Empty;

        // Working diagnosis and differential
        public string WorkingDiagnosis { get; set; } = string.Empty;
        public string DifferentialDiagnosis { get; set; } = string.Empty;

        // Investigations ordered (comma separated or JSON string) and results
        public string InvestigationsOrdered { get; set; } = string.Empty;
        public string InvestigationResultsSummary { get; set; } = string.Empty;

        // Prescriptions for this encounter
        public List<PrescriptionItem> Prescriptions { get; set; } = new();

        // Procedures performed
        public string Procedures { get; set; } = string.Empty;

        // Plan and follow up
        public string TreatmentPlan { get; set; } = string.Empty;
        public DateTime? FollowUpDate { get; set; }

        // Free text note
        public string ClinicalNotes { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    public class PrescriptionItem
    {
        [Key]
        public string PrescriptionId { get; set; } = Guid.NewGuid().ToString();

        [Required]
        public string MedicineName { get; set; } = string.Empty;

        public string Dosage { get; set; } = string.Empty; // e.g., "500 mg"
        public string Route { get; set; } = string.Empty; // e.g., Oral, IV
        public string Frequency { get; set; } = string.Empty; // e.g., "Twice daily"
        public int DurationDays { get; set; } = 0; // number of days
        public string Instructions { get; set; } = string.Empty; // patient instructions
    }
}
